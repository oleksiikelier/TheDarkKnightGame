using System.Collections.Generic;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Interfaces
{
    public interface IGameRoomLocation
    {
        public Dictionary<TileMapLayers, MapManager> TiledMap { get; set; }
        public List<GameObject> GameObjects {get;set;}
    }
}
