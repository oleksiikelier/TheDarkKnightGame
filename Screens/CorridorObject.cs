using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Game.Character;

namespace TheDarkKnight.Screens;

public enum CorridorDesign
{
    Horizontal,
    Vertical
}
public class CorridorObject : IGameRoomLocation
{
    public CorridorDesign Design { get; set; }
    public Dictionary<TileMapLayers, MapManager> TiledMap { get; set; }
    public List<GameObject> GameObjects {get; set;}


    public CorridorObject(CorridorDesign corridorDesign)
    {
        Design = corridorDesign;
        
        // Texture Atlas
        Texture2D textureAtlasMain = GameGlobals._contentManager.Load<Texture2D>(Paths.MainMapTextureAtlas);
        Texture2D textureAtlasDesign = GameGlobals._contentManager.Load<Texture2D>(Paths.DesignTextureAtlas);
        Texture2D textureAtlasSpiderweb = GameGlobals._contentManager.Load<Texture2D>(Paths.SpiderwebTextureAtlas);
            
        // Tiled Map stuff
        TiledMap = new Dictionary<TileMapLayers, MapManager>();
            
        // All the layers
        int[,] tileMapBackground = default;
        int[,] tileMapCarpet = default;
        int[,] tileMapWalls = default;
        int[,] tileMapDesign = default;
        int[,] tileMapSpiderweb = default;
        int[,] tileMapCollision = default;

        switch (corridorDesign)
        {
            case CorridorDesign.Horizontal:
                tileMapBackground = FileManager.ParseCsv(Paths.CorridorHorizontalBackground);
                TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                tileMapCarpet = FileManager.ParseCsv(Paths.CorridorHorizontalCarpet);
                TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                tileMapWalls = FileManager.ParseCsv(Paths.CorridorHorizontalWall);
                TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                tileMapDesign = FileManager.ParseCsv(Paths.CorridorHorizontalDesign);
                TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                tileMapSpiderweb = FileManager.ParseCsv(Paths.CorridorHorizontalSpiderweb);
                TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                
                tileMapCollision = FileManager.ParseCsv(Paths.CorridorHorizontalCollision);
                TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));
                break;
            
            case CorridorDesign.Vertical:
                tileMapBackground = FileManager.ParseCsv(Paths.CorridorVerticalBackground);
                TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                tileMapCarpet = FileManager.ParseCsv(Paths.CorridorVerticalCarpet);
                TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                tileMapWalls = FileManager.ParseCsv(Paths.CorridorVerticalWall);
                TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                tileMapDesign = FileManager.ParseCsv(Paths.CorridorVerticalDesign);
                TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                tileMapSpiderweb = FileManager.ParseCsv(Paths.CorridorVerticalSpiderweb);
                TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                tileMapCollision = FileManager.ParseCsv(Paths.CorridorVerticalCollision);
                TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));
                
                break;
        }
    }

    public void AddMerchant(Vector2 spawnPoint)
    {
        var merchant = new Merchant();
        merchant.SetGameObjectInitialPosition(spawnPoint);
        GameGlobals._merchantObjectId = GameGlobals._gameObjectManager.AddGameObject(merchant);
    }
    
}