using System;
using Microsoft.Xna.Framework;

namespace NetworkPractice
{
    public class AudioCalculator
    {
        private readonly float _maxHearingDistance;

        public AudioCalculator(float maxHearingDistance)
        {
            _maxHearingDistance = maxHearingDistance;
        }

        public AudioParameters CalculateSpatialProperties(Vector2 listenerPosition, Vector2 sourcePosition)
        {
            float distance = Vector2.Distance(listenerPosition, sourcePosition);
            if (distance >= _maxHearingDistance)
            {
                return new AudioParameters(0f, 0f, CalculatePitch(listenerPosition, sourcePosition));
            }

            // Exponential volume curve for natural audio drop-off
            float linearVolume = 1f - (distance / _maxHearingDistance);
            float volume = MathHelper.Clamp(linearVolume * linearVolume, 0f, 1f);

            // True angular stereo pan calculation
            float pan = 0f;
            if (distance > 0f)
            {
                pan = (sourcePosition.X - listenerPosition.X) / _maxHearingDistance;
                pan = MathHelper.Clamp(pan, -1f, 1f);
            }

            float pitch = CalculatePitch(listenerPosition, sourcePosition);

            return new AudioParameters(volume, pan, pitch);
        }

        private float CalculatePitch(Vector2 listenerPosition, Vector2 sourcePosition)
        {
            const float verticalDeadZone = 24f;
            float verticalDifference = sourcePosition.Y - listenerPosition.Y;

            if (Math.Abs(verticalDifference) <= verticalDeadZone)
            {
                return 0f;
            }

            // In MonoGame, Y increases downward. A positive verticalDifference means
            // the source is below the listener: pitch down (-0.15f, more audible shift).
            // A negative difference means the source is above: subtle pitch up (+0.05f).
            // The asymmetry is intentional — sounds from below feel more foreboding,
            // while sounds from above need only a gentle cue.
            return verticalDifference > 0 ? -0.15f : 0.05f;
        }
    }
}
