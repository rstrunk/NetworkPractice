using System.Collections.Generic;
using System.Numerics;

namespace NetworkPractice
{
    public class FootstepTracker
    {
        private float unitsPerStep = 32f;
        private readonly Dictionary<string, float> _distanceTrackers = new();
        private WorldState _lastState;
        private WorldGrid _grid;

        public FootstepTracker(WorldState state, WorldGrid grid)
        {
            _lastState = state;
            if (_lastState.Entities != null)
            {
                foreach (var entity in _lastState.Entities)
                {
                    if (entity.Id != null)
                        _distanceTrackers[entity.Id] = 0f;
                }
            }
            _grid = grid;
        }

        public void Update(WorldState currentState)
        {
            if (currentState == null) return;

            foreach (EntityState entity in currentState.Entities)
            {
                if (!entity.Grounded) continue; // Only track grounded movement for footsteps

                // Update distance trackers for all entities based on how far they've moved since the last update        
                if (!_lastState.TryGetEntity(entity.Id, out var lastEntity)) continue; // New entity, no footsteps to track yet

                if (!_distanceTrackers.ContainsKey(entity.Id)) _distanceTrackers[entity.Id] = 0f; // Initialize tracker for new entities that weren't in the last state

                float distanceMoved = Vector2.Distance(lastEntity.Position, entity.Position);
                if (distanceMoved <= 0) continue; // Ignore very small movements that could be noise

                _distanceTrackers[entity.Id] += distanceMoved;

                //Now check distance to see if we've crossed the threshold for a footstep event
                if (_distanceTrackers[entity.Id] >= unitsPerStep)
                {
                    _distanceTrackers[entity.Id] -= unitsPerStep;

                    EntityDefinition definition = DefinitionRegistry.GetEntityDefinition(entity.Type);
                    float entityX = entity.FacingDirection == 1
    ? entity.Position.X + (definition.WidthInTiles * _grid.TileSize)
    : entity.Position.X;
                    TileType surface = _grid.GetTile(new Vector2(entityX, entity.Position.Y), definition);
                    if (surface == TileType.Empty) continue;
                    EventBus.Publish(new FootstepEvent
                    {
                        EntityId = entity.Id,
                        Position = new Vector2(entityX, entity.Position.Y),
                        SurfaceType = surface
                    });
                }
            }
            _lastState = currentState.Clone(); // Cache the current state for the next update cycle                       
        }
    }
}