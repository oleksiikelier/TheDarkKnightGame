using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;
using Action = TheDarkKnight.Managers.Action;

namespace TheDarkKnight.Game.Components.Behavior;

public class BreakableWallBehaviorComponent : GameObjectComponent
{
    [JsonInclude]
    private bool _inTop;
    [JsonInclude]
    private (int, int) _rowSize;
    [JsonInclude]
    private (int, int) _colSize;
    [JsonInclude]
    private FileBackedTexture2D _holeTexture;
    [JsonInclude]
    private FileBackedTexture2D _stonesTexture;
    [JsonInclude]
    private FileBackedTexture2D _horizontalStones;
    [JsonInclude]
    private FileBackedTexture2D _horizontalHole;
    // the lower, the higher the rate
    [JsonInclude]
    private int SpawnRate = 1;

    [JsonInclude] private Rectangle _hitbox = BreakableWallData.Hitbox;
    [JsonInclude] private Vector2 _spawnPoint = BreakableWallData.SpawnPoint;
    [JsonInclude] public bool _isBroken = BreakableWallData.IsBroken;

    [JsonConstructor]
    public BreakableWallBehaviorComponent() {}

    public BreakableWallBehaviorComponent(int spawnrate)
    {
        SpawnRate = spawnrate;
        _type = GameObjectComponentType.BreakableWallBehaivorComponent;
        
        _rowSize = (BreakableWallData.Hitbox.Height, BreakableWallData.Hitbox.Width);
        _colSize = (BreakableWallData.Hitbox.Width, BreakableWallData.Hitbox.Height);
        
        _holeTexture = new FileBackedTexture2D(Paths.BreakableWallHole);
        _stonesTexture = new  FileBackedTexture2D(Paths.BreakableWallStones);
        _horizontalHole = new FileBackedTexture2D(Paths.BreakableWallHorizontalHole);
        _horizontalStones = new  FileBackedTexture2D(Paths.BreakableWallHorizontalStones);
    }

    public override void Draw(GameTime gameTime)
    {
        if (_inTop)
        {
            GameGlobals._spriteBatch.Draw(_horizontalHole.GetTexture(),
                BreakableWallData.Hitbox, Color.White);

            if (!BreakableWallData.IsBroken)
            {
                GameGlobals._spriteBatch.Draw(_horizontalStones.GetTexture(),
                    BreakableWallData.Hitbox, Color.White);
            }
        }
        else
        {
            GameGlobals._spriteBatch.Draw(_holeTexture.GetTexture(),
                BreakableWallData.Hitbox, Color.White);

            if (!BreakableWallData.IsBroken)
            {
                GameGlobals._spriteBatch.Draw(_stonesTexture.GetTexture(),
                    BreakableWallData.Hitbox, Color.White);
            }
        }
    }

    public override void Initialize()
    {
        if (GameGlobals._gameType == GameType.TechDemo)
        {
            return;
        }
        var random = new Random();
        if (random.Next(0, SpawnRate) == 0)
        {
            SpawnBreakableWall(FindBorders());
        }
        else
        {
            BreakableWallData.Hitbox = Rectangle.Empty;
        }
    }

    public override void Update(GameTime gameTime, string memberName = "")
    {
        if (BreakableWallData.IsBroken && ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById
                (GameGlobals._playerObjectId)).GetSpriteHitbox().Intersects(BreakableWallData.Hitbox))
        {
            BreakableWallData.IsEntered = true;
        }
        else
        {
            BreakableWallData.IsEntered = false;
        }
    }

    private (List<Point>, List<Point>) FindBorders()
    {
        var positionsCol = new List<Point>();

        var startY = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Y;
        var endY = startY + GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Height;
        var startX = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.X;
        var endX = startX + GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Width;
       
            for (int y = startY; y < (endY - _colSize.Item2 / 32); y++)
            {
                if (GameGlobals.roomManager.GetCurrentRoomObject().TiledMap[TileMapLayers.Walls].tilemap[y, 0] > -1)
                {
                    positionsCol.Add(new Point(0, y * 32));
                }

                if (GameGlobals.roomManager.GetCurrentRoomObject().TiledMap[TileMapLayers.Walls].tilemap[y,
                        endX - 1] > -1)
                {
                    positionsCol.Add(new Point(((endX + 1) * 32 - _colSize.Item1), y * 32));
                }

            }

            var positionsRow = new List<Point>();
            for (int x = startX; x < endX - _colSize.Item1 / 32; x++)
            {
                if (GameGlobals.roomManager.GetCurrentRoomObject().TiledMap[TileMapLayers.Walls].tilemap[
                        startY, x] > -1)
                {
                    positionsRow.Add(new Point(x * 32 ,(startY - 1) * 32));
                }


                if (GameGlobals.roomManager.GetCurrentRoomObject().TiledMap[TileMapLayers.Walls].tilemap[
                        endY - 1, x] > -1)
                {
                    positionsRow.Add(new Point(x * 32, (endY + 1) * 32 - _colSize.Item1));
                }
            }
        return (positionsRow, positionsCol);
    }

    private void SpawnBreakableWall((List<Point>, List<Point>) positions)
    {
        var random = new Random();
        Point position;
        if (random.Next(0, 2) == 0)
        {
            position = positions.Item1[random.Next(0, positions.Item1.Count)];
            BreakableWallData.Hitbox.Width = _rowSize.Item1;
            BreakableWallData.Hitbox.Height = _rowSize.Item2;
            _inTop = true;
            BreakableWallData.SpawnPoint = new Vector2(position.X + BreakableWallData.Hitbox.Width / 2,0);
            if (position.Y > 1000)
            {
                BreakableWallData.SpawnPoint.Y = position.Y - GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteHitbox().Height * 3;
            }
            else
            {
                BreakableWallData.SpawnPoint.Y = position.Y + 200;
            }
        }
        else
        {
            position = positions.Item2[Math.Max(random.Next(0, positions.Item2.Count), 0)];
            BreakableWallData.Hitbox.Width = _colSize.Item1;
            BreakableWallData.Hitbox.Height = _colSize.Item2;
            _inTop = false;
            BreakableWallData.SpawnPoint = new Vector2(0, position.Y + BreakableWallData.Hitbox.Height / 2);
            if (position.X > 1000)
            {
                BreakableWallData.SpawnPoint.X = position.X - 250;
            }
            else
            {
                BreakableWallData.SpawnPoint.X = position.X + 200;
            }
        }
        BreakableWallData.Hitbox.X = position.X;
        BreakableWallData.Hitbox.Y = position.Y;
        _spawnPoint = BreakableWallData.SpawnPoint;
        _hitbox = BreakableWallData.Hitbox;
        (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as BreakableWall).Position = position;
        Console.WriteLine("Position of BW:: " + position);
    }

    public override void OnReload()
    {
        BreakableWallData.Hitbox = _hitbox;
        BreakableWallData.SpawnPoint = _spawnPoint;
        BreakableWallData.IsBroken = _isBroken;
    }
}