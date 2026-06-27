using System;
using System.Collections.Generic;

namespace NetworkPractice
{
    public class ServerSimulation : ISimulation
    {
        private readonly LocalSimulation _localSimulation;
        private readonly NetworkManager? _networkManager; //null if single player
        private readonly InputBuffer _inputBuffer;
        public WorldGrid Grid;
        private int _nextEntityId = 0;
        public List<PlayerRosterEntry> PlayerRoster = new List<PlayerRosterEntry>();

        public ServerSimulation(NetworkManager? networkManager, InputBuffer inputBuffer)
        {
            _networkManager = networkManager;
            _inputBuffer = inputBuffer;
            Grid = new WorldGrid(6, 100); //todo: make dynamic
            _localSimulation = new LocalSimulation(Grid);
            if (_networkManager != null)
            {
                _networkManager.ControllerInputReceived += input => _inputBuffer.AddInput(_localSimulation.GameState.Tick, input);
                _networkManager.OnPlayerConnected = (peer) => SpawnPlayer(peer);
            }
        }

        //used for networked play
        private void SpawnPlayer(LiteNetLib.NetPeer peer)
        {
            string entityId = SpawnEntity(EntityTypes.Player);
            PlayerRoster.Add(new PlayerRosterEntry(peer, entityId));

            // Send PlayerJoined packet to the connecting client
            _networkManager.SendPlayerJoined(peer, entityId, _localSimulation.GameState);
        }

        //used for solo play
        public (string, WorldState) SpawnLocalPlayer()
        {
            string entityId = SpawnEntity(EntityTypes.Player);
            PlayerRoster.Add(new PlayerRosterEntry(null, entityId));
            return (entityId, _localSimulation.GameState);
        }

        private string SpawnEntity(EntityTypes entityType)
        {
            string entityId = $"{entityType.ToString().ToLower()} {_nextEntityId}"; //Todo: remove once we have proper spawning logic

            EntityState newPlayer = new EntityState
            {
                Id = entityId,
                Type = "player", //todo: make integer in EntityState and use enum
                Position = new System.Numerics.Vector2(100, 200), // placeholder spawn
                Velocity = System.Numerics.Vector2.Zero,
                FacingDirection = 1,
                Grounded = false,
                GroundVelocity = System.Numerics.Vector2.Zero,
                CurrentHealth = 100,
                CurrentMaxHealth = 100,
                IsStatic = false
            };

            // Add new entity to world state
            EntityState[] current = _localSimulation.GameState.Entities;
            EntityState[] updated = new EntityState[current.Length + 1];
            Array.Copy(current, updated, current.Length);
            updated[current.Length] = newPlayer;
            _localSimulation.GameState.Entities = updated;
            _nextEntityId++;
            return entityId;
        }

        public WorldState? Update(ControllerInput[] localInputs, float deltaTime)
        {
            _networkManager.PollEvents();
            int tick = _localSimulation.GameState.Tick;

            foreach (ControllerInput input in localInputs)
            {
                _inputBuffer.AddInput(tick, input);
            }

            WorldState? newState = _localSimulation.Update(_inputBuffer.GetReadyInputs(tick), deltaTime);
            if (newState != null)
                _networkManager.SendWorldState(newState);
            return newState;
        }
    }
}