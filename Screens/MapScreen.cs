using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Managers;
using Action = TheDarkKnight.Managers.Action;


namespace TheDarkKnight.Screens;

public enum MapScreenState
{
    Open,
    Close
}

public class MapScreen
{
    private MapScreenState _state;
    private readonly Texture2D _miniMapTexture;
    private Rectangle _mapArea;
    
    public MapScreen(GraphicsDeviceManager graphics, ContentManager content)
    {
        _state = MapScreenState.Close;
        _miniMapTexture = content.Load<Texture2D>(Paths.MiniMap);
    }

    public void Initialize()
    {
        // Setzt die Position des Debug-Overlays in die Mitte des Bildschirms
        _mapArea = new Rectangle(
            (int)(GameGlobals._graphics.PreferredBackBufferWidth*0.15f), 
            (int)(GameGlobals._graphics.PreferredBackBufferHeight*0.23f),
            (int)(GameGlobals._graphics.PreferredBackBufferWidth*0.7f), 
            (int)(GameGlobals._graphics.PreferredBackBufferHeight*0.7f)
        );
    }

    public void Update()
    {
        if (GameGlobals._inputManager.GetAction() == Action.OpenMapScreen)
        {
            _state = _state ==  MapScreenState.Close ? MapScreenState.Open : MapScreenState.Close;
        }
        Initialize();
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize)
    {
        if (_state == MapScreenState.Open)
        {
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        
            var roomManager = GameGlobals.roomManager;
            if (roomManager != null)
            {
                spriteBatch.Draw(_miniMapTexture, _mapArea, Color.White); // 50% Transparenz für das Bild
                var roomGraph = roomManager.GetRoomGraph();
                var currentRoom = roomManager.roomLocation;
                var visitedRooms = roomManager.GetAllVisitedRooms();
            
                roomGraph.SetVisitedRooms(visitedRooms); // Übergib besuchte Räume
                roomGraph.Draw(currentRoom, spriteBatch, screenSize, _miniMapTexture);
            }
        
            spriteBatch.End();
        }
    }
}