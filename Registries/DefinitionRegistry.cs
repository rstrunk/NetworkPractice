using System.Collections.Generic;

namespace NetworkPractice
{
    public static class DefinitionRegistry
    {
        private static Dictionary<string, EntityDefinition> _entityDefinitions = new Dictionary<string, EntityDefinition>();

        static DefinitionRegistry()
        {
            // All entity definitions live isolated here
            _entityDefinitions.Add("player", new PlayerDefinition());
        }

        public static EntityDefinition GetEntityDefinition(string id)
        {
            if (_entityDefinitions.TryGetValue(id, out var def))
                return def;
            else
throw new KeyNotFoundException($"No entity definition found for id: {id}");
        }
    }
}