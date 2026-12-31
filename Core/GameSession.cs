using Microsoft.Xna.Framework.Input;
using System;

namespace NetworkPractice;

public class GameSession
{
    private enum SessionState { Unstarted, Lobby, Playing }
    private SessionState _state = SessionState.Unstarted;
    private readonly PresentationManager _presentationManager;
    private NetworkManager? _networkManager;
    private ClientSimulation? _simulation;
    private ServerSimulation? _serverSimulation;
    private readonly Controller _controller = new Controller();
    private KeyboardState _previousKeyboardState;

    public GameSession()
    {
        _presentationManager = new PresentationManager();
    }

    public void Update(KeyboardState keyboardState, float deltaTime)
    {
        if (_state == SessionState.Unstarted)
        {
            if (keyboardState.IsKeyDown(Keys.H))
            {
                _networkManager = new NetworkManager();
                _networkManager.StartServer(12345);
                _serverSimulation = new ServerSimulation(_networkManager, new InputBuffer());
                _state = SessionState.Lobby;
            }
            if (keyboardState.IsKeyDown(Keys.J))
            {
                _networkManager = new NetworkManager();
                _networkManager.StartClient("127.0.0.1", 12345);
                _state = SessionState.Lobby;
            }
            if (keyboardState.IsKeyDown(Keys.S))
            {
                _serverSimulation = new ServerSimulation(_networkManager, new InputBuffer());
                _state = SessionState.Lobby;
            }
        }

        if (_state == SessionState.Lobby)
        {
            if (_serverSimulation != null && _networkManager == null) //single player path
            {
                var (entityId, initialState) = _serverSimulation.SpawnLocalPlayer();
                _simulation = new ClientSimulation(initialState, entityId, _serverSimulation.Grid);
                _presentationManager.EnterWorld(initialState, _serverSimulation.Grid);
                _state = SessionState.Playing;
            }
        }

        if (_state == SessionState.Playing)
        {
            if (_simulation == null)
                throw new InvalidOperationException("Entered Playing without a ClientSimulation.");

            ControllerInput localInput = _controller.Update(keyboardState, _previousKeyboardState);
            WorldState? state = _simulation.Update(new ControllerInput[] { localInput }, deltaTime);
            if (state?.Entities != null && state.Entities.Length > 0)
            {
                Console.WriteLine($"Tick: {state.Tick} Position: {state.Entities[0].Position}, Velocity {state.Entities[0].Velocity}, Grounded {state.Entities[0].Grounded}");
                _presentationManager.Update(state, _simulation.ControlledEntityId);
            }
        }
        _previousKeyboardState = keyboardState;
    }
}