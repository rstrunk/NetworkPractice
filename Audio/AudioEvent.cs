using System;
using Microsoft.Xna.Framework;

namespace NetworkPractice
{
    public readonly record struct AudioEvent
    {
        public AudioEventType Type { get; init; }
        public SoundId Sound { get; init; }
        public string EntityId { get; init; }
        public int StaticEmitterId { get; init; }
        public Vector2 Position { get; init; }
        public bool Looping { get; init; }

        // StaticListener — full-volume, non-spatial sound (music, global UI cues).
        // Also used for StopStaticListener (looping ignored on stop).
        public static AudioEvent StaticListener(SoundId sound, bool looping = false)
        {
            return new AudioEvent
            {
                Type = AudioEventType.StaticListener,
                Sound = sound,
                Looping = looping
            };
        }

        // Static Spatial — spatial sound anchored to a fixed world position.
        // Prefer an explicit emitterId for any emitter you'll need to stop later.
        // The position fallback is a convenience for fire-and-forget static sounds.
        public static AudioEvent StaticSpatial(SoundId sound, Vector2 position, int emitterId, bool looping = false)
        {
            return new AudioEvent
            {
                Type = AudioEventType.StaticSpatial,
                Sound = sound,
                Position = position,
                StaticEmitterId = emitterId,
                Looping = looping
            };
        }

        // Tracking Spatial — spatial sound that follows an entity each frame.
        public static AudioEvent TrackingSpatial(SoundId sound, string entityId, bool looping = false)
        {
            return new AudioEvent
            {
                Type = AudioEventType.TrackingSpatial,
                Sound = sound,
                EntityId = entityId,
                Looping = looping
            };
        }

        public static AudioEvent StopTracking(SoundId sound, string entityId)
        {
            return new AudioEvent
            {
                Type = AudioEventType.StopTracking,
                Sound = sound,
                EntityId = entityId
            };
        }

        // Prefer an explicit emitterId for any emitter you'll need to stop later.
        // The position fallback mirrors the key generated when the loop was started.
        public static AudioEvent StopStatic(SoundId sound, int emitterId, Vector2 position = default)
        {
            return new AudioEvent
            {
                Type = AudioEventType.StopStatic,
                Sound = sound,
                StaticEmitterId = emitterId
            };
        }

        public static AudioEvent StopStaticListener(SoundId sound)
        {
            return new AudioEvent
            {
                Type = AudioEventType.StopStaticListener,
                Sound = sound
            };
        }
    }
}
