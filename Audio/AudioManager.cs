using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace NetworkPractice
{
    public class AudioManager
    {
        private readonly AudioRegistry _registry;
        private readonly AudioCalculator _calculator;

        // Zero-allocation frame caches for dead-entry cleanup
        private readonly List<(string EntityId, string SoundId)> _deadTrackingCache = new List<(string EntityId, string SoundId)>();
        private readonly List<(string EmitterId, string SoundId)> _deadStaticCache = new List<(string EmitterId, string SoundId)>();

        private readonly Dictionary<(string EntityId, string SoundId), SoundEffectInstance> _trackingSounds
            = new Dictionary<(string EntityId, string SoundId), SoundEffectInstance>();

        // Instance and position stored together to eliminate parallel-dictionary footgun.
        private readonly Dictionary<(string EmitterId, string SoundId), (SoundEffectInstance Instance, Vector2 Position)> _staticLoops
            = new Dictionary<(string EmitterId, string SoundId), (SoundEffectInstance Instance, Vector2 Position)>();

        private readonly Dictionary<string, SoundEffectInstance> _staticListenerLoops
            = new Dictionary<string, SoundEffectInstance>();

        public AudioManager(AudioRegistry registry, float maxHearingDistance = 800f)
        {
            _registry = registry;
            _calculator = new AudioCalculator(maxHearingDistance);
        }

        public void Update(WorldState gameState, Vector2 playerPosition)
        {
            while (AudioService.TryDequeue(out AudioEvent ev))
            {
                ProcessEvent(ev, gameState, playerPosition);
            }

            UpdateSpatialLoops(gameState, playerPosition);
        }

        private void ProcessEvent(AudioEvent ev, WorldState gameState, Vector2 playerPosition)
        {
            SoundEffect? template = _registry.GetTemplate(ev.SoundId);
            if (template == null) return;

            // Duplicate loop-start events are silently ignored on all emitter types.
            // If a sound is already playing, the caller is being redundant.
            // To restart a loop, post a stop event first, then re-post the start.
            switch (ev.Type)
            {
                case AudioEventType.StaticListener:
                    if (ev.Looping)
                    {
                        if (_staticListenerLoops.ContainsKey(ev.SoundId)) break;

                        SoundEffectInstance instance = template.CreateInstance();
                        instance.IsLooped = true;
                        instance.Play();
                        _staticListenerLoops[ev.SoundId] = instance;
                    }
                    else
                    {
                        template.Play(1.0f, 0.0f, 0.0f);
                    }
                    break;

                case AudioEventType.StaticSpatial:
                    if (ev.StaticEmitterId == null) break;
                    var staticKey = (ev.StaticEmitterId, ev.SoundId);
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

                case AudioEventType.StopTracking:
                    // Exclusively handles tracked looping sounds tied to an entity.
                    // To stop a static loop, use StopStatic. To stop a listener loop, use StopStaticListener.
                    var entityKey = (ev.EntityId, ev.SoundId);
                    if (_trackingSounds.TryGetValue(entityKey, out var entInst))
                    {
                        entInst.Stop();
                        entInst.Dispose();
                        _trackingSounds.Remove(entityKey);
                    }
                    break;

                case AudioEventType.StopStatic:
                    if (ev.StaticEmitterId == null) break;
                    var staticStopKey = (ev.StaticEmitterId, ev.SoundId);
                    if (_staticLoops.TryGetValue(staticStopKey, out var staticEntry))
                    {
                        staticEntry.Instance.Stop();
                        staticEntry.Instance.Dispose();
                        _staticLoops.Remove(staticStopKey);
                    }
                    break;

                case AudioEventType.StopStaticListener:
                    // Exclusively handles non-spatial looping listener sounds.
                    if (_staticListenerLoops.TryGetValue(ev.SoundId, out var staticListenerInst))
                    {
                        staticListenerInst.Stop();
                        staticListenerInst.Dispose();
                        _staticListenerLoops.Remove(ev.SoundId);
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
