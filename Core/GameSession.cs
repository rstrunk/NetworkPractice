using Microsoft.Xna.Framework.Input;
using System;

namespace NetworkPractice;

public class GameSession
{
    private enum SessionState { Unstarted, Lobby, Playing }
    private SessionState _state = SessionState.Unstarted; private AudioManager _audioManager;
    private FootstepTracker _footstepTracker;
    private NetworkManager? _networkManager;
    private ClientSimulation? _simulation;
    private ServerSimulation? _serverSimulation;
    private Controller _controller = new Controller("player_1");
    private KeyboardState _previousKeyboardState;
    
    public GameSession()
    {
        _audioManager = new AudioManager();
    }

    public void Initialize()
    {
                //todo: set up presentation layer
                //todo: move this to presentation layer. _footstepTracker = new FootstepTracker(_initialState, _grid);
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

if(_state == SessionState.Lobby)
        {
            if (_serverSimulation != null && _networkManager == null) //single player path
            {
                var (entityId, initialState) = _serverSimulation.SpawnLocalPlayer();
                _simulation = new ClientSimulation(initialState, entityId, _serverSimulation.Grid);
                _state = SessionState.Playing;
            }
        }

        if (_state == SessionState.Playing)
        {
            ControllerInput localInput = _controller.Update(keyboardState, _previousKeyboardState);
            WorldState? state = _simulation.Update(new ControllerInput[] { localInput }, deltaTime);
            if (state?.Entities != null && state.Entities.Length > 0)
            {
                Console.WriteLine($"Tick: {state.Tick} Position: {state.Entities[0].Position}, Velocity {state.Entities[0].Velocity}, Grounded {state.Entities[0].Grounded}");
                // TODO: replace with PresentationManager once implemented
                _footstepTracker.Update(state);
                _audioManager.Update(state, state.Entities[0].Position);
            }
        }

        _previousKeyboardState = keyboardState;
    }
}