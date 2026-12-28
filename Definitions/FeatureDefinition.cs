namespace NetworkPractice
{
    public abstract class FeatureDefinition
    {
        public int WidthInTiles;
        public int HeightInTiles;
        public bool SafeToSpawn;
        public SoundId Sound;
        public abstract FeatureType Type { get; }
    }
}