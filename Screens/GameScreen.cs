using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Screens;

/// <summary>
/// Handles the drawing logic for the main gameplay screen, including rendering the room maps,
/// corridor maps, game objects, and debug hitboxes if enabled.
/// </summary>
public static class GameScreen
{
    // References to essential resources

    // Constants defining map and corridor rendering properties
    private const int Size = 5;
    private const int MapPngPixelSize = 8;

    /// <summary>
    /// Initializes a new instance of the <see cref="GameScreen"/> class.
    /// </summary>
    
    /// <summary>
    /// Draws the game screen, including room maps, corridor maps, game objects, and debug visuals.
    /// </summary>
    /// <param name="spriteBatch">The SpriteBatch used for rendering sprites.</param>
    public static void Draw(SpriteBatch spriteBatch)
    {
        Dictionary<TileMapLayers, MapManager> map = default;
        if (GameGlobals._gameType == GameType.TechDemo)
        {
            map = GameGlobals.roomManager.TechDemo.TiledMap;
        }
        else
        {
            map = GameGlobals.roomManager.GetCurrentRoomObject().TiledMap;
        }
        // Draw the room maps and corridor maps
        foreach (var indexAndManagerPair in map)
        {
            if (GameGlobals.roomManager.GetCurrentRoomObject().CurrentRoomState == RoomState.RoomCleared && indexAndManagerPair.Key == TileMapLayers.Collision)
            {
                // skip this layer, when the room is cleared
            }
            else if (indexAndManagerPair.Key == TileMapLayers.Door)
            {
                // skip, only for logic.
            }
            else
            {
                int mapPngCols = default;
                int mapPngRows = default;
                switch (indexAndManagerPair.Key)
                {
                    case TileMapLayers.Design:
                        mapPngCols = 32;
                        mapPngRows = 32;
                        break;
                    case TileMapLayers.Spiderweb:
                        mapPngCols = 12;
                        mapPngRows = 12;
                        break;
                    default:
                        mapPngCols = 128;
                        mapPngRows = 80;
                        break;
                }

                indexAndManagerPair.Value.DrawMap(
                        spriteBatch,
                        indexAndManagerPair.Value.tilemap,
                        indexAndManagerPair.Value.textureAtlas,
                        Size,
                        mapPngRows,
                        mapPngCols,
                        MapPngPixelSize);
                
            }
        }
    }
}
