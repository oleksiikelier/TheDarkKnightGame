using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheDarkKnight.Debugging;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Game.Statistiken;
using TheDarkKnight.Managers;
using TheDarkKnight.Managers.Pathfinding;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;



namespace TheDarkKnight;

public enum GameStage
{
    EarlyGame = 2,
    MidGame = 4,
    LateGame = 6,
    EndGame = 9
}

public static class GameGlobals{
    
    // public static GameStage _gameStage { get; set; }
    
    public static SpriteFont _pixelFont {get; set;}
    public static SpriteFont _spriteFont { get; set; }
    
    public static FpsManager _fpsManager { get; set; }
    
    public static GameTime _gameTime { get; set; }
    
    public static int _playerObjectId {get; set;}
    public static int _allyObjectId { get; set; }
    public static int _darkKnightObjectId { get; set; }
    
    public static int _petObjectId { get; set; }
    
    
    public static EnemyWave _enemyWave { get; set; }
    
    public static bool IsGameOver { get; set; }
    
    // Merchant ID is set to -1 because unlike other objects,
    // we want to make sure that it exists (meaning ID >= 0)
    // because we are deleting the merchant every time
    // player leaves the corridor.
    public static int _merchantObjectId { get; set; } = -1;
    
    public static InputManager _inputManager {get; set;}
    
    public static BackPack _backpack { get; set; }
    
    public static GameType _gameType {get; set;}
    public static RoomManager roomManager {get; set;}
    public static Managers.Game _game {get; set;}
    public static ContentManager _contentManager { get; set; }
    
    public static GameObjectManager _gameObjectManager {get; set;}
    public static PathfinderManager _pathfinderManager {get; set;}
    public static SpriteBatch _spriteBatch {get; set;}
    
    public static DebugConsole _debugConsole {get; set;}
    
    public static GraphicsDeviceManager _graphics {get; set;}
    // The Translation Matrix used in this Frame.
    // Can be used to look up Mouse Position in the world context
    public static Matrix _currentTranslationMatrix {get; set;}
    
    public static CameraManager _cameraManager {get; set;}
    
    public static RunStatistics _runStatistics {get; set;}
    
    public static OverallStatistics _overallStatistics {get; set;}
    
    public static Achievements _achievements {get; set;}
    
    public static ItemManager _itemManager {get; set;}
    
    public static ItemData _itemData {get; set;}
    
    public static Item _item {get; set;}
    
    public static GameState _currentGameState;
    public static bool _allowShop {get; set;}
 
    public static Vector2 GetMousePositionInGame()
    {
        return Vector2.Transform(Mouse.GetState().Position.ToVector2(),
            Matrix.Invert(_currentTranslationMatrix));
    }
    
}