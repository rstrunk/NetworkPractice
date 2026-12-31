namespace NetworkPractice
{
    public class WallDefinition : BuildingDefinition
    {
        public override FeatureType Type => FeatureType.Wall;
        
        public WallDefinition()
        {
            WidthInTiles = 6;
            HeightInTiles = 6;
            SafeToSpawn = false;
            Sound = SoundId.WallLoop;
             MaxBricks = 50;
        }
    }
}