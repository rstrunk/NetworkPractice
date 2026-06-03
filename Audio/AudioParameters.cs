namespace NetworkPractice
{
    public readonly struct AudioParameters
    {
        public readonly float Volume;
        public readonly float Pan;
        public readonly float Pitch;

        public AudioParameters(float volume, float pan, float pitch)
        {
            Volume = volume;
            Pan = pan;
            Pitch = pitch;
        }
    }
}
