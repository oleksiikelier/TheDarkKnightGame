using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Screens;

public class BreakableWallRoom : IGameRoomLocation
{
    private const int Size = 5;
    private const int PixelSize = 8;

    public Dictionary<TileMapLayers, MapManager> TiledMap { get; set; }
    public List<GameObject> GameObjects { get; set; }

    public Rectangle RoomSize { get; set; }

    // Texture Atlas
    private readonly Texture2D _textureAtlasMain = GameGlobals._contentManager.Load<Texture2D>(Paths.MainMapTextureAtlas);
    private readonly Texture2D _textureAtlasDesign = GameGlobals._contentManager.Load<Texture2D>(Paths.DesignTextureAtlas);
    private readonly Texture2D _textureAtlasSpiderweb = GameGlobals._contentManager.Load<Texture2D>(Paths.SpiderwebTextureAtlas);

    public BreakableWallRoom()
    {
        TiledMap = new Dictionary<TileMapLayers, MapManager>();

        var tileMapBackground = FileManager.ParseCsv(Paths.BreakableWallBackground);
        TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, _textureAtlasMain));

        var tileMapWalls = FileManager.ParseCsv(Paths.BreakableWallWalls);
        TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, _textureAtlasMain));

        var tileMapDesign = FileManager.ParseCsv(Paths.BreakableWallDesign);
        TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, _textureAtlasDesign));

        var tileMapSpiderweb = FileManager.ParseCsv(Paths.BreakableWallSpiderweb);
        TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, _textureAtlasSpiderweb));

        var tileMapCollision = FileManager.ParseCsv(Paths.BreakableWallCollision);
        TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, _textureAtlasMain));
        
        RoomSize = new Rectangle(0, 0, 30, 30);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var indexAndManagerPair in TiledMap)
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
                PixelSize);
        }
    }
}