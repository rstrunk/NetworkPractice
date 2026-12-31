using System;
using System.Collections.Generic;

namespace NetworkPractice
{
    public class ClientSimulation : ISimulation
    {
        private readonly NetworkManager? _networkManager;
        private LocalSimulation? _localSimulation;
        private WorldState? _latestState;
        private readonly WorldGrid _grid;

        private int? _controlledEntityId;
        public int? ControlledEntityId => _controlledEntityId;
        private readonly List<(int Tick, ControllerInput Input)> _inputHistory = new();
        private const float ReconciliationThreshold = 0.01f;
        private const int MaxHistorySize = 60;

        public ClientSimulation(NetworkManager networkManager, WorldGrid grid)
        {
            _networkManager = networkManager;
            _grid = grid;
            _networkManager.WorldStateReceived += OnServerStateReceived;
            _networkManager.PlayerJoined += OnPlayerJoined;
        }

        public ClientSimulation(WorldState initialState, int controlledEntityId, WorldGrid grid)
        {
            _latestState = initialState;
            _controlledEntityId = controlledEntityId;
            _grid = grid;
            _localSimulation = new LocalSimulation(grid, initialState.Clone());
        }

        public WorldState? Update(ControllerInput[] localInputs, float deltaTime)
        {
            if (_networkManager != null)
                _networkManager.PollEvents();

            if (_localSimulation == null || _controlledEntityId is not int controlledId)
                return null;

            if (localInputs.Length > 0)
            {
                ControllerInput input = localInputs[0];
                input.EntityId = controlledId;
                localInputs = new ControllerInput[] { input };

                _inputHistory.Add((_localSimulation.GameState.Tick, input));

                if (_inputHistory.Count > MaxHistorySize)
                    _inputHistory.RemoveAt(0);

                if (_networkManager != null)
                    _networkManager.SendControllerInput(input);
            }

            return _localSimulation.Update(localInputs, deltaTime);
        }

        private void OnPlayerJoined(int entityId, WorldState state)
        {
            _controlledEntityId = entityId;
            _latestState = state.Clone();
            _localSimulation = new LocalSimulation(_grid, state.Clone());
        }

        private void OnServerStateReceived(WorldState serverState)
        {
            if (_latestState == null || serverState.Tick > _latestState.Tick)
                _latestState = serverState.Clone();

            if (_localSimulation == null || _controlledEntityId is not int controlledId)
                return;

            if (!serverState.TryGetEntity(controlledId, out EntityState serverEntity))
                return;

            if (!_localSimulation.GameState.TryGetEntity(controlledId, out EntityState predictedEntity))
                return;

            float positionError = System.Numerics.Vector2.Distance(serverEntity.Position, predictedEntity.Position);
            if (positionError <= ReconciliationThreshold)
                return;

            _localSimulation.GameState = serverState.Clone();

            List<(int Tick, ControllerInput Input)> inputsToReplay = _inputHistory.FindAll(
                entry => entry.Tick > serverState.Tick
            );

            foreach (var (tick, input) in inputsToReplay)
            {
                _localSimulation.Update(new ControllerInput[] { input }, 1f / 60f);
            }
        }
    }
}