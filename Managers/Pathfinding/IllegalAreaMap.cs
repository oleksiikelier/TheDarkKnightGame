using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Managers.Pathfinding;

enum MapBlockType {
    None,
    Map,
    Object,
}

public class IllegalAreaMapRectangleChachingContext{
    public int _resolution;
    public (int,int) _offset;
    public int squareSize;
    public Dictionary<(int, int), bool> cachedLookup;

    public IllegalAreaMapRectangleChachingContext((int,int) offset, int squareSize) {
        _resolution = 8;
        _offset = offset;
        cachedLookup = [];
        this.squareSize = squareSize;
    }
}

public class IllegalAreaMap {
    private readonly int Resolution = 32; 
    private readonly int RadiusAroundObstacles = 0;
    private QuantMap2D<MapBlockType> blockedLookup = new QuantMap2D<MapBlockType>(-10,-10,42,42);

    public bool _drawDebugInfo = false;

    private HashSet<GameObjectType> objectTypesToIgnore;

    public IllegalAreaMap(int resolution) {
        Resolution = resolution;
        this.objectTypesToIgnore = [];
    }

    /// <summary>
    /// Illegal Area Map, which ignores certain Types of Objects
    /// </summary>
    /// <param name="objectTypesToIgnore"></param>
    public IllegalAreaMap(int resolution, int radiusAroundObstacles, HashSet<GameObjectType> objectTypesToIgnore) {
        Resolution = resolution;
        RadiusAroundObstacles = radiusAroundObstacles;
        this.objectTypesToIgnore = objectTypesToIgnore;
    }

    public void ResetAndUpdate() {
        Reset();
        UpdateFromCurrentTileMap();
        UpdateFromCurrentGameObjects();
    }

    public void Reset() {
        var roomsSize = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize;
        blockedLookup = new QuantMap2D<MapBlockType>(roomsSize.X - 10,roomsSize.Y - 30,roomsSize.Width + 40,roomsSize.Height + 40);
    }

    public void UpdateFromCurrentTileMap() {
        for (int i = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Y; i <  GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Y + GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Height; i++)
        {
            for (int j = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.X; j < GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.X + GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Width; j++)
            {
                if (GameGlobals.roomManager.GetCurrentRoomObject().TiledMap[TileMapLayers.Collision]
                        .tilemap[i, j] != -1)
                {
                    // x and y are flipped in the TiledMap for some Reason.
                    // So in the order map[y, x], that's why we do j, i for x,y
                    var pos = (j * GameGlobals.roomManager.GetCurrentRoomObject().TiledUnitSize / Resolution, 
                            i * GameGlobals.roomManager.GetCurrentRoomObject().TiledUnitSize / Resolution);
                    for (int x = pos.Item1 - RadiusAroundObstacles; x <= pos.Item1 + RadiusAroundObstacles; x++) {
                        for (int y = pos.Item2 - RadiusAroundObstacles; y <= pos.Item2 + RadiusAroundObstacles; y++) {
                            blockedLookup.SetValue((x,y), MapBlockType.Map);
                        }
                    }
                }
            }
        }
    }

    public void UpdateFromCurrentGameObjects() {
        foreach (var obj in GameGlobals._gameObjectManager.GetAllObjects()) {
            if (obj.obj.HasComponent(Objects.GameObjectComponentType.ColliderComponenent)) {
                // do not add collision from inactive or ignored objects or types
                if (objectTypesToIgnore.Contains(obj.obj._objectType) || !obj.obj._isActive) continue;
                var collision_rect =obj.obj.GetSpriteHitbox();
                for (var x = collision_rect.X / Resolution; x <= (collision_rect.X + collision_rect.Width) / Resolution; x++) {
                    for (var y = collision_rect.Y / Resolution; y <= (collision_rect.Y + collision_rect.Height) / Resolution; y++) {
                        if (!blockedLookup.InBounds((x,y))) {
                            Console.WriteLine("Object {0} is not in bounds of Lookup2D at x={1},y={2}", obj.obj.ToString(), x, y);
                            continue;
                        }
                        for (int x2 = x - RadiusAroundObstacles; x2 <= x + RadiusAroundObstacles; x2++) {
                            for (int y2 = y - RadiusAroundObstacles; y2 <= y + RadiusAroundObstacles; y2++) {
                                blockedLookup.SetValue((x2,y2), MapBlockType.Object);
                            }
                        }
                    }
                }
            }
        }
    }

    public bool IsRectangleBlockedFixedSizeCached(int rect_x, int rect_y, IllegalAreaMapRectangleChachingContext cache) {
        var scaled_x = ((rect_x + cache._offset.Item1)/ cache._resolution);
        var scaled_y = ((rect_y + cache._offset.Item2) / cache._resolution);
        if (cache.cachedLookup.ContainsKey((scaled_x, scaled_y))) {
            return cache.cachedLookup[(scaled_x, scaled_y)];
        } else {
            var temp = IsRectangleBlockedOpt((rect_x + cache._offset.Item1), (rect_y + cache._offset.Item2), cache.squareSize, cache.squareSize);
            cache.cachedLookup.Add((scaled_x, scaled_y), temp);
            return temp;
        }
    }

    public bool IsRectangleBlockedOpt(int rect_x, int rect_y, int width, int height) {
        for (var x = rect_x / Resolution; x <= (rect_x + width) / Resolution; x++) {
            for (var y = rect_y / Resolution; y <= (rect_y + height) / Resolution; y++) {
                if (blockedLookup.GetValue((x, y)) != MapBlockType.None) {
                    return true;
                }
            }
        }
        return false;
    }

    public bool IsRectangleBlocked(Rectangle rectangle) {
        for (var x = rectangle.X / Resolution; x <= (rectangle.X + rectangle.Width) / Resolution; x++) {
            for (var y = rectangle.Y / Resolution; y <= (rectangle.Y + rectangle.Height) / Resolution; y++) {
                if (blockedLookup.GetValue((x, y)) != MapBlockType.None) {
                    return true;
                }
            }
        }
        return false;
    }
    
    public bool IsQuantPointBlocked((int,int) quantPoint) {
        if (!blockedLookup.InBounds(quantPoint)) return true;
        return blockedLookup.GetValue(quantPoint) != MapBlockType.None;
    }

    public void DrawDebugInfo() {
        if (!_drawDebugInfo) {
            return;
        }

        // Temporary 1x1 Texture to be able to draw a filled rectangle
        var debugTexture = new Texture2D(GameGlobals._spriteBatch.GraphicsDevice, 1,1);
        Color[] data =
        [
            Color.White * 0.5f,
        ];
        debugTexture.SetData(data); // Apply the color data to the texture

        // Enable Transparency and set back later

        foreach ((var key, var value) in blockedLookup.GetAll()) {
            var area = new Rectangle(key.Item1 * Resolution, key.Item2 * Resolution, Resolution, Resolution);
            if (value == MapBlockType.Map) {
                GameGlobals._spriteBatch.Draw(debugTexture, area, Color.IndianRed);
            } else if (value == MapBlockType.Object){
                GameGlobals._spriteBatch.Draw(debugTexture, area, Color.AliceBlue);
            }
        }

        var playerPosition = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint().ToPoint();
        var MinDistanceToIllegalArea = 100.0f;

        Rectangle checkRectangle = new Rectangle((int)(playerPosition.X - MinDistanceToIllegalArea / 2),
                                                (int)(playerPosition.Y - MinDistanceToIllegalArea / 2),
                                                (int)MinDistanceToIllegalArea,
                                                (int)MinDistanceToIllegalArea
                                                );
        if (this.IsRectangleBlocked(checkRectangle)){
            GameGlobals._spriteBatch.Draw(debugTexture, checkRectangle, Color.DarkRed);
        } else {
            GameGlobals._spriteBatch.Draw(debugTexture, checkRectangle, Color.DarkGreen);
        }

    }
}