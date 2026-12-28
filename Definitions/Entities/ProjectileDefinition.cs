namespace NetworkPractice
{
    public class ProjectileDefinition : EntityDefinition
    {
        public override EntityType Type => EntityType.Projectile;
        public float Lifespan;
        public string? SourceEntityId;
    }
}