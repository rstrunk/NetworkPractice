using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace NetworkPractice
{
    public class AudioManager :
        IEventListener<FootstepEvent>
    //More to come
    {
        private readonly AudioRegistry _registry;
        private readonly AudioCalculator _calculator;
        private float _maxHearingDistance = 800f;

        private readonly List<(string EntityId, string SoundId)> _deadTrackingCache = new List<(string EntityId, string SoundId)>();
        private readonly List<(string EmitterId, string SoundId)> _deadStaticCache = new List<(string EmitterId, string SoundId)>();

        private readonly Dictionary<(string EntityId, string SoundId), SoundEffectInstance> _trackingSounds
            = new Dictionary<(string EntityId, string SoundId), SoundEffectInstance>();

        private readonly Dictionary<(string EmitterId, string SoundId), (SoundEffectInstance Instance, Vector2 Position)> _staticLoops
            = new Dictionary<(string EmitterId, string SoundId), (SoundEffectInstance Instance, Vector2 Position)>();

        private readonly Dictionary<string, SoundEffectInstance> _staticListenerLoops
            = new Dictionary<string, SoundEffectInstance>();

        // Cache state references locally so they are available during asynchronous event callbacks
        private WorldState _currentGameState;
        private Vector2 _currentPlayerPosition;

        public AudioManager(AudioRegistry registry)
        {
            _registry = registry;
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
            if (Vector2.Distance(_currentPlayerPosition, data.Position) > _maxHearingDistance) return; // Quick check to skip processing if too far away

            EntityDefinition definition = DefinitionRegistry.GetEntityDefinition(data.EntityId);
            TileDefinition tile = TileRegistry.Get(data.SurfaceType);
             // Map the gameplay fact into a localized AudioEvent struct
            AudioEvent ev = new AudioEvent
            {
                Type = AudioEventType.TrackingSpatial,
                SoundId = tile.FootstepSoundKey,
                EntityId = data.EntityId.ToString(),
                Looping = false
            };

            ProcessEvent(ev, _currentGameState, _currentPlayerPosition);
        }

        private void ProcessEvent(AudioEvent ev, WorldState gameState, Vector2 playerPosition)
        {
            SoundEffect? template = _registry.GetTemplate(ev.SoundId);
            if (template == null) return;

            switch (ev.Type)
            {
                // ... exactly as you wrote it before ...
                case AudioEventType.TrackingSpatial:
                    var trackingKey = (ev.EntityId, ev.SoundId);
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
                    // ... rest of your switch cases continue uninterrupted ...
            }
        }

        private void UpdateSpatialLoops(WorldState gameState, Vector2 playerPosition)
        {
            // ... your optimized spatial logic loop continues here completely untouched ...
        }
    }
}