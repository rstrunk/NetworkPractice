using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace NetworkPractice
{
    public class AudioManager :
        IEventListener<FootstepEvent>
    //More to come
    {
        private readonly AudioCalculator _calculator;
        private float _maxHearingDistance = 800f;

        private readonly List<(int EntityId, SoundId Sound)> _deadTrackingCache = new List<(int EntityId, SoundId Sound)>();
        private readonly List<(int EmitterId, SoundId Sound)> _deadStaticCache = new List<(int EmitterId, SoundId Sound)>();

        private readonly Dictionary<(int EntityId, SoundId Sound), SoundEffectInstance> _trackingSounds
            = new Dictionary<(int EntityId, SoundId Sound), SoundEffectInstance>();

        private readonly Dictionary<(int EmitterId, SoundId Sound), (SoundEffectInstance Instance, Vector2 Position)> _staticLoops
            = new Dictionary<(int EmitterId, SoundId Sound), (SoundEffectInstance Instance, Vector2 Position)>();

        private readonly Dictionary<SoundId, SoundEffectInstance> _staticListenerLoops
            = new Dictionary<SoundId, SoundEffectInstance>();

        // Cache state references locally so they are available during asynchronous event callbacks
        private WorldState? _currentGameState;
        private Vector2 _currentPlayerPosition;

        public AudioManager()
        {
            _calculator = new AudioCalculator(_maxHearingDistance);

            // Subscribe this manager to the universal event bus
            EventBus.Subscribe<FootstepEvent>(this);
        }

        public void Shutdown()
        {
            // Clean up subscriptions to avoid memory leaks
            EventBus.Unsubscribe<FootstepEvent>(this);
        }

        public void Update(WorldState gameState, Vector2 playerPosition)
        {
            // Cache these references so asynchronous OnEvent callbacks can read them immediately
            _currentGameState = gameState;
            _currentPlayerPosition = playerPosition;

            // Events drop directly into their respective OnEvent callbacks the frame they happen.
            UpdateSpatialLoops(gameState, playerPosition);
        }

        public void OnEvent(FootstepEvent data)
        {
            if (_currentGameState == null) return;
            if (Vector2.Distance(_currentPlayerPosition, data.Position) > _maxHearingDistance) return; // Todo: move this to the presentation layer, so we don't even send the event if it's too far away.

            TileDefinition tile = TileRegistry.Get(data.SurfaceType);
            if (tile.FootstepSound.HasValue)
            {
                AudioEvent ev = new AudioEvent
                {
                    Type = AudioEventType.TrackingSpatial,
                    Sound = tile.FootstepSound.Value,
                    EntityId = data.EntityId,
                    Looping = false
                };

                ProcessEvent(ev, _currentGameState, _currentPlayerPosition);
            }
        }

        private void ProcessEvent(AudioEvent ev, WorldState gameState, Vector2 playerPosition)
        {
            SoundEffect? template = AudioRegistry.GetTemplate(ev.Sound);
            if (template == null) return;

            switch (ev.Type)
            {
                case AudioEventType.StaticListener:
                    if (ev.Looping)
                    {
                        if (_staticListenerLoops.ContainsKey(ev.Sound)) break;

                        SoundEffectInstance instance = template.CreateInstance();
                        instance.IsLooped = true;
                        instance.Play();
                        _staticListenerLoops[ev.Sound] = instance;
                    }
                    else
                    {
                        template.Play(1.0f, 0.0f, 0.0f);
                    }
                    break;

                case AudioEventType.StaticSpatial:
                    var staticKey = (ev.StaticEmitterId, ev.Sound);
                    if (ev.Looping)
                    {
                        if (_staticLoops.ContainsKey(staticKey)) break;

                        SoundEffectInstance loopInstance = template.CreateInstance();
                        loopInstance.IsLooped = true;

                        AudioParameters spatialParams = _calculator.CalculateSpatialProperties(playerPosition, ev.Position);
                        loopInstance.Volume = spatialParams.Volume;
                        loopInstance.Pan = spatialParams.Pan;
                        loopInstance.Pitch = spatialParams.Pitch;
                        loopInstance.Play();

                        _staticLoops[staticKey] = (loopInstance, ev.Position);
                    }
                    else
                    {
                        AudioParameters paramsOneShot = _calculator.CalculateSpatialProperties(playerPosition, ev.Position);
                        if (paramsOneShot.Volume > 0f)
                        {
                            template.Play(paramsOneShot.Volume, paramsOneShot.Pitch, paramsOneShot.Pan);
                        }
                    }
                    break;

                case AudioEventType.TrackingSpatial:
                    var trackingKey = (ev.EntityId, ev.Sound);
                    if (!gameState.TryGetEntity(ev.EntityId, out EntityState entity)) break;

                    if (ev.Looping)
                    {
                        if (_trackingSounds.ContainsKey(trackingKey)) break;
                        SoundEffectInstance trackingInstance = template.CreateInstance();
                        trackingInstance.IsLooped = true;
                        Vector2 entPos = new Vector2(entity.Position.X, entity.Position.Y);
                        AudioParameters initialParams = _calculator.CalculateSpatialProperties(playerPosition, entPos);
                        trackingInstance.Volume = initialParams.Volume;
                        trackingInstance.Pan = initialParams.Pan;
                        trackingInstance.Pitch = initialParams.Pitch;
                        trackingInstance.Play();
                        _trackingSounds[trackingKey] = trackingInstance;
                    }
                    else
                    {
                        Vector2 entPos = new Vector2(entity.Position.X, entity.Position.Y);
                        AudioParameters oneShotParams = _calculator.CalculateSpatialProperties(playerPosition, entPos);
                        if (oneShotParams.Volume > 0f)
                        {
                            template.Play(oneShotParams.Volume, oneShotParams.Pitch, oneShotParams.Pan);
                        }
                    }
                    break;

                case AudioEventType.StopTracking:
                    // Exclusively handles tracked looping sounds tied to an entity.
                    // To stop a static loop, use StopStatic. To stop a listener loop, use StopStaticListener.
                    var entityKey = (ev.EntityId, ev.Sound);
                    if (_trackingSounds.TryGetValue(entityKey, out var entInst))
                    {
                        entInst.Stop();
                        entInst.Dispose();
                        _trackingSounds.Remove(entityKey);
                    }
                    break;

                case AudioEventType.StopStatic:
                    var staticStopKey = (ev.StaticEmitterId, ev.Sound);
                    if (_staticLoops.TryGetValue(staticStopKey, out var staticEntry))
                    {
                        staticEntry.Instance.Stop();
                        staticEntry.Instance.Dispose();
                        _staticLoops.Remove(staticStopKey);
                    }
                    break;

                case AudioEventType.StopStaticListener:
                    // Exclusively handles non-spatial looping listener sounds.
                    if (_staticListenerLoops.TryGetValue(ev.Sound, out var staticListenerInst))
                    {
                        staticListenerInst.Stop();
                        staticListenerInst.Dispose();
                        _staticListenerLoops.Remove(ev.Sound);
                    }
                    break;
            }
        }

        private void UpdateSpatialLoops(WorldState gameState, Vector2 playerPosition)
        {
            _deadTrackingCache.Clear();
            _deadStaticCache.Clear();
            foreach (var kvp in _trackingSounds)
            {
                if (kvp.Value.State == SoundState.Stopped)
                {
                    _deadTrackingCache.Add(kvp.Key);
                    continue;
                }
                if (gameState.TryGetEntity(kvp.Key.EntityId, out EntityState entity))
                {
                    Vector2 entPos = new Vector2(entity.Position.X, entity.Position.Y);
                    AudioParameters runtimeParams = _calculator.CalculateSpatialProperties(playerPosition, entPos);
                    kvp.Value.Volume = runtimeParams.Volume;
                    kvp.Value.Pan = runtimeParams.Pan;
                    kvp.Value.Pitch = runtimeParams.Pitch;
                }
                else
                {
                    _deadTrackingCache.Add(kvp.Key);
                }
            }
            for (int i = 0; i < _deadTrackingCache.Count; i++)
            {
                var key = _deadTrackingCache[i];
                _trackingSounds[key].Dispose();
                _trackingSounds.Remove(key);
            }
            // Pass B: Update static environment emitters
            foreach (var kvp in _staticLoops)
            {
                if (kvp.Value.Instance.State == SoundState.Stopped)
                {
                    _deadStaticCache.Add(kvp.Key);
                    continue;
                }
                AudioParameters runtimeParams = _calculator.CalculateSpatialProperties(playerPosition, kvp.Value.Position);
                kvp.Value.Instance.Volume = runtimeParams.Volume;
                kvp.Value.Instance.Pan = runtimeParams.Pan;
                kvp.Value.Instance.Pitch = runtimeParams.Pitch;
            }
            for (int i = 0; i < _deadStaticCache.Count; i++)
            {
                var key = _deadStaticCache[i];
                _staticLoops[key].Instance.Dispose();
                _staticLoops.Remove(key);
            }
        }
    }
}