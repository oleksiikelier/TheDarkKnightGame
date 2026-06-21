using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Managers.Pathfinding;

namespace TheDarkKnight.Managers;

public static class PointsManager
{
    private static int Width;
    private static int Height;
    private static int RoomX;
    private static int RoomY;
    private static double MinDistanceToIllegalArea;
    public static int MaxPointsForGame;
    private static IllegalAreaMap illegalAreaMap;

    static PointsManager()
    {
    }
    
    public static void UpdateRoomData(IllegalAreaMap illegalArea) {
        illegalAreaMap = illegalArea;
        // Currently I've subtracted 10 because otherwise the CollisionWithWallsComponent throws null error for some reason
        RoomX = (GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.X) * 32;
        RoomY = (GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Y) * 32;
        Width = (GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Width) * 32;
        Height = (GameGlobals.roomManager.GetCurrentRoomObject().RoomSize.Height) * 32;
        
        // Since algorithm is randomised it's generates ~30 points with settings distance=150, k=300 
        // (Distance between points = 150, tries to find a spot for a point before leaving it = 300)
        // However we don't need that many, so I am only selecting 10 after the algorithm finishes.
        // It's important that algorithm finishes it's work, because if we pick first 10 points they are guaranteed
        // to be centered near the p0 point, which is starting point of the propagation.
        MaxPointsForGame = 5;
        
        // Original algorithm have only distance between points. We are also interested in distance from point
        // to illegalArea.
        MinDistanceToIllegalArea = 128.0f;
    }

    private static float ToRadians(float angle)
    {
        return (MathF.PI / 180) * angle;
    }
    
    /// <summary>
    /// Checks if point is valid to be a spawnPoint. I.e. if it's inside the game screen, and not "in the wall".
    /// In order to check if the point is "inside the wall: we need to be sure that Y coordinate (point.Y) of the point is lower
    /// then the wall (MinHeight).
    /// </summary>
    /// <param name="grid">Grid which is being used in the Poisson sampling algorithm.</param>
    /// <param name="cellSize">Size of the cell in the grid.</param>
    /// <param name="gridWidth">Width of the grid.</param>
    /// <param name="gridHeight">Height of the grid.</param>
    /// <param name="point">Point to validate</param>
    /// <param name="radius">Radius of the point.</param>
    /// <returns></returns>
    private static bool IsValidPoint(Vector2[,] grid, float cellSize, int gridWidth, int gridHeight, Vector2 point, float radius, IllegalAreaMapRectangleChachingContext cache)
    {
        // Check if point is inside the game screen & not inside the wall.
        if (point.X < RoomX + 1|| point.X >= Width - 1 || point.Y < RoomY + 1 || point.Y >= Height - 1)
        {
            return false;
        }
        
        // Check if point is outside of the illegalAreas (Needs some work)
        // build Rectangle to check with:
        if (illegalAreaMap.IsRectangleBlockedFixedSizeCached((int)point.X,(int)point.Y, cache)){
            return false;
        }
        
        // Check if point satisfies the condition for the Poisson distribution.
        // Read article in #241 for more details on this part.
        // (Basically we want to make sure that new point is maintaining
        // user defined radius to other points).
        var xIndex = (int)Math.Floor(point.X / cellSize);
        var yIndex = (int)Math.Floor(point.Y / cellSize);
        var i0 = Math.Max(xIndex - 1, 0);
        var i1 = Math.Min(xIndex + 1, gridWidth - 1);
        var j0 = Math.Max(yIndex - 1, 0);
        var j1 = Math.Min(yIndex + 1, gridHeight - 1);

        for (var i = i0; i <= i1; i++)
        {
            for (var j = j0; j <= j1; j++)
            {
                if (grid[i, j] != Vector2.Zero)
                {
                    if (Vector2.Distance(grid[i, j], point) < radius)
                    {
                        return false;
                    }
                }
            }
        }

        return true;

    }
    
    private static void InsertPoint(Vector2[,] grid, float cellSize, Vector2 point)
    {
        int xIndex = (int)Math.Floor(point.X / cellSize);
        int yIndex = (int)Math.Floor(point.Y / cellSize);
        grid[xIndex, yIndex] = point;
        
    }

    /// <summary>
    /// Poisson sampling algorithm.
    /// </summary>
    /// <param name="radius">User defined distance between all points.</param>
    /// <param name="k">Number of tries before dropping the point.</param>
    /// <returns></returns>
    public static List<Vector2> PoissonDiskSampling(float radius, int k)
    {
        List<Vector2> points = new List<Vector2>();
        List<Vector2> active = new List<Vector2>();

        Random rnd = new Random();
        IllegalAreaMapRectangleChachingContext illegalAreaCache = new IllegalAreaMapRectangleChachingContext((- (int)MinDistanceToIllegalArea / 2, - (int)MinDistanceToIllegalArea / 2), (int)MinDistanceToIllegalArea);
        
        // p0 - is starting point of the algorithm. It's important that this point is outside the illegal area,
        // because otherwise algorithm will try to spawn points there and fail because of the constraint in lines 71 - 78.
        var rooms_size = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize;
        const int shrinkConstant = 4; 
        rooms_size.Y += shrinkConstant;
        rooms_size.X += shrinkConstant;
        rooms_size.Height -= 3 * shrinkConstant;
        rooms_size.Width -= 3 * shrinkConstant;
        var upper_bound = rooms_size.Y * 32;
        var lower_bound = (rooms_size.Y + rooms_size.Height) * 32;
        var left_bound = rooms_size.X * 32;
        var right_bound = (rooms_size.X + rooms_size.Width) * 32;

        Vector2 p0 = new Vector2(rnd.Next(left_bound,right_bound), rnd.Next(upper_bound,lower_bound));
        while (illegalAreaMap.IsRectangleBlockedFixedSizeCached((int)p0.X,(int)p0.Y, illegalAreaCache)){
            p0 = new Vector2(rnd.Next(left_bound,right_bound), rnd.Next(upper_bound,lower_bound));
            Console.WriteLine("Resampled p0: {0}", p0);
        }
        Console.WriteLine("Poisson Sampling Randomly Selected starting Point p0: {0}", p0);
        
        float cellSize = MathF.Floor(radius / MathF.Sqrt(2));
        int nCellsWidth = (int)Math.Ceiling((RoomX + Width) / cellSize);
        int nCellsHeight = (int)Math.Ceiling((RoomY + Height) / cellSize);


        Vector2[,] grid = new Vector2[nCellsWidth, nCellsHeight];


        for (var i = 0; i < nCellsWidth; i++)
        {
            for (var j = 0; j < nCellsHeight; j++)
            {
                grid[i, j] = Vector2.Zero;
            }
        }
        
        InsertPoint(grid, cellSize, p0);
        points.Add(p0);
        active.Add(p0);

        while (active.Count > 0)
        {
            var randomIndex = rnd.Next(active.Count);
            var p = active[randomIndex];

            var found = false;
            
            for (int tries = 0; tries < k; tries++)
            {
                var theta = rnd.Next(360);
                var newRadius = radius + (float)rnd.NextDouble() * radius;

                var pNewX = p.X + newRadius * MathF.Cos(ToRadians(theta));
                var pNewY = p.Y + newRadius * MathF.Sin(ToRadians(theta));

                var newPoint = new Vector2(pNewX, pNewY);

                if (!IsValidPoint(grid, cellSize, nCellsWidth, nCellsHeight, newPoint, radius, illegalAreaCache))
                {
                    continue;
                }
                
                points.Add(newPoint);

                InsertPoint(grid, cellSize, newPoint);
                active.Add(newPoint);
                found = true;
                break;
            }

            if (!found)
            {
                active.RemoveAt(randomIndex);
            }
        }
        
        return points;
        
    }
    /// <summary>
    /// Poisson sampling algorithm, but returns the points shuffled.
    /// </summary>
    /// <param name="radius">User defined distance between all points.</param>
    /// <param name="k">Number of tries before dropping the point.</param>
    /// <returns></returns>
    public static List<Vector2> PoissonDiskSamplingShuffled(float radius, int k) {
        var list = PoissonDiskSampling(radius, k);
        ShuffleList(list);
        return list;
    }

    public static List<Vector2> PoissonDiskSamplingShuffledUntilMinimum(float radius, int k, int minimum) {
        var list = PoissonDiskSampling(radius, k);
        for (int i = 0; i < 10; i++) {
            if (list.Count < minimum) {
                list = PoissonDiskSampling(radius, k);
            }
        }

        if (list.Count < minimum) {
            Console.WriteLine("Could not Generate {0} Points in {1} Attempts in Poisson Algorithm, returned {2} Elements", minimum, 10, list.Count);
        }

        return list;
    }

    private static void ShuffleList<T>(List<T> list)
    {
        Random rng = new Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

}