using Microsoft.Xna.Framework.Graphics;


namespace TheDarkKnight.Screens
{
    public static class CorridorScreen
    {
// Constants defining map and corridor rendering properties
        private const int Size = 5;
        private const int CorridorPngPixelSize = 8;

        
        public static void Draw(SpriteBatch spriteBatch)
        {
            //corridor Drawing 
            foreach (var indexAndManagerPair in GameGlobals.roomManager.GetCurrentCorridor().TiledMap)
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
                    CorridorPngPixelSize);
            }
        }
    }
    }
