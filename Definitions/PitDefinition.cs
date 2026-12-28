namespace NetworkPractice
{
    public class PitDefinition : BuildingDefinition
    {
        public override FeatureType Type => FeatureType.Pit;
        public PitDefinition()
        {
            WidthInTiles = 6;
            HeightInTiles = 6;
            SafeToSpawn = false;
            Sound = SoundId.PitLoop;
        }
    }
}