using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheDarkKnight.Debugging;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Screens;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Data;
using TheDarkKnight.Game.Components.Drawing.PlayerDrawComponents;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Managers
{
    /// <summary>
    /// Manages the screens and handles transitions, rendering, and game state changes.
    /// </summary>
    public class ScreenManager
    {
        // Game control objects
        private readonly InputManager _inputManager;
        private readonly MouseCursorControl _mouseCursorControl;
        private GameState _gameState = GameState.StartScreen;
        private GameState _previousGameState = GameState.StartScreen;
        private readonly ScreenSize _screenSize;
        private readonly GraphicsDeviceManager _graphicsDeviceManager;
        private readonly GraphicsDevice _graphics;
        private Game _game;
        
        // Screens and UI components
        private readonly MainMenu _mainMenu;
        private readonly AchievementScreen _achievementScreen;
        private readonly OptionsScreen _optionsScreen;
        private readonly PauseMenu _pauseMenu;
        private readonly WinningScreen _winningScreen;
        private readonly GameOverScreen _gameOverScreen;
        private readonly Shop _shop;
        private readonly Shop2 _shop2;
        private readonly Shop3 _shop3;
        private ScreenStack _screenStack;
        
        // New UI
        private readonly Hud _hud;
        private readonly BackPack _backpack;
        private readonly MapScreen _mapScreen;
        

    // Graphics-related objects
        private readonly DebugConsole _debugConsole;
        private readonly SpriteFont _font;
        private readonly SpriteFont _mainFont;
        private readonly ContentManager _content;
        private readonly SpriteBatch  _spriteBatch;
        
        private bool originMainMenu = true;
        
        private double _gameIsOverCounter = 0;

        /// <summary>
        /// Initializes the ScreenManager with essential components and screen configurations.
        /// </summary>
        public ScreenManager(
            InputManager inputManager,
            GraphicsDeviceManager graphicsDeviceManager,
            GraphicsDevice graphics,
            GraphicManager graphicManager,
            ContentManager content,
            System.Action setMouseInvisible,
            System.Action setMouseVisible
        )
        {
            var graphicManager1 = graphicManager;
            _inputManager = inputManager;
            _graphicsDeviceManager = graphicsDeviceManager;
            GameGlobals._graphics = _graphicsDeviceManager;
            // Do the Fullscreen switch software based instead of hardware based. This should work better.
            _graphicsDeviceManager.HardwareModeSwitch = false; 
            _screenSize = new ScreenSize(_graphicsDeviceManager);
            _screenSize.MakeFullscreen(); // Set the game to fullscreen mode.
            _content = content;
            _graphics = graphics;

            GameGlobals._contentManager = _content;
            // Initialize screens and UI components
            Vector2 size = new (_graphicsDeviceManager.PreferredBackBufferWidth, _graphicsDeviceManager.PreferredBackBufferHeight);
            _mainMenu = new MainMenu(content, size, graphicManager1);
            _pauseMenu = new PauseMenu(content, size, graphicManager1);
            _winningScreen = new WinningScreen(content, size, graphicManager1);
            _gameOverScreen = new GameOverScreen(content, size, graphicManager1);
            _achievementScreen = new AchievementScreen(content, size, graphicManager1);
            _optionsScreen = new OptionsScreen(content, size, graphicManager1, graphics);
            _shop = new Shop(content, size, graphicManager1);
            _shop2 = new Shop2(content, size, graphicManager1);
            _shop3 = new Shop3(content, size, graphicManager1);
            _debugConsole = new DebugConsole(content);
            

            _hud = new Hud();
            
            // Load assets
            _font = content.Load<SpriteFont>(Paths.SmallFont);
            _mainFont = content.Load<SpriteFont>(Paths.MainFont);
            _mainFont.LineSpacing = (int)(_mainFont.LineSpacing * 2.0f);
            GameGlobals._pixelFont = _mainFont;
            
            // Mouse cursor control
            _mouseCursorControl = new MouseCursorControl(setMouseInvisible, setMouseVisible);
            _spriteBatch = new SpriteBatch(graphics);
            
            _backpack = new BackPack(_graphicsDeviceManager, _content);
             // Assign the sprite batch to global access.
            GameGlobals._spriteBatch = _spriteBatch;
            GameGlobals._backpack = _backpack;
            GameGlobals._gameType = GameType.NormalGame;
            GameGlobals.IsGameOver = false;
            
            _mapScreen = new MapScreen(_graphicsDeviceManager, _content);
        }

        private void SetGameState(GameState gameState)
        {
            _gameState = gameState;
        }

        /// <summary>
        /// Completely resets the game state
        /// </summary>
        private void ResetGame(bool loadSaveGame = false, bool isTechDemo = false)
        {
            GameGlobals._gameType = isTechDemo ? GameType.TechDemo : GameType.NormalGame;
            if (loadSaveGame) {
                var managerSaveData = FileManager.ReadAndDeserialize<ManagerData>(Path.Combine(Paths.SavesFolder, Paths.CurrentSaveFileManagers));
                GameGlobals._gameType = managerSaveData.gameType;
                _game = new Game(_content, SetGameState, managerSaveData);
                var drawComponent = (PlayerDrawComponent)GameGlobals._gameObjectManager
                    .GetGameObjectById(GameGlobals._playerObjectId)
                    .GetComponentByType(GameObjectComponentType.DrawComponent);
                drawComponent._setGameState = SetGameState;
            } else {
                _game = new Game(_content, SetGameState);
            }
            CameraManager camera = new CameraManager();
            GameGlobals._cameraManager = camera;
            _hud.Initialize();
            _backpack.Initialize();
            _mapScreen.Initialize();
            _screenStack = new ScreenStack(camera, _game._background, _graphics);
            if (GameGlobals._gameType == GameType.TechDemo)
            {
                _debugConsole.AutomaticPlayerInvincibility();
            }
        }
        
        /// <summary>
        /// Draws the current screen based on the game state.
        /// </summary>
        public void Draw(GameTime gameTime, GraphicsDevice graphicsDevice)
        {
            // Clear the screen with a background color.
            graphicsDevice.Clear(Color.CornflowerBlue);
            Vector2 screenSize = new Vector2(_graphicsDeviceManager.PreferredBackBufferWidth, _graphicsDeviceManager.PreferredBackBufferHeight);

            switch (_gameState)
            {
                case GameState.StartScreen:
                    _mainMenu.Draw(_spriteBatch, screenSize);
                    break;
                
                case GameState.Playing:
                    float zoom = _inputManager.ZoomChange();
                    float scale = _screenSize.ViewportScale;
                    _screenStack.Draw(_spriteBatch, screenSize, gameTime, zoom, scale, _game.GameObjectManager, GameGlobals._playerObjectId);
                    
                    if (!GameGlobals.IsGameOver)
                    {
                        _hud.Draw(_spriteBatch, _screenSize.ViewportScale);
                        _backpack.Draw(_spriteBatch, _screenSize.ViewportScale);
                        _mapScreen.Draw(_spriteBatch, screenSize);
                    }
                    if (_debugConsole.IsActive)
                    {
                        _debugConsole.Draw(_spriteBatch, screenSize);
                    }
                    break;

                case GameState.Paused:
                    _pauseMenu.Draw(_spriteBatch, screenSize, _game._runStatistics, _font);
                    break;
                
                case GameState.Winning:
                    _winningScreen.Draw(_spriteBatch, screenSize, _game._runStatistics, _font);
                    break;
                
                case GameState.GameOver:
                    _gameOverScreen.Draw(_spriteBatch, screenSize, _game._runStatistics, _mainFont);
                    break;
                    
                case GameState.Shop:
                    _shop.Draw(_spriteBatch, screenSize, _mainFont);
                    break;
                
                case GameState.Shop2:
                    _shop2.Draw(_spriteBatch, screenSize, _mainFont);
                    break;
                
                case GameState.Shop3:
                    _shop3.Draw(_spriteBatch, screenSize, _mainFont);
                    break;

                case GameState.Achievement:
                    if (_game is null) {
                        _achievementScreen.Draw(_spriteBatch, screenSize, _font);
                    } else {
                        _achievementScreen.Draw(_spriteBatch, screenSize, _font, _game._achievements, _game._overallStatistics);
                    }
                    break;
                
                case GameState.Options:
                    _optionsScreen.Draw(_spriteBatch, screenSize, _mainFont);
                    break;
            }
            _previousGameState = _gameState;
        }

        /// <summary>
        /// Updates the current screen and processes input based on the game state.
        /// </summary>
        public void Update(GameTime gameTime)
        {
            // Process keyboard inputs and update cursor visibility.
            _inputManager.UpdateKeyboardState(Keyboard.GetState());
            _inputManager.ProcessOptionKeys(_debugConsole, _screenSize);
            _mouseCursorControl.UpdateCursorVisibility(_graphicsDeviceManager.IsFullScreen, _gameState);
            GameGlobals._currentGameState = _gameState;
            
            switch (_gameState)
            {
                case GameState.StartScreen:
                    ProcessMainMenuUpdates();
                    break;

                case GameState.Playing:
                    ProcessGameUpdates(gameTime);
                    break;
                
                case GameState.Paused:
                    ProcessPauseUpdates();
                    break;
                
                case GameState.Winning:
                    ProcessWinningUpdates();
                    break;
                
                case GameState.GameOver:
                    ProcessGameOverUpdates();
                    break;
                
                case GameState.Shop:
                    ProcessShopUpdates();
                    break;
                
                case GameState.Shop2:
                    ProcessShop2Updates();
                    break;
                
                case GameState.Shop3:
                    ProcessShop3Updates();
                    break;

                case GameState.Achievement:
                    ProcessAchievementsMenuUpdates();
                    break;
                
                case GameState.Options:
                    ProcessOptionsMenuUpdates();
                    break;
            }
        }
        
        /// <summary>
        /// Helper Method to Evaluate the Buttons on the MainMenu
        /// </summary>
        private void ProcessMainMenuUpdates() 
        {
            MenuButtonClick menuClick = _mainMenu.Update();
            GameGlobals._gameType = GameType.NormalGame;
            switch (menuClick)
            {
                case MenuButtonClick.startGame:
                    ResetGame(false);
                    _gameState = GameState.Playing;
                    GameGlobals._gameType = GameType.NormalGame;
                    GameGlobals._overallStatistics.RunAttempted();
                    break;

                case MenuButtonClick.resumeGame:
                    if (File.Exists(Path.Combine(Environment.CurrentDirectory, Paths.SavesFolder, Paths.CurrentSaveFile)))
                    {
                        ResetGame(true);
                        _gameState = GameState.Playing;
                    }
                    break;

                case MenuButtonClick.openAchievements:
                    _gameState = GameState.Achievement;
                    break;
                
                case MenuButtonClick.openTechDemo:
                    ResetGame(false, true);
                    _gameState = GameState.Playing;
                    GameObjectsSpawnerManager.UpdateRoomData();
                    break;
                
                case MenuButtonClick.openOptions:
                    originMainMenu = true;
                    _gameState = GameState.Options;
                    break;
                
                case MenuButtonClick.quitGame:
                    Environment.Exit(0); // Spiel beenden
                    break;
            }
        }

        /// <summary>
        /// Helper Method to evaluate the Button Clicks on the Achievement Screen
        /// </summary>
        private void ProcessAchievementsMenuUpdates()
        {
            AchievementsButtonClick achievementClick = _achievementScreen.Update();
            
            switch (achievementClick)
            {
                case AchievementsButtonClick.openMainMenu:
                    _gameState = GameState.StartScreen;
                    break;
            }
        }

        private void ProcessOptionsMenuUpdates()
        {

            OptionsButtonClick optionsClick = _optionsScreen.Update();
            switch (optionsClick)
            {
                case OptionsButtonClick.OpenMainMenu:
                    if (originMainMenu == true)
                    {
                        _gameState = GameState.StartScreen;
                    }
                    else
                    {
                        _gameState = GameState.Paused;
                    }
                    break;
                
                case OptionsButtonClick.Resolution1:
                    _screenSize.SetResolution(1920, 1080);
                    break;
                
                case OptionsButtonClick.Resolution2:
                    _screenSize.SetResolution(1080, 720);
                    break;
                
                case OptionsButtonClick.Resolution3:
                    _screenSize.SetResolution(1440, 1080);
                    break;
                
                case OptionsButtonClick.Resolution4:
                    _screenSize.SetResolution(1080, 1440);
                    break;
                
                case OptionsButtonClick.Resolution5:
                    _screenSize.SetResolution(2560, 1080);
                    break;
                
                case OptionsButtonClick.Resolution6:
                    _screenSize.SetResolution(1280, 540);
                    break;
            }
        }

        /// <summary>
        /// Helper Method to update the Game
        /// </summary>
        /// <param name="gameTime"></param>
        private void ProcessGameUpdates(GameTime gameTime)
        {
            // Stop any other Updates while the console is open
            if (_debugConsole.IsActive)
            {
                _debugConsole.Update();
                _hud.Update(); // should allow the hud to resize while the debug console is open
                return;
            }
            
            if (GameGlobals.IsGameOver && _gameIsOverCounter == 0)
            {
                _gameIsOverCounter += gameTime.ElapsedGameTime.TotalSeconds;
                _game._overallStatistics.RunWon();
                _game._runStatistics.RunWon();
            }
            else if (_gameIsOverCounter > 0 && _gameIsOverCounter <= 10)
            {
                _gameIsOverCounter += gameTime.ElapsedGameTime.TotalSeconds;
            }
            else if (_gameIsOverCounter > 10)
            {
                _gameState = GameState.Winning;
                return;
            }
            
            var action = _inputManager.GetAction();
            
            switch (action)
            {
                case Action.Erungenschaften:
                    _gameState = GameState.Achievement;
                    break;
                case Action.Options:
                    _gameState = GameState.Options;
                    break;
                case Action.Shop:
                    if (GameGlobals._allowShop)
                    {
                        _gameState = GameState.Shop;
                    }
                    break;
                case Action.Pause:
                    _game.SaveGame(); // Save automatically when pause menu is entered
                    _gameState = GameState.Paused;
                    break;
                case Action.Winning:
                    _gameState = GameState.Winning;
                    _game._overallStatistics.RunWon();
                    _game._runStatistics.RunWon();
                    break;
                case Action.GameOver:
                    _gameState = GameState.GameOver;
                    _game._overallStatistics.RunLost();
                    break;
                case Action.Save:
                    _game.SaveGame();
                    break;
                case Action.Load:
                    _game.LoadGame();
                    break;
                case Action.OpenMapScreen:
                    Console.WriteLine("Q-Taste wurde erkannt!");
                    //_gameState = GameState.MapScreen;
                    break;
            }

            _hud.Update();
            _backpack.Update();
            _mapScreen.Update();
            _game.UpdateGame(gameTime);
        }

        /// <summary>
        /// Helper Method to evaluate Button clicks in the Pause Menu
        /// </summary>
        private void ProcessPauseUpdates()
        {
            PauseButtonClick pauseClick = _pauseMenu.Update();
            switch (pauseClick)
            {
                case PauseButtonClick.resumeGame:
                    _gameState = GameState.Playing;
                    _hud.Initialize(); // For resizing and rescaling the hud (in shop menus and pause menu)
                    ResetGame(true, GameGlobals._gameType == GameType.TechDemo);
                    break;

                case PauseButtonClick.openMainMenu:
                    _gameState = GameState.StartScreen;
                    break;
                
                case PauseButtonClick.openOptionsMenu:
                    originMainMenu = false;
                    _gameState = GameState.Options;
                    break;
            }
        }

        private void ProcessWinningUpdates()
        {
            WinningButtonClick winningClick = _winningScreen.Update();
            switch (winningClick)
            {
                case WinningButtonClick.OpenMainMenu:
                    _game.SaveGame();
                    _gameState = GameState.StartScreen;
                    GameGlobals.IsGameOver = false;
                    _gameIsOverCounter = 0;
                    break;
            }
        }
        
        private void ProcessGameOverUpdates()
        {
            GameOverButtonClick gameOverClick = _gameOverScreen.Update();
            switch (gameOverClick)
            {
                case GameOverButtonClick.OpenMainMenu:
                    _gameState = GameState.StartScreen;
                    break;
                case GameOverButtonClick.ResumeGame:
                    // Make a new game in the Techdemo, load last save in normal game
                    if (GameGlobals._gameType == GameType.TechDemo)
                    {
                        ResetGame(false, true);
                    }
                    else
                    {
                        ResetGame(true, false);
                    }
                    _gameState = GameState.Playing;
                    break;
            }
        }

        private void ProcessShopUpdates()
        {
            ShopButtonClick shopClick2 = _shop.Update();
            switch (shopClick2)
            {
                case ShopButtonClick.ResumeGame:
                    _gameState = GameState.Playing;
                    _hud.Initialize(); // For resizing and rescaling the hud (in shop menus and pause menu)
                    break;
                
                case ShopButtonClick.NextPage:
                    _gameState = GameState.Shop2;
                    break;
                
                case ShopButtonClick.PreviousPage:
                    _gameState = GameState.Shop3;
                    break;
            }
        }
        
        private void ProcessShop2Updates()
        {
            var player =
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId));
            ShopButtonClick2 shopClick = _shop2.Update(player);

            switch (shopClick)
            {
                case ShopButtonClick2.ResumeGame:
                    _gameState = GameState.Playing;
                    _hud.Initialize(); // For resizing and rescaling the hud (in shop menus and pause menu)
                    break;
                case ShopButtonClick2.NextPage:
                    _gameState = GameState.Shop3;
                    break;
                case ShopButtonClick2.PreviousPage:
                    _gameState = GameState.Shop;
                    break;
            }
        }
        
        private void ProcessShop3Updates()
        {
            var player =
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId));
            ShopButtonClick3 shopClick = _shop3.Update(player);
            switch (shopClick)
            {
                case ShopButtonClick3.ResumeGame:
                    _gameState = GameState.Playing;
                    _hud.Initialize(); // For resizing and rescaling the hud (in shop menus and pause menu)
                    break;
                
                case ShopButtonClick3.NextPage:
                    _gameState = GameState.Shop;
                    break;
                
                case ShopButtonClick3.PreviousPage:
                    _gameState = GameState.Shop2;
                    break;
            }
        }
    }
}