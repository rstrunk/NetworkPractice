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

        public LocalSimulation(WorldGrid grid, WorldState? initialState = null)
        {
            if (initialState == null) //multiplayer path
                GameState = new WorldState();
            else
                GameState = initialState;
            _grid = grid;

            _applyInputSystem = new ApplyInputSystem(GameState);
            _resolveMovementSystem = new ResolveMovementSystem(_grid, GameState);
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