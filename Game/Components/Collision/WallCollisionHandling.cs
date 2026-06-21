using Microsoft.Xna.Framework;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Game.Components.Collision

{
    /// <summary>
    /// Checks GameObjects for WallCollision and modifies their velocity if needed.
    /// </summary>
    public static class WallCollisionHandling
    {
        private const int Divisor = 32;
        private const int VerticalCorrectionPlayer = 25;
        private const int HorizontalCorrectionPlayer = 10;
        
        /// <summary>
        /// Checks given gameObject for wall collision, and changes it's velocity if appropriate.
        /// </summary>
        /// <param name="gameObject">object that needs to be checked for collision</param>
        public static void WallCollisionHandler(GameObject gameObject)
        {
            MapManager mapManager;
            if (GameGlobals.roomManager.GetCurrentLocation() == Location.Room)
            {
                if (GameGlobals._gameType == GameType.TechDemo)
                {
                    mapManager = GameGlobals.roomManager.TechDemo.TiledMap[TileMapLayers.Collision];
                }
                else if (GameGlobals.roomManager.GetCurrentRoomObject().CurrentRoomState == RoomState.RoomIsNotCleared)
                {
                    mapManager = GameGlobals.roomManager.GetCurrentRoomObject().TiledMap[TileMapLayers.Collision];
                }
                else
                {
                    mapManager = GameGlobals.roomManager.GetCurrentRoomObject().TiledMap[TileMapLayers.Cleared];
                }
            }
            else if (GameGlobals.roomManager.GetCurrentLocation() == Location.Corridor)
            {
                mapManager = GameGlobals.roomManager.GetCurrentCorridor().TiledMap[TileMapLayers.Collision];
            }
            else
            {
                mapManager = GameGlobals.roomManager.BreakableWallRoom.TiledMap[TileMapLayers.Collision];
            }
            
            if (gameObject._objectType == GameObjectType.Player)
            {
                HandleWallCollisionPlayer(gameObject, mapManager);
            }

            else
            {
                HandleWallCollisionOther(gameObject, mapManager);
            }
        }

        /// <summary>
        /// Checks given Non Player gameObject for wall collision, and changes it's velocity if appropriate.
        /// </summary>
        /// <param name="gameObject"> object that needs to be checked for wall collision</param>
        /// <param name="roomIsCleared">different collision handling if the room is cleared</param>
        /// <param name="mapManager">Map has information about the collidable Walls.</param>
        private static void HandleWallCollisionOther(GameObject gameObject, MapManager mapManager)
        {
            Point offset = gameObject.GetHitboxOffset();
            Vector2 position = gameObject._position + new Vector2(offset.X, offset.Y);
            Rectangle hitBox = gameObject.GetSpriteHitbox();
                
            // hitbox positions on horizontal Hitbox borders
            int midX = (int)((position.X + hitBox.Width / 2) / Divisor);
            int leftX = (int)((position.X + hitBox.Width / 10) / Divisor);
            int rightX = (int)((position.X + hitBox.Width / 1.05f) / Divisor);

            // hitbox positions on vertical hitbox borders
            int midY = (int)((position.Y + hitBox.Height / 2) / Divisor); 
            int topY = (int)((position.Y + hitBox.Height / 10) / Divisor);
            int bottomY = (int)((position.Y + hitBox.Height / 1.05f) / Divisor);

            // top and bottom Y coordinates
            int topHitboxY = (int)((position.Y) / Divisor);
            int bottomHitboxY = (int)((position.Y + hitBox.Height) / Divisor);

            // left and right X coordinates
            int leftHitboxX = (int)((position.X) / Divisor);
            int rightHitboxX = (int)((position.X + hitBox.Width) / Divisor);
            
            // Check if outside the Tilemap:
            int height = mapManager.tilemap.GetLength(0);
            int width = mapManager.tilemap.GetLength(1);
            if (midX >= width || leftX >= width || rightX >= width
                || midY >= height || topY >= height || bottomY >= height
                || topHitboxY >= height || bottomHitboxY >= height
                || leftHitboxX >= width || rightHitboxX >= width)
            {
                // Illegal position regarding tilemap
                return;
            }
            
            if (mapManager.tilemap[topHitboxY, midX] > -1 || mapManager.tilemap[topHitboxY, leftX] > -1 ||
                mapManager.tilemap[topHitboxY, rightX] > -1)
            {
                CollisionManager.HandleCollisionNoVelocityCheck(HitBoxSide.Top, gameObject);
            }

            if (mapManager.tilemap[bottomHitboxY, midX] > -1 || mapManager.tilemap[bottomHitboxY, leftX] > -1 ||
                mapManager.tilemap[bottomHitboxY, rightX] > -1)
            {
                CollisionManager.HandleCollisionNoVelocityCheck(HitBoxSide.Bottom, gameObject);
            }

            if (mapManager.tilemap[midY, leftHitboxX] > -1 || mapManager.tilemap[topY, leftHitboxX] > -1 ||
                mapManager.tilemap[bottomY, leftHitboxX] > -1)
            {
                CollisionManager.HandleCollisionNoVelocityCheck(HitBoxSide.Left, gameObject);
            }

            if (mapManager.tilemap[midY, rightHitboxX] > -1 || mapManager.tilemap[topY, rightHitboxX] > -1 ||
                mapManager.tilemap[bottomY, rightHitboxX] > -1)
            {
                CollisionManager.HandleCollisionNoVelocityCheck(HitBoxSide.Right, gameObject);
            }

        }

        /// <summary>
        /// Checks given Player gameObject for wall collision, and changes it's velocity if appropriate.
        /// </summary>
        /// <param name="gameObject"> object that needs to be checked for wall collision</param>
        /// <param name="mapManager">Map has information about the collidable Walls.</param>
        private static void HandleWallCollisionPlayer(GameObject gameObject, MapManager mapManager)
        {
            Point startingPoint = new Point(0,0);
            Vector2 position = new Vector2(gameObject._position.X + 60, gameObject._position.Y);
            Rectangle hitBox = new Rectangle((int)position.X + 60, (int)position.Y, 70, 120);
                
            // hitbox positions on horizontal Hitbox borders
            int midX = (int)((position.X  + hitBox.Width / 2f) / Divisor + startingPoint.X);
            int leftX = (int)((position.X  + hitBox.Width / 3.2) / Divisor + startingPoint.X);
            int rightX = (int)((position.X + hitBox.Width / 1.6) / Divisor + startingPoint.X);

            // hitbox positions on vertical hitbox borders
            int midY = (int)((position.Y  + hitBox.Height / 2f) / Divisor + startingPoint.Y);
            int topY = (int)((position.Y +  hitBox.Height / 3.2) / Divisor + startingPoint.Y);
            int bottomY = (int)((position.Y + hitBox.Height / 1.6) / Divisor + startingPoint.Y);

            // top and bottom Y coordinates
            int topHitboxY = (int)((position.Y + VerticalCorrectionPlayer) / Divisor + startingPoint.Y);
            int bottomHitboxY = (int)((position.Y - VerticalCorrectionPlayer + hitBox.Height) / Divisor + startingPoint.Y);

            // left and right X coordinates
            int leftHitboxX = (int)((position.X + HorizontalCorrectionPlayer) / Divisor + startingPoint.X);
            int rightHitboxX = (int)((position.X  - HorizontalCorrectionPlayer + hitBox.Width) / Divisor + startingPoint.X);

            if (mapManager.tilemap[topHitboxY,midX] > -1 || mapManager.tilemap[topHitboxY,leftX] > -1 || mapManager.tilemap[topHitboxY,rightX] > -1)
            {
                CollisionManager.HandleCollision(HitBoxSide.Top, gameObject);
            }
            if (mapManager.tilemap[bottomHitboxY,midX] > -1 || mapManager.tilemap[bottomHitboxY,leftX] > -1 || mapManager.tilemap[bottomHitboxY,rightX] > -1)
            {
                CollisionManager.HandleCollision(HitBoxSide.Bottom, gameObject);
            }
            if (mapManager.tilemap[midY,leftHitboxX] > -1 || mapManager.tilemap[topY,leftHitboxX] > -1 || mapManager.tilemap[bottomY,leftHitboxX] > -1)
            {
                CollisionManager.HandleCollision(HitBoxSide.Left, gameObject);
            }
            if (mapManager.tilemap[midY,rightHitboxX] > -1 || mapManager.tilemap[topY,rightHitboxX] > -1 || mapManager.tilemap[bottomY,rightHitboxX] > -1)
            {
                CollisionManager.HandleCollision(HitBoxSide.Right, gameObject);
            }
        }
    }
}