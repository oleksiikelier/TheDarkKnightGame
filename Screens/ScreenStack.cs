using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Game.Environment;
using Action = TheDarkKnight.Managers.Action;

namespace TheDarkKnight.Screens
{
    public class ScreenStack
    {
        private readonly CameraManager _cameraManager;
        private readonly Texture2D _background;
        private readonly HitboxDrawer _hitboxDrawer;
        private readonly GraphicsDevice _graphics;
        private bool _finalRoomFlag;
        private bool _finalRoomSound;
        private bool _deathAnimationFlag;
        private bool _blackBars;
        private double _timeStamp;

        public ScreenStack(CameraManager cameraManager, Texture2D background, GraphicsDevice graphics)
        {
            _cameraManager = cameraManager;
            _background = background;
            _graphics = graphics;
            _hitboxDrawer = new HitboxDrawer(graphics);
            _finalRoomFlag = false;
            _finalRoomSound = false;
            _blackBars = false;
            _deathAnimationFlag = false;
            _timeStamp = 0;
        }
        
        public void Draw(SpriteBatch spriteBatch, Vector2 screenSize, GameTime gameTime, float zoom,
            float scale, GameObjectManager gameObjectManager, int playerObjectId)
        {
           
            // Setting Room State
            // RoomCleared.IsRoomCleared(gameTime);
        
            // Create a translation matrix for camera movement and zoom
            var translationMatrix = _cameraManager.CreateTranslationMatrix(
                gameObjectManager.GetGameObjectById(playerObjectId)._position,
                new Vector2(screenSize.X, screenSize.Y),
                zoom,
                scale, gameTime);
            
            GameGlobals._currentTranslationMatrix = translationMatrix;

            spriteBatch.Begin(SpriteSortMode.Deferred, null, SamplerState.PointClamp, null, null, null,
                translationMatrix);

            // when entering final room.
            if (_finalRoomSound)
            {
                GameGlobals._cameraManager.CameraShake(gameTime, 3);
                _finalRoomSound = false;
            }

            if (GameGlobals.IsGameOver && _deathAnimationFlag)
            {
                GameGlobals._cameraManager.FocusEffect(gameTime, 6);
                _blackBars = true;
                _timeStamp = gameTime.TotalGameTime.TotalSeconds;
                _deathAnimationFlag = false;
            }
            
            // Drawing the same background always
            if (GameGlobals._gameType == GameType.TechDemo)
            {
                spriteBatch.Draw(_background, new Rectangle(-2000, -2000, 9000, 15000), Color.White);
            }
            else
            {
                spriteBatch.Draw(_background, new Rectangle(-2000, -2000, 7000, 5000), Color.White);
            }

            // drawing room/corridor
            if (GameGlobals.roomManager.GetCurrentLocation() == Location.Room)
            {
                GameScreen.Draw(spriteBatch);
            }
            else if (GameGlobals.roomManager.GetCurrentLocation() == Location.Corridor)
            {
                CorridorScreen.Draw(spriteBatch);
            }
            else
            {
                GameGlobals.roomManager.BreakableWallRoom.Draw(spriteBatch);
            }
            
            _hitboxDrawer.DrawHitboxes(spriteBatch, gameObjectManager);
            gameObjectManager.DrawAllObjects(spriteBatch, gameTime);
            GameObjectsSpawnerManager.DebugDrawIllegalAreas();
            GameGlobals._pathfinderManager.Draw();
            
            // Changing the room/corridor if certain conditions are met
            Update();
            
            if (GameGlobals._inputManager.GetAction() == Action.DebugRoomSize)
            {
                var roomSize = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize;
                spriteBatch.Draw(_background, new Rectangle(roomSize.X * 32, roomSize.Y * 32, roomSize.Width * 32, roomSize.Height * 32), Color.Red);
            }
            
            if (_blackBars)
            {
                BlackBars(spriteBatch, gameTime, 6);
            }
            
            spriteBatch.End();
        }


        private void Update()
        {
            if (GameGlobals._gameType == GameType.TechDemo)
            {
                return;
            }

            if (GameGlobals.roomManager.AreWeInFinalRoom() && !_finalRoomFlag)
            {
                _finalRoomFlag = true;
                _finalRoomSound = true;
                _deathAnimationFlag = true;
                return;
            }

            if (GameGlobals.roomManager.GetCurrentLocation() == Location.BreakableWall)
            {
                var playerMid = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)
                    .GetSpriteMidPoint();
                var playerTileMapPosition = ((int)(playerMid.Y / 32), (int)(playerMid.X / 32));
                if (GameGlobals.roomManager.BreakableWallRoom.TiledMap[TileMapLayers.Walls]
                        .tilemap[playerTileMapPosition.Item1, playerTileMapPosition.Item2] > -1)
                {
                    // We do not call OnRoomEnter as this is a special Case and Handled in OnBreakableWallExit
                    GameGlobals.roomManager.OnBreakableWallExit();
                }
            }
            else if (GameGlobals.roomManager.GetCurrentLocation() == Location.Room)
            {
                if (BreakableWallData.IsEntered)
                {
                    GameGlobals.roomManager.OnRoomExit();
                    GameGlobals.roomManager.location = Location.BreakableWall;
                    GameGlobals.roomManager.OnBreakableWallEnter();
                }

                var roomObject = GameGlobals.roomManager.GetCurrentRoomObject();
                var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)
                    .GetSpriteMidPoint();
                // tilemap is in Y, then X format
                var playerTileMapPosition = ((int)(playerMidPoint.Y / roomObject.TiledUnitSize),
                    (int)(playerMidPoint.X / roomObject.TiledUnitSize));
                var doorTileMap = roomObject.TiledMap[TileMapLayers.Door]
                    .tilemap[playerTileMapPosition.Item1, playerTileMapPosition.Item2];

                // if we need updated room spawn locations, this is for debugging!
                // Console.WriteLine(GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position);
                // Console.WriteLine("{0}, {1}", playerTileMapPosition, doorTileMap);

                if (roomObject.CurrentRoomState == RoomState.RoomCleared && doorTileMap != -1)
                {
                    // determine in what direction we are going to move in the map
                    var direction = GameGlobals.roomManager.DetermineConnectionDirection(playerTileMapPosition);
                    if (direction != RoomGraph.Connection.None)
                    {
                        GameGlobals.roomManager.UpdateRoomLocation(direction);
                    }
                }
            }
            else
            {
                var playerPosition = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)
                    ._position;
                var currentCorridorDesign = GameGlobals.roomManager.GetCurrentCorridor().Design;

                // Console.WriteLine(GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position);

                if (currentCorridorDesign == CorridorDesign.Horizontal)
                {
                    if (playerPosition.X >= 1350f)
                    {
                        GameGlobals.roomManager.UpdateRoomLocation(RoomGraph.Connection.Right);
                    }
                    else if (playerPosition.X < 75f)
                    {
                        GameGlobals.roomManager.UpdateRoomLocation(RoomGraph.Connection.Left);
                    }
                }
                else
                {
                    if (playerPosition.Y >= 1350f)
                    {
                        GameGlobals.roomManager.UpdateRoomLocation(RoomGraph.Connection.Bottom);
                    }
                    else if (playerPosition.Y < 375f)
                    {
                        GameGlobals.roomManager.UpdateRoomLocation(RoomGraph.Connection.Top);
                    }
                }
            }
        }

        private void BlackBars(SpriteBatch spriteBatch, GameTime gameTime, int duration)
        {
            if (gameTime.TotalGameTime.TotalSeconds - _timeStamp <= duration)
            {
                // initialize the rectangles
                var width = 1;
                var height = 1;
                Texture2D blackBars = new Texture2D(spriteBatch.GraphicsDevice, width, height);
                var center = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._darkKnightObjectId).GetSpriteMidPoint();
                
                
                // draw them
                var windowSize = 400;
                var top = new Rectangle((int)center.X - 2000, (int)center.Y - 2000, 4000, 2000 - windowSize);
                var bottom = new Rectangle((int)center.X - 2000, (int)center.Y + windowSize, 4000, 2000);
                spriteBatch.Draw(blackBars, top, Color.Black);
                spriteBatch.Draw(blackBars, bottom, Color.Black);
            }
            else
            {
                // reset, when effect is done
                _timeStamp = 0;
                _blackBars = false;
            }
        }
    }
}
