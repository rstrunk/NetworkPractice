using System.Numerics;
using System.Collections.Generic;

namespace NetworkPractice
{
    public class LocalSimulation : ISimulation
    {
        public WorldState GameState;
        private WorldGrid _grid;        
        private ApplyInputSystem _applyInputSystem;
        private ResolveMovementSystem _resolveMovementSystem;

        public LocalSimulation(WorldState gameState, WorldGrid grid)
        {
            GameState = gameState;
            _grid = grid;
            
            _applyInputSystem = new ApplyInputSystem(gameState);
            _resolveMovementSystem = new ResolveMovementSystem(_grid, gameState);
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