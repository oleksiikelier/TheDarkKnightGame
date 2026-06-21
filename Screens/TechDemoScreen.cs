using TheDarkKnight.Game;
using TheDarkKnight.Managers;
using Microsoft.Xna.Framework;
using System.Collections.Generic;


namespace TheDarkKnight.Screens;

public class TechDemoScreen
{
    public Dictionary<TileMapLayers, MapManager> TiledMap {get; set;}
    public int TiledRoomWidth {get; set;}
    public int TiledRoomHeight {get; set;}
    public TechDemoScreen()
    {
        TiledMap = new RoomObject(MapDesign.TechDemo).TiledMap;
    }
    
    
}