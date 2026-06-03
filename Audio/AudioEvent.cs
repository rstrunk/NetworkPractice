using System;
using Microsoft.Xna.Framework;

namespace NetworkPractice
{
    public readonly record struct AudioEvent
    {
        public AudioEventType Type { get; init; }
        public string SoundId { get; init; }
        public string EntityId { get; init; }
        public string? StaticEmitterId { get; init; }
        public Vector2 Position { get; init; }
        public bool Looping { get; init; }

        // StaticListener — full-volume, non-spatial sound (music, global UI cues).
        // Also used for StopStaticListener (looping ignored on stop).
        public static AudioEvent StaticListener(string soundId, bool looping = false)
        {
            ArgumentNullException.ThrowIfNull(soundId);
            return new AudioEvent
            {
                Type = AudioEventType.StaticListener,
                SoundId = soundId,
                Looping = looping
            };
        }

        // Static Spatial — spatial sound anchored to a fixed world position.
        // Prefer an explicit emitterId for any emitter you'll need to stop later.
        // The position fallback is a convenience for fire-and-forget static sounds.
        public static AudioEvent StaticSpatial(string soundId, Vector2 position, string? emitterId = null, bool looping = false)
        {
            ArgumentNullException.ThrowIfNull(soundId);
            return new AudioEvent
            {
                Type = AudioEventType.StaticSpatial,
                SoundId = soundId,
                Position = position,
                StaticEmitterId = emitterId ?? $"{position.X:F2}_{position.Y:F2}",
                Looping = looping
            };
        }

        // Tracking Spatial — spatial sound that follows an entity each frame.
        public static AudioEvent TrackingSpatial(string soundId, string entityId, bool looping = false)
        {
            ArgumentNullException.ThrowIfNull(soundId);
            return new AudioEvent
            {
                Type = AudioEventType.TrackingSpatial,
                SoundId = soundId,
                EntityId = entityId,
                Looping = looping
            };
        }

        public static AudioEvent StopTracking(string soundId, string entityId)
        {
            ArgumentNullException.ThrowIfNull(soundId);
            return new AudioEvent
            {
                Type = AudioEventType.StopTracking,
                SoundId = soundId,
                EntityId = entityId
            };
        }

        // Prefer an explicit emitterId for any emitter you'll need to stop later.
        // The position fallback mirrors the key generated when the loop was started.
        public static AudioEvent StopStatic(string soundId, string emitterId, Vector2 position = default)
        {
            ArgumentNullException.ThrowIfNull(soundId);
            return new AudioEvent
            {
                Type = AudioEventType.StopStatic,
                SoundId = soundId,
                StaticEmitterId = emitterId ?? $"{position.X:F2}_{position.Y:F2}"
            };
        }

        public static AudioEvent StopStaticListener(string soundId)
        {
            ArgumentNullException.ThrowIfNull(soundId);
            return new AudioEvent
            {
                Type = AudioEventType.StopStaticListener,
                SoundId = soundId
            };
        }
    }
}
