using System;
using System.Collections.Generic;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Interfaces;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;

namespace TheDarkKnight.Screens
{
    public enum Location
    {
        Room,
        Corridor,
        BreakableWall
    }
    public enum RoomState
    {
        RoomCleared,
        RoomIsNotCleared
    }

    public enum TileMapLayers
    {
        Background,
        Carpet,
        Walls,
        Design,
        Spiderweb,
        Cleared,
        Collision,
        Door
    }
    
    
    public class RoomObject : IGameRoomLocation
    {
        public readonly MapDesign Design;
        
        public Dictionary<TileMapLayers, MapManager> TiledMap {get; set;}
        public List<GameObject> GameObjects {get; set;}
        public RoomState CurrentRoomState;
        public Vector2 SpawnPosition;
        public Rectangle RoomSize;
        public readonly List<Vector2> DarkKnightPositions;

        public readonly int TiledUnitSize = 32;

        public RoomObject(MapDesign mapDesign)
        {
            RoomSize = new Rectangle(1, 17 , 88 , 42 );
            Design = mapDesign;
            SpawnPosition = new Vector2(150f, 1150f);
            DarkKnightPositions = new List<Vector2>();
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
            int[,] tileMapCleared = default;
            int[,] tileMapCollision = default;
            int[,] tileMapDoor = default;
            switch (mapDesign)
            {
                case MapDesign.Cross:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.CrossBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.CrossCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.CrossWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.CrossDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.CrossSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.CrossCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.CrossCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));
                    
                    tileMapDoor = FileManager.ParseCsv(Paths.CrossDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));

                    DarkKnightPositions = [new(2300, 800), new(1380, 1520), new(370, 900)];
                    RoomSize.Y = 20 ;
                    RoomSize.Height -= 3;
                    break;
                
                case MapDesign.DeadEndLeft:
                    tileMapBackground = FileManager.ParseCsv(Paths.DeadEndLeftBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.DeadEndLeftCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.DeadEndLeftWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.DeadEndLeftDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.DeadEndLeftSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.DeadEndLeftCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.DeadEndLeftCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));
                    
                    tileMapDoor = FileManager.ParseCsv(Paths.DeadEndLeftDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));

                    RoomSize.Y = 19;
                    RoomSize.Height -= 2;
                    DarkKnightPositions = [new(360, 1120), new(2200, 800)];
                    break;
                
                case MapDesign.DeadEndRight:
                    tileMapBackground = FileManager.ParseCsv(Paths.DeadEndRightBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.DeadEndRightCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.DeadEndRightWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.DeadEndRightDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.DeadEndRightSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.DeadEndRightCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.DeadEndRightCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.DeadEndRightDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
              
                    RoomSize.Y = 19;
                    RoomSize.Height -= 2;
                    DarkKnightPositions = [new(360, 1120), new(2200, 800)];
                    break;
                
                case MapDesign.DeadEndTop:
                    tileMapBackground = FileManager.ParseCsv(Paths.DeadEndTopBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.DeadEndTopCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.DeadEndTopWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.DeadEndTopDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.DeadEndTopSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.DeadEndTopCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.DeadEndTopCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.DeadEndTopDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));

                    RoomSize.Y = 19;
                    RoomSize.Height -= 2;
                    DarkKnightPositions = [new(2300, 900), new(300, 1400)];
                    break;
                
                case MapDesign.DeadEndBottom:
                    tileMapBackground = FileManager.ParseCsv(Paths.DeadEndBottomBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.DeadEndBottomCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.DeadEndBottomWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.DeadEndBottomDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.DeadEndBottomSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.DeadEndBottomCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.DeadEndBottomCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.DeadEndBottomDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
                    
                    RoomSize.Y = 19;
                    RoomSize.Height -= 2;
                    DarkKnightPositions = [new(350, 1550), new(1240, 810), new (2270, 1500)];
                    break;
                
                case MapDesign.IShapeHorizontal:
                    tileMapBackground = FileManager.ParseCsv(Paths.IShapeHorizontalBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.IShapeHorizontalCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.IShapeHorizontalWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.IShapeHorizontalDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.IShapeHorizontalSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.IShapeHorizontalCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.IShapeHorizontalCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.IShapeHorizontalDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
                    
                    RoomSize.Y = 19;
                    RoomSize.Height -= 2;
                    DarkKnightPositions = [new (2300, 800), new(300, 800)];
                    break;
                
                case MapDesign.IShapeVertical:
                    tileMapBackground = FileManager.ParseCsv(Paths.IShapeVerticalBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.IShapeVerticalCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.IShapeVerticalWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.IShapeVerticalDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.IShapeVerticalSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.IShapeVerticalCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.IShapeVerticalCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.IShapeVerticalDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));

                    RoomSize.Y = 20;
                    RoomSize.Height -= 3;
                    DarkKnightPositions = [new(2300, 1600), new(300, 800)];
                    break;
                
                case MapDesign.LShapeLeftTop:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.LShapeLeftTopBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.LShapeLeftTopCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.LShapeLeftTopWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.LShapeLeftTopDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.LShapeLeftTopSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.LShapeLeftTopCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.LShapeLeftTopCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.LShapeLeftTopDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));


                    RoomSize.Y = 19;
                    RoomSize.Height -= 2;
                    DarkKnightPositions = [new(2250, 1170), new(1100, 1650)];
                    break;
                
                case MapDesign.LShapeLeftBottom:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.LShapeLeftBottomBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.LShapeLeftBottomCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.LShapeLeftBottomWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.LShapeLeftBottomDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.LShapeLeftBottomSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.LShapeLeftBottomCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.LShapeLeftBottomCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.LShapeLeftBottomDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
                    
                    RoomSize.Y = 8 ;
                    RoomSize.Height += 9;
                    DarkKnightPositions = [new(1100, 480), new(2250, 1450)];
                    break;
                
                case MapDesign.LShapeRightTop:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.LShapeRightTopBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.LShapeRightTopCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.LShapeRightTopWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.LShapeRightTopDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.LShapeRightTopSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.LShapeRightTopCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.LShapeRightTopCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.LShapeRightTopDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));

                    RoomSize.Y = 19;
                    RoomSize.Height -= 2;
                    DarkKnightPositions = [new(400, 1200), new(2300, 1120)];
                    break;
                
                case MapDesign.LShapeRightBottom:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.LShapeRightBottomBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.LShapeRightBottomCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.LShapeRightBottomWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.LShapeRightBottomDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.LShapeRightBottomSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.LShapeRightBottomCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.LShapeRightBottomCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.LShapeRightBottomDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
                    
                    RoomSize.Y = 8;
                    RoomSize.Height += 9;
                    DarkKnightPositions = [new(200, 490), new(340, 1450), new(2340, 360)];
                    break;
                
                case MapDesign.TShapeLeft:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.TShapeLeftBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.TShapeLeftCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.TShapeLeftWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.TShapeLeftDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.TShapeLeftSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.TShapeLeftCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.TShapeLeftCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.TShapeLeftDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
                    
                    RoomSize.Y = 20 ;
                    RoomSize.Height -= 3;
                    DarkKnightPositions = [new(2400, 1250), new(230, 1600)];
                    break;
                
                case MapDesign.TShapeRight:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.TShapeRightBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.TShapeRightCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.TShapeRightWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.TShapeRightDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.TShapeRightSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.TShapeRightCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.TShapeRightCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.TShapeRightDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
                    
                    RoomSize.Y = 20 ;
                    RoomSize.Height -= 3;
                    DarkKnightPositions = [new(250, 1400), new Vector2(1450, 1450)];
                    break;
                
                case MapDesign.TShapeTop:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.TShapeTopBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.TShapeTopCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.TShapeTopWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.TShapeTopDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.TShapeTopSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.TShapeTopCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.TShapeTopCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.TShapeTopDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
                    
                    RoomSize.Y = 20 ;
                    RoomSize.Height -= 3;
                    DarkKnightPositions = [new(1700, 1000), new(270, 800)];
                    break;
                
                case MapDesign.TShapeBottom:
                    
                    tileMapBackground = FileManager.ParseCsv(Paths.TShapeBottomBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.TShapeBottomCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.TShapeBottomWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.TShapeBottomDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.TShapeBottomSpiderweb);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    tileMapCleared = FileManager.ParseCsv(Paths.TShapeBottomCleared);
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCleared, textureAtlasMain));
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.TShapeBottomCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));

                    tileMapDoor = FileManager.ParseCsv(Paths.TShapeBottomDoor);
                    TiledMap.Add(TileMapLayers.Door, new MapManager(tileMapDoor, textureAtlasMain));
                    
                    RoomSize.Y = 11 ;
                    RoomSize.Height += 6;
                    DarkKnightPositions = [new(1380, 1460), new(2400, 1000)];
                    break;
                
                case MapDesign.TechDemo:

                    tileMapBackground = FileManager.ParseCsv(Paths.TechDemoBackground);
                    TiledMap.Add(TileMapLayers.Background, new MapManager(tileMapBackground, textureAtlasMain));

                    tileMapCarpet = FileManager.ParseCsv(Paths.TechDemoCarpet);
                    TiledMap.Add(TileMapLayers.Carpet, new MapManager(tileMapCarpet, textureAtlasMain));
                    
                    tileMapWalls = FileManager.ParseCsv(Paths.TechDemoWalls);
                    TiledMap.Add(TileMapLayers.Walls, new MapManager(tileMapWalls, textureAtlasMain));
                    
                    tileMapDesign = FileManager.ParseCsv(Paths.TechDemoDesign);
                    TiledMap.Add(TileMapLayers.Design, new MapManager(tileMapDesign, textureAtlasDesign));

                    tileMapSpiderweb = FileManager.ParseCsv(Paths.TechDemoSpiderwebs);
                    TiledMap.Add(TileMapLayers.Spiderweb, new MapManager(tileMapSpiderweb, textureAtlasSpiderweb));
                    
                    // NO ROOM CLEARED, BECAUSE TECH DEMO CANT BE CLEARED.
                    
                    tileMapCollision = FileManager.ParseCsv(Paths.TechDemoCollision);
                    TiledMap.Add(TileMapLayers.Collision, new MapManager(tileMapCollision, textureAtlasMain));
                    
                    // NOTHING CHANGES AFTER CLEARING, SO IT STAYS THE SAME.
                    TiledMap.Add(TileMapLayers.Cleared, new MapManager(tileMapCollision, textureAtlasMain));
                    
                    Console.WriteLine("Dimensions of TechDemoMap:\nWidth: {0} Height: {1}", tileMapCollision.GetLength(1), tileMapCollision.GetLength(0));
                    
                    RoomSize = new Rectangle(1, 21, 138, 308);
                    GameGlobals._debugConsole.Add(
                        "Teleport", "Teleports Player to position in Room bounds", () =>
                        {
                            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId))._position = new Vector2(
                                new Random().Next(RoomSize.X * 32
                                    , RoomSize.Width * 32 ), 
                                new Random().Next(RoomSize.Y * 32, 
                                    RoomSize.Height * 32));
                        });

                    DarkKnightPositions =
                        [new(530, 1040), new(2620, 1200), new(2550, 2700), new(1650, 3500), new(1000, 2500)];
                    
                    SpawnPosition = new Vector2(2000, 2000);
                    break; 
            }
            CurrentRoomState = RoomState.RoomIsNotCleared;
            
           
        }
    }
}
