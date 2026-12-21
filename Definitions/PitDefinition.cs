namespace NetworkPractice
{
    public class PitDefinition : BuildingDefinition
    {
        public PitDefinition()
        {
            WidthInTiles = 6;
            HeightInTiles = 6;
            SafeToSpawn = false;
            Sound = SoundId.PitLoop;
            Type = FeatureType.Pit;
        }
    }
}