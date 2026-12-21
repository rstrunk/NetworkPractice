using System;
using System.Collections.Generic;

namespace NetworkPractice
{
    public class WorldState
    {
        public EntityState[] Entities = Array.Empty<EntityState>();
        public FeatureState[] Features = Array.Empty<FeatureState>();
        public int Tick;

        private readonly Dictionary<string, int> _entityIndex = new();

        public void RebuildIndex()
        {
            _entityIndex.Clear();
            for (int i = 0; i < Entities.Length; i++)
            {
                _entityIndex[Entities[i].Id] = i;
            }
        }

        public bool TryGetEntity(string id, out EntityState entity)
        {
            if (_entityIndex.TryGetValue(id, out int index))
            {
                entity = Entities[index];
                return true;
            }
            entity = default!;
            return false;
        }

        public WorldState Clone()
        {
            WorldState clone = new WorldState();
            clone.Tick = Tick;
            clone.Entities = new EntityState[Entities.Length];
            for (int i = 0; i < Entities.Length; i++)
            {
                clone.Entities[i] = new EntityState
                {
                    Id = Entities[i].Id,
                    Type = Entities[i].Type,
                    Position = Entities[i].Position,
                    Velocity = Entities[i].Velocity,
                    FacingDirection = Entities[i].FacingDirection,
                    Grounded = Entities[i].Grounded,
                    GroundVelocity = Entities[i].GroundVelocity,
                    CurrentHealth = Entities[i].CurrentHealth,
                    CurrentMaxHealth = Entities[i].CurrentMaxHealth,
                    IsStatic = Entities[i].IsStatic
                };
            }
            clone.RebuildIndex();
            return clone;
        }
    }
}