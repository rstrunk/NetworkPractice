namespace NetworkPractice
{
    public class WallDefinition : BuildingDefinition
    {
        public WallDefinition()
        {
            WidthInTiles = 6;
            HeightInTiles = 6;
            SafeToSpawn = false;
            Sound = SoundId.WallLoop;
            Type = FeatureType.Wall;
            MaxBricks = 50;
        }
    }
}