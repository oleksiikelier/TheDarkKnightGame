using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Managers.Pathfinding;

/// <summary>
/// A computed Path, Solution to a Pathfinding Operation
/// If no Solution was found, isSolution is set to True,
///  otherwise the travelPoints have the needed Path.
/// </summary>
public class Path{
    /// <summary>
    /// Whether a Solution was found.
    /// </summary>
    public bool isSolution;
    public List<Vector2> travelPoints = [];

    public void Draw() {
        var debugTexture = new Texture2D(GameGlobals._spriteBatch.GraphicsDevice, 1,1);
        Color[] data =
        [
            Color.White,
        ];
        debugTexture.SetData(data); // Apply the color data to the texture

        if (isSolution && travelPoints.Count > 1) {
            var i = 0;
            while (i < travelPoints.Count - 1) {
                DrawLine(debugTexture, travelPoints[i],travelPoints[i+1], Color.Red, 4.0f);
                GameGlobals._spriteBatch.DrawString(GameGlobals._pixelFont,i.ToString(), travelPoints[i], Color.White);
                i++;
            }
        }
    }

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
}

public class Pathfinder{
    const int Resolution = 32;
    Rectangle roomSize;
    private IllegalAreaMap illegalAreaMap;
    private List<(int, int)> allPossibleNodesForThisMap = [];
    private Texture2D debugTexture;
    public bool drawDebug = false;
    private QuantMap2D<(int,int)> debugPreviousMap = new QuantMap2D<(int, int)>(0, 0, 1, 1);
    
    // reuse the old maps instead of recomputing huge lookup tables every time, we reset them anyway
    private QuantMap2D<float> gScore;
    private QuantMap2D<float> fScore;
    private QuantMap2D<(int,int)> previousMap;


    public Pathfinder() {
        illegalAreaMap = new IllegalAreaMap(Resolution, 1,[GameObjectType.Player, GameObjectType.Enemy, GameObjectType.Ally, GameObjectType.Pet, GameObjectType.Item, GameObjectType.Trap, GameObjectType.TrapTrigger, GameObjectType.Effect, GameObjectType.Spell]);
        // Temporary 1x1 Texture to be able to draw a filled rectangle
        debugTexture = new Texture2D(GameGlobals._spriteBatch.GraphicsDevice, 1,1);
        Color[] data =
        [
            Color.White,
        ];
        debugTexture.SetData(data); // Apply the color data to the texture
        roomSize = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize;
        illegalAreaMap.ResetAndUpdate();
        allPossibleNodesForThisMap = GetAllNodes();
        
        gScore = new QuantMap2D<float>(roomSize.X - 10, roomSize.Y - 10, roomSize.Width + 20, roomSize.Height + 20);
        fScore = new QuantMap2D<float>(roomSize.X - 10, roomSize.Y - 10, roomSize.Width + 20, roomSize.Height + 20);
        previousMap = new QuantMap2D<(int, int)>(roomSize.X - 10, roomSize.Y - 10, sizeX: roomSize.Width + 20, roomSize.Height + 20);
    }

    private (int,int) quantisizePosition(Vector2 vec) {
        return ((int)(vec.X / Resolution), (int)(vec.Y / Resolution));
    }
    private Vector2 unquantisizePosition((int,int) quantPos) {
        return new Vector2(quantPos.Item1 * Resolution + Resolution / 2, quantPos.Item2 * Resolution + Resolution / 2);
    }

    private ((int,int), float)[] GetAllNeighbours((int,int) n) {
        return [
        ((n.Item1 - 1, n.Item2 - 1), 1.4f), // top left
        ((n.Item1 - 1, n.Item2), 1.0f),     // left
        ((n.Item1 - 1, n.Item2 + 1), 1.4f), // bottom left
        ((n.Item1, n.Item2 - 1), 1.0f),     // up
        ((n.Item1, n.Item2 + 1), 1.0f),     // down
        ((n.Item1 + 1, n.Item2 - 1), 1.4f), // top right
        ((n.Item1 + 1, n.Item2), 1.0f),     // right
        ((n.Item1 + 1, n.Item2 + 1), 1.4f)  // bottom right
        ];
    }

    private float distancePointToEnd((int,int) point, (int,int) end) {
        return (float)Math.Sqrt(Math.Pow(point.Item1 - end.Item1, 2) + Math.Pow(point.Item2 - end.Item2, 2) );
    }

    public Path findPathFromTo(Vector2 start, Vector2 end) {
        // get all nodes and dimension of room
        List<(int, int)> allNodes = allPossibleNodesForThisMap;
        bool foundSolution = false;

        // Perform Dijkstra from start node to end node
        var startNode = quantisizePosition(start);
        var endNode = quantisizePosition(end);
        
        PriorityQueue<(int,int), float> queue = new PriorityQueue<(int,int), float>();

        gScore.SetValue(startNode, 0);
        fScore.SetValue(startNode, 0);
        queue.Enqueue(startNode, 0);

        // Add Inital distances to start node
        foreach (var node in allNodes) {
            if (node != startNode) {
                gScore.SetValue(node, float.PositiveInfinity);
                fScore.SetValue(node, float.PositiveInfinity);
            }
        }

        // Main Loop of A*
        while (queue.Count != 0) {
            var min_next = queue.Dequeue();

            if (min_next == endNode) {
                // we are done return best path
                foundSolution = true;
                break;
            }

            var neighbours = GetAllNeighbours(min_next);
            foreach ((var neighbour, var dist) in neighbours) {
                // Check if it is a valid node
                if (!gScore.InBounds(neighbour)) continue;
                // Only go through unblocked Points, ignore if it is the endpoint to kinda fix walkin to walls
                // and not having a viable path.
                if (illegalAreaMap.IsQuantPointBlocked(neighbour) && neighbour != endNode) {
                    continue;
                }

                var alternative_distance = gScore.GetValue(min_next) + dist;
                if (alternative_distance < gScore.GetValue(neighbour)) {
                    previousMap.SetValue(neighbour, min_next);
                    gScore.SetValue(neighbour, alternative_distance);
                    var estimatedTotalDistance = alternative_distance + distancePointToEnd(neighbour, endNode);
                    fScore.SetValue(neighbour, estimatedTotalDistance);
                    queue.Enqueue(neighbour, estimatedTotalDistance);
                }
            }
        }

        // Debug Draw
        if (drawDebug) {
            // save previousmap for later
            debugPreviousMap = previousMap;
        }

        var path = new Path();
        path.isSolution = foundSolution;

        if (foundSolution) {
            var currentNode = endNode;
            path.travelPoints.Add(unquantisizePosition(endNode));
            while (currentNode != startNode) {
                currentNode = previousMap.GetValue(currentNode);
                path.travelPoints.Add(unquantisizePosition(currentNode));
            }
            path.travelPoints.Reverse();
        }

        return path;
    }
    
    public void DebugDraw() {
        if (drawDebug) {
            illegalAreaMap._drawDebugInfo = true;
            illegalAreaMap.DrawDebugInfo();
            foreach (var node in allPossibleNodesForThisMap) {
                if (debugPreviousMap.GetValue(node) != default) {
                    DrawLine(debugTexture, 
                    unquantisizePosition(node), 
                    unquantisizePosition(debugPreviousMap.GetValue(node)),
                    Color.DarkGreen,
                    4.0f);
                }
            }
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

    private List<(int, int)> GetAllNodes() {
        List<(int, int)> list = new List<(int, int)>(roomSize.Width * roomSize.Height + 32);

        for (int x = roomSize.X; x <= roomSize.X + roomSize.Width; x++ ) {
            for (int y = roomSize.Y; y <= roomSize.Y + roomSize.Height; y++ ) {
                list.Add((x,y));
            }
        }

        return list;
    }
}

/// <summary>
/// A Alternative to using A dictionary, hopefully faster
/// </summary>
/// <typeparam name="T"></typeparam>
public class QuantMap2D<T> {
    private int _offsetX;
    private int _offsetY;
    private int _sizeX;
    private int _sizeY;

    private T[,] grid;

    public QuantMap2D(int offsetX, int offsetY, int sizeX, int sizeY) {
        _offsetX = offsetX;
        _offsetY = offsetY;
        _sizeX = sizeX + 1;
        _sizeY = sizeY + 1;
        grid = new T[_sizeX, _sizeY];
        for(var x = 0; x < _sizeX; x++){
            for(var y = 0; y < _sizeY; y++){
                grid[x,y] = default;
            }
        }
    }

    public void SetValue((int,int) pos, T value) {
        if (!InBounds(pos)) return;
        grid[pos.Item1 - _offsetX, pos.Item2 - _offsetY] = value;
    }

    public T GetValue((int,int) pos) {
        if (!InBounds(pos)) return default; 
        return grid[pos.Item1 - _offsetX, pos.Item2 - _offsetY];
    }

    public bool InBounds((int, int) pos) {
        if (pos.Item1 < _offsetX) return false;
        if (pos.Item2 < _offsetY) return false;
        if (pos.Item1 > _sizeX - _offsetX) return false;
        if (pos.Item2 > _sizeY - _offsetY) return false;
        return true;
    }

    public List<((int, int) , T)> GetAll() {
        List<((int, int) , T)> result = [];
        for(var x = 0; x < _sizeX; x++){
            for(var y = 0; y < _sizeY; y++){
                result.Add(((x + _offsetX, y + _offsetY), grid[x, y]));
            }
        }
        return result;
    }
}