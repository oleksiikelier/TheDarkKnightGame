using Microsoft.Xna.Framework;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Game.Components.Collision

{
    public enum HitBoxSide
    {
        Top,
        Bottom,
        Left,
        Right,
        None
    }
    public static class CollidingWithWallsComponent
    {
        private const int Divisor = 32;
        private const int VerticalCorrectionPlayer = 25;
        private const int HorizontalCorrectionPlayer = 10;
        
        public static void HitBoxSideCoordinates(GameObject _gameObject, InputManager _inputManager, GameTime gameTime)
        {
            //bool roomIsCleared = RoomCleared.IsRoomCleared(gameTime);
            MapManager _mapManager;
            
            
                _mapManager = GameGlobals._currentRoom.Value.TiledMap[TileMapLayers.Collision];
            

            if (_gameObject._objectType == GameObjectType.Player)
            {
                Point startingPoint = new Point(0,0);
                Vector2 position = new Vector2(_gameObject._position.X + 60, _gameObject._position.Y);
                Rectangle hitBox = new Rectangle((int)position.X + 60, (int)position.Y, 70, 120);
                Vector2 velocityInput = _inputManager.GetMovementDirection();
                
                
                
                    //Debug.WriteLine(position.ToString());
                    //Debug.WriteLine((position.X / Divisor + startingPoint.X, position.Y / Divisor + startingPoint.Y).ToString());
                    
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


                    if (_mapManager.tilemap[topHitboxY,midX] > -1 || _mapManager.tilemap[topHitboxY,leftX] > -1 || _mapManager.tilemap[topHitboxY,rightX] > -1)
                    {
                        WallCollisionHandling.HandleCollision(HitBoxSide.Top, _gameObject);
                    }
                    if (_mapManager.tilemap[bottomHitboxY,midX] > -1 || _mapManager.tilemap[bottomHitboxY,leftX] > -1 || _mapManager.tilemap[bottomHitboxY,rightX] > -1)
                    {
                        WallCollisionHandling.HandleCollision(HitBoxSide.Bottom, _gameObject);
                    }
                    if (_mapManager.tilemap[midY,leftHitboxX] > -1 || _mapManager.tilemap[topY,leftHitboxX] > -1 || _mapManager.tilemap[bottomY,leftHitboxX] > -1)
                    {
                        WallCollisionHandling.HandleCollision(HitBoxSide.Left, _gameObject);
                    }
                    if (_mapManager.tilemap[midY,rightHitboxX] > -1 || _mapManager.tilemap[topY,rightHitboxX] > -1 || _mapManager.tilemap[bottomY,rightHitboxX] > -1)
                    {
                        WallCollisionHandling.HandleCollision(HitBoxSide.Right, _gameObject);
                    }
                
            }

            else
            {
                Point Offset = _gameObject.GetHitboxOffset();
                Vector2 position = _gameObject._position + new Vector2(Offset.X, Offset.Y);
                Rectangle hitBox = _gameObject.GetSpriteHitbox();

                

                
                {

                    // hitbox positions on horizontal Hitbox borders
                    int midX = (int)((position.X + hitBox.Width / 2) / Divisor);
                    int leftX = (int)((position.X + hitBox.Width / 4) / Divisor);
                    int rightX = (int)((position.X + hitBox.Width / 1.4) / Divisor);

                    // hitbox positions on vertical hitbox borders
                    int midY = (int)((position.Y + hitBox.Height / 2) / Divisor);
                    int topY = (int)((position.Y + hitBox.Height / 4) / Divisor);
                    int bottomY = (int)((position.Y + hitBox.Height / 1.4) / Divisor);

                    // top and bottom Y coordinates
                    int topHitboxY = (int)((position.Y) / Divisor);
                    int bottomHitboxY = (int)((position.Y + hitBox.Height) / Divisor);

                    // left and right X coordinates
                    int leftHitboxX = (int)((position.X) / Divisor);
                    int rightHitboxX = (int)((position.X + hitBox.Width) / Divisor);

                    if (_mapManager.tilemap[topHitboxY,midX] > -1 || _mapManager.tilemap[topHitboxY,leftX] > -1 || _mapManager.tilemap[topHitboxY,rightX] > -1)
                    {
                        IsCollisionEnemy(HitBoxSide.Top, _gameObject);
                    }
                    if (_mapManager.tilemap[bottomHitboxY,midX] > -1 || _mapManager.tilemap[bottomHitboxY,leftX] > -1 || _mapManager.tilemap[bottomHitboxY,rightX] > -1)
                    {
                        IsCollisionEnemy(HitBoxSide.Bottom, _gameObject);
                    }
                    if (_mapManager.tilemap[midY,leftHitboxX] > -1 || _mapManager.tilemap[topY,leftHitboxX] > -1 || _mapManager.tilemap[bottomY,leftHitboxX] > -1)
                    {
                        IsCollisionEnemy(HitBoxSide.Left, _gameObject);
                    }
                    if (_mapManager.tilemap[midY,rightHitboxX] > -1 || _mapManager.tilemap[topY,rightHitboxX] > -1 || _mapManager.tilemap[bottomY,rightHitboxX] > -1)
                    {
                        IsCollisionEnemy(HitBoxSide.Right, _gameObject);
                    }
                }
            }
        }


        private static void IsCollisionEnemy(HitBoxSide _hitBoxSide, GameObject _gameObject)
        {
            if (_hitBoxSide == HitBoxSide.Top || _hitBoxSide == HitBoxSide.Bottom)
            {
                _gameObject._velocity = new Vector2(_gameObject._velocity.X, 0);
            }
            else if (_hitBoxSide == HitBoxSide.Left || _hitBoxSide == HitBoxSide.Right)
            {
                _gameObject._velocity = new Vector2(0, _gameObject._velocity.Y);
            }
        }
    }
}