using System.Collections.Generic;

namespace NetworkPractice
{
    public static class DefinitionRegistry
    {
        private static Dictionary<EntityType, EntityDefinition> _entityDefinitions = new Dictionary<EntityType, EntityDefinition>();
        private static Dictionary<FeatureType, FeatureDefinition> _featureDefinitions = new Dictionary<FeatureType, FeatureDefinition>();

        static DefinitionRegistry()
        {
            // All entity definitions live isolated here
            _entityDefinitions.Add(EntityType.Player, new PlayerDefinition());

            //Feature definitions live here
            _featureDefinitions.Add(FeatureType.Wall, new WallDefinition());
            _featureDefinitions.Add(FeatureType.Pit, new PitDefinition());
        }

        public static EntityDefinition GetEntityDefinition(EntityType id)
        {
            if (_entityDefinitions.TryGetValue(id, out var def))
                return def;
            else
                throw new KeyNotFoundException($"No entity definition found for id: {id}");
        }

        public static FeatureDefinition GetFeatureDefinition(FeatureType id)
        {
            if (_featureDefinitions.TryGetValue(id, out var def))
                return def;
            else
                throw new KeyNotFoundException($"No feature definition found for id: {id}");
        }
    }
}