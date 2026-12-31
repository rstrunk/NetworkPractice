namespace NetworkPractice
{
    public abstract class EntityDefinition
    {
        public int HeightInTiles;
        public int WidthInTiles;
        public int BaseMaxHealth;
        public bool IsPassable;
        public abstract EntityType Type { get; }
    }
}