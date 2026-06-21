using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheDarkKnight.Objects;

// Aliases to make the Code more readable
using GameObjectId = int;
using QuantizedPosition = (int, int);

/// <summary>
/// Simple Grid-based Spatial Hashing 
/// </summary>
public class SpatialHash{
    private const int cellSize = 32;
    /// <summary>
    /// Keep track of the Positions of the GameObjects in the Grid, to be able to detect movement and remove faster.
    /// </summary>
    private Dictionary<GameObjectId, QuantizedPosition> quantizedPositions = [];
    private Dictionary<QuantizedPosition, HashSet<GameObjectId>> spatialHash = [];

    private bool debugInfoEnabled = false;

    public SpatialHash() {
        GameGlobals._debugConsole.Add("debugSpatial", "Enabled the debug visualization for the Spatial Hashing", () => debugInfoEnabled = !debugInfoEnabled);
    }

    /// <summary>
    /// clears all the data from the Spatial Hash, meaning objects need to be readed after.
    /// </summary>
    public void ClearSpatialHash() {
        quantizedPositions = [];
        spatialHash = [];
    }

    /// <summary>
    /// Transforms the Vector into the Grid of the SpatialHash
    /// </summary>
    /// <param name="vec"></param>
    /// <returns></returns>
    private QuantizedPosition quanitzePosition(Vector2 vec) {
        return ((int)((vec.X + cellSize / 2) / cellSize ), (int)((vec.Y + cellSize / 2)  / cellSize));
    }

    private Vector2 unquanitzePosition(QuantizedPosition pos) {
        return new Vector2(pos.Item1 * cellSize + cellSize / 2, pos.Item2 * cellSize + cellSize / 2);
    }

    public List<GameObjectId> GetAllGameObjectsInRectangle(Rectangle rectangle) {
        HashSet<GameObjectId> result = new HashSet<GameObjectId>(128);
        
        var topLeftPos = quanitzePosition(new Vector2(rectangle.X, rectangle.Y));
        var bottomRightPos = quanitzePosition(new Vector2(rectangle.X + rectangle.Width, rectangle.Y + rectangle.Height));
        
        for (var x_index = topLeftPos.Item1 - 1; x_index < bottomRightPos.Item1 + 1; x_index++){
            for (var y_index = topLeftPos.Item2 - 1; y_index < bottomRightPos.Item2 +1; y_index++) {
                if (spatialHash.ContainsKey((x_index, y_index))){
                    result.UnionWith(spatialHash[(x_index, y_index)]);
                }
            }
        }

        return result.ToList();
    }

    /// <summary>
    /// Gets All the Ids of GameObjects in the Radius of the Position
    /// </summary>
    /// <param name="position"></param>
    /// <param name="radius"></param>
    /// <returns></returns>
    public List<GameObjectId> GetAllGameObjectsInRadius(Vector2 position, float radius) {
        HashSet<GameObjectId> result = new HashSet<GameObjectId>(128);
        
        var positionInSpatialHash = quanitzePosition(position);
        var spatialHashRadius = ((int)(radius/cellSize)) + 1;

        for (var x_index = positionInSpatialHash.Item1 - spatialHashRadius; x_index < positionInSpatialHash.Item1 + spatialHashRadius; x_index++) {
            for (var y_index = positionInSpatialHash.Item2 - spatialHashRadius; y_index < positionInSpatialHash.Item2 + spatialHashRadius; y_index++) {
                if (spatialHash.ContainsKey((x_index, y_index))){
                    result.UnionWith(spatialHash[(x_index, y_index)]);
                }
            }
        }

        return result.ToList();
    }

    public void AddGameObject(GameObject obj){
        var positionInSpatialHash = quanitzePosition(obj.GetSpatialHashPosition());
        quantizedPositions.Add(obj._id, positionInSpatialHash);
        if (spatialHash.ContainsKey(positionInSpatialHash)) {
            spatialHash[positionInSpatialHash].Add(obj._id);
        } else {
            spatialHash.Add(positionInSpatialHash, [obj._id]);
        }
    }

    public void UpdateGameObject(GameObject obj){
        var positionInSpatialHash = quanitzePosition(obj.GetSpatialHashPosition());
        var positionInSpatialHashAsKnown = quantizedPositions[obj._id];
        if (positionInSpatialHash != positionInSpatialHashAsKnown) {
            // If the Object Moved to another Cell, update their cell.
            spatialHash[positionInSpatialHashAsKnown].Remove(obj._id);

            // Clean Up empty Cells, to ensure faster processing
            if (spatialHash[positionInSpatialHashAsKnown].Count == 0){
                spatialHash.Remove(positionInSpatialHashAsKnown);
            }

            // Check if the Bucket already exists
            if (spatialHash.ContainsKey(positionInSpatialHash)) {
                spatialHash[positionInSpatialHash].Add(obj._id);
            } else {
                spatialHash.Add(positionInSpatialHash, [obj._id]);
            }
            quantizedPositions[obj._id] = positionInSpatialHash;
        }
    }
    
    public void RemoveGameObject(GameObject obj) {
        var positionInSpatialHashAsKnown = quantizedPositions[obj._id];
        quantizedPositions.Remove(obj._id);
        spatialHash[positionInSpatialHashAsKnown].Remove(obj._id);

        // Clean Up empty Cells, to ensure faster processing
        if (spatialHash[positionInSpatialHashAsKnown].Count == 0){
            spatialHash.Remove(positionInSpatialHashAsKnown);
        }
    }

    public void DrawDebugInformation() {
        if (!debugInfoEnabled) {
            return;
        }

        // Temporary 1x1 Texture to be able to draw a filled rectangle
        var debugTexture = new Texture2D(GameGlobals._spriteBatch.GraphicsDevice, 1,1);
        Color[] data =
        [
            Color.White,
        ];
        debugTexture.SetData(data); // Apply the color data to the texture

        float rectSize = 14.0f;
        Vector2 rectoffset = new Vector2(rectSize / 2, rectSize / 2);
        int count = 0;
        // Draw a Red Dot for each active Bucket
        foreach (var bucket in spatialHash) {
            var midpoint = unquanitzePosition(bucket.Key);
            var rect = new Rectangle((midpoint - rectoffset).ToPoint(), ((rectoffset * 2).ToPoint()));

            GameGlobals._spriteBatch.Draw(debugTexture, rect, Color.Red);
            foreach (GameObjectId id in bucket.Value){
                var objPos = GameGlobals._gameObjectManager.GetGameObjectById(id).GetSpatialHashPosition();
                DrawLine(debugTexture, midpoint, objPos, Color.Red, 1.0f);
                count += 1; 
            }
        }

        Console.WriteLine($"Count of Spatialhashobjects: {count}");

        float rectSizeObj = 8.0f;
        Vector2 rectoffsetObj = new Vector2(rectSizeObj / 2, rectSizeObj / 2);
        var playerPosition = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpatialHashPosition();
        var searchRadius = 96.0f;
        // Draw a Blue Dot for each Object in given Radius
        var objectsInRadius = GetAllGameObjectsInRadius(playerPosition, searchRadius);
        DrawCircle(debugTexture, playerPosition, searchRadius, Color.AliceBlue, 1.0f);
        DrawSearchAreaCircle(debugTexture, playerPosition, searchRadius);
        foreach (var id in objectsInRadius) {
            var objPos = GameGlobals._gameObjectManager.GetGameObjectById(id).GetSpatialHashPosition();
            var rect = new Rectangle((objPos - rectoffsetObj).ToPoint(), ((rectoffsetObj * 2).ToPoint()));
            GameGlobals._spriteBatch.Draw(debugTexture, rect, Color.Blue);
        }

        var rectangle = new Rectangle(playerPosition.ToPoint(), new Point(35, 100));
        var objectsInRectangle = GetAllGameObjectsInRectangle(rectangle);
        DrawRectangle(debugTexture, rectangle, Color.Bisque, 1.0f);
        DrawSearchAreaInRectangle(debugTexture, rectangle);
        foreach (var id in objectsInRectangle) {
            var objPos = GameGlobals._gameObjectManager.GetGameObjectById(id).GetSpatialHashPosition();
            var rect = new Rectangle((objPos - rectoffsetObj).ToPoint(), ((rectoffsetObj * 2).ToPoint()));
            GameGlobals._spriteBatch.Draw(debugTexture, rect, Color.Yellow);
        }
    }

    /// <summary>
    /// Internal Draw Line Routine for Debug Draw
    /// </summary>
    /// <param name="debugTexture"></param>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="color"></param>
    /// <param name="thickness"></param>
    private void DrawLine(Texture2D debugTexture, Vector2 start, Vector2 end, Color color, float thickness)
    {
        Vector2 direction = end - start;
        float length = direction.Length();
        direction.Normalize();

        // Calculate the angle of the line
        float angle = (float)Math.Atan2(direction.Y, direction.X);

        // Draw the line as a rectangle
        GameGlobals._spriteBatch.Draw(debugTexture, start, null, color, angle, Vector2.Zero, new Vector2(length, thickness), SpriteEffects.None, 0);
    }

    private void DrawCircle(Texture2D debugTexture, Vector2 center, float radius, Color color, float thickness)
    {
        int segments = 32; // Number of segments to approximate the circle
        float angleStep = MathHelper.TwoPi / segments;

        for (int i = 0; i < segments; i++)
        {
            float angle1 = i * angleStep;
            float angle2 = (i + 1) * angleStep;

            Vector2 point1 = center + new Vector2((float)Math.Cos(angle1), (float)Math.Sin(angle1)) * radius;
            Vector2 point2 = center + new Vector2((float)Math.Cos(angle2), (float)Math.Sin(angle2)) * radius;

            DrawLine(debugTexture, point1, point2, color, thickness);
        }
    }

    private void DrawRectangle(Texture2D debugTexture, Rectangle rectangle, Color color, float thickness)
    {
        // Draw the four sides of the rectangle
        DrawLine(debugTexture, new Vector2(rectangle.Left, rectangle.Top), new Vector2(rectangle.Right, rectangle.Top), color, thickness); // Top
        DrawLine(debugTexture, new Vector2(rectangle.Right, rectangle.Top), new Vector2(rectangle.Right, rectangle.Bottom), color, thickness); // Right
        DrawLine(debugTexture, new Vector2(rectangle.Right, rectangle.Bottom), new Vector2(rectangle.Left, rectangle.Bottom), color, thickness); // Bottom
        DrawLine(debugTexture, new Vector2(rectangle.Left, rectangle.Bottom), new Vector2(rectangle.Left, rectangle.Top), color, thickness); // Left
    }


    private void DrawSearchAreaCircle(Texture2D debugTexture, Vector2 position, float radius) {
        var positionInSpatialHash = quanitzePosition(position);
        var spatialHashRadius = ((int)(radius/cellSize)) + 1;

        for (var x_index = positionInSpatialHash.Item1 - spatialHashRadius; x_index < positionInSpatialHash.Item1 + spatialHashRadius; x_index++) {
            for (var y_index = positionInSpatialHash.Item2 - spatialHashRadius; y_index < positionInSpatialHash.Item2 + spatialHashRadius; y_index++) {
                var upperLeft = unquanitzePosition((x_index, y_index)) - new Vector2(cellSize / 2, cellSize / 2);
                var size = new Vector2(cellSize , cellSize);
                DrawRectangle(debugTexture, new Rectangle(upperLeft.ToPoint(), size.ToPoint()), Color.Aqua, 2.0f);
            }
        }
    }

    public void DrawSearchAreaInRectangle(Texture2D debugTexture, Rectangle rectangle) {
        HashSet<GameObjectId> result = [];
        var topLeftPos = quanitzePosition(new Vector2(rectangle.X, rectangle.Y));
        var bottomRightPos = quanitzePosition(new Vector2(rectangle.X + rectangle.Width, rectangle.Y + rectangle.Height));
        
        for (var x_index = topLeftPos.Item1 - 1; x_index < bottomRightPos.Item1 + 1; x_index++){
            for (var y_index = topLeftPos.Item2 - 1; y_index < bottomRightPos.Item2 +1; y_index++) {
                var upperLeft = unquanitzePosition((x_index, y_index)) - new Vector2(cellSize / 2, cellSize / 2);
                var size = new Vector2(cellSize , cellSize);
                DrawRectangle(debugTexture, new Rectangle(upperLeft.ToPoint(), size.ToPoint()), Color.Orange, 2.0f);
            }
        }
    }
}