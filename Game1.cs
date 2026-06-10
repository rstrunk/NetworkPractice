using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using System;
using System.Collections.Generic;

namespace NetworkPractice;

public class Game1 : Game
{
    //debugging variables
    private bool _started = false;
    WorldState _initialState;
    WorldGrid _grid;

    //Real variables
    private GraphicsDeviceManager _graphics;
    private SpriteBatch? _spriteBatch;
    private AudioRegistry _audioRegistry;
    private AudioManager _audioManager;
    private FootstepTracker _footstepTracker;
    private NetworkManager? _networkManager;
    private ISimulation? _simulation;
    private Controller _controller = new Controller("player_1");
    private KeyboardState _previousKeyboardState;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _audioRegistry = new AudioRegistry();
        _audioManager = new AudioManager(_audioRegistry);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _audioRegistry.LoadAllContent(Content);
        _grid = new WorldGrid(6, 10);

         _initialState = new WorldState
        {
            Tick = 0,
            Entities = new EntityState[]
            {
                new EntityState
                {
                    Id = "player_1",
                    Type = "player",
                    Position = new System.Numerics.Vector2(100, 2000),
                    Velocity = System.Numerics.Vector2.Zero,
                    FacingDirection = 1,
                    Grounded = false,
                    GroundVelocity = System.Numerics.Vector2.Zero,
                    CurrentHealth = 100,
                    CurrentMaxHealth = 100,
                    IsStatic = false
                }
            }
        };
_footstepTracker = new FootstepTracker(_initialState, _grid);
        
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        if (!_started)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.H))
            {
                _networkManager = new NetworkManager();
                _networkManager.StartServer(12345);
                LocalSimulation local = new LocalSimulation(_initialState, _grid);
                _simulation = new ServerSimulation(local, _networkManager, new InputBuffer());
                _started = true;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.J))
            {
                _networkManager = new NetworkManager();
                _networkManager.StartClient("127.0.0.1", 12345);
                _simulation = new ClientSimulation(_networkManager, _grid);
                _started = true;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                _simulation = new LocalSimulation(_initialState, _grid);
                _started = true;
            }
        }
        if (_simulation != null)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            ControllerInput localInput = _controller.Update(Keyboard.GetState(), _previousKeyboardState);
            WorldState? state = _simulation.Update(new ControllerInput[] { localInput }, deltaTime);
            if (state?.Entities != null && state.Entities.Length > 0)
            {
                Console.WriteLine($"Tick: {state.Tick} Position: {state.Entities[0].Position}, Velocity {state.Entities[0].Velocity}, Grounded {state.Entities[0].Grounded}");
                                _footstepTracker.Update(state);                
_audioManager.Update(state, state.Entities[0].Position);
            }
            _previousKeyboardState = Keyboard.GetState();
            base.Update(gameTime);
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        base.Draw(gameTime);
    }
}