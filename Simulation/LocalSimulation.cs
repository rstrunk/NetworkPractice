using System.Numerics;
using System.Collections.Generic;

namespace NetworkPractice
{
    public class LocalSimulation : ISimulation
    {
        public WorldState GameState;
        private WorldGrid _grid;
        private Dictionary<string, EntityDefinition> _definitions;

        private ApplyInputSystem _applyInputSystem;
        private ResolveMovementSystem _resolveMovementSystem;

        public LocalSimulation(WorldState gameState, WorldGrid grid, Dictionary<string, EntityDefinition> definitions)
        {
            GameState = gameState;
            _grid = grid;
            _definitions = definitions;
            _applyInputSystem = new ApplyInputSystem(_definitions, gameState);
            _resolveMovementSystem = new ResolveMovementSystem(_grid, _definitions, gameState);
        }

        public WorldState? Update(ControllerInput[] controllerInputs, float deltaTime)
        {
            _applyInputSystem.Update(controllerInputs);
            _resolveMovementSystem.Update(deltaTime);
            GameState.Tick++;
            GameState.RebuildIndex();
            return GameState;
        }
    }
}