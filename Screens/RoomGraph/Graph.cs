using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace TheDarkKnight.Screens.RoomGraph;

public enum Connection
{
    Top,
    Left,
    Right,
    Bottom,
    None,
}

public class RoomGraph
{
    public bool debug = false;

    public List<(int, int)> allRooms = [];
    public List<((int, int), (int, int))> edges = [];
    public List<(int, int)> finalRooms = [];
    private HashSet<(int, int)> _visitedRooms;
    

    [JsonConstructor]
    public RoomGraph()
    {
    }

    public RoomGraph(int height, int width)
    {
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                allRooms.Add((x, y));

                if (x < width - 1)
                {
                    edges.Add(((x, y), (x + 1, y)));
                }

                if (y < height - 1)
                {
                    edges.Add(((x, y), (x, y + 1)));
                }
            }

        }

        generateKruskal();
        finalRooms = findFinalRooms();
    }

    public List<((int, int), (int, int))> GetAllEdgesFromRoom((int, int) roomLocation)
    {
        List<((int, int), (int, int))> result = [];

        foreach (var edge in edges)
        {
            if (edge.Item1 == roomLocation)
            {
                result.Add(edge);
            }
            else if (edge.Item2 == roomLocation)
            {
                result.Add((edge.Item2, edge.Item1));
            }
        }

        return result;
    }

    private void generateKruskal()
    {
        Random rng = new Random();

        // all forests to build into the minimum spanning tree
        List<HashSet<(int, int)>> trees = [];
        Dictionary<(int, int), int> roomToTree = [];

        var shuffled_edges = edges.OrderBy(_ => rng.Next()).ToList();
        List<((int, int), (int, int))> resultingMazeEdges = [];

        // build the single room forests
        foreach (var room in allRooms)
        {
            trees.Add([room]);
            roomToTree.Add(room, trees.Count - 1);
        }

        // combine into forest
        foreach (var edge in shuffled_edges)
        {
            if (debug)
            {
                Console.WriteLine("Trees:");
                foreach (var tree in trees)
                {
                    foreach (var roomInTree in tree.ToList())
                    {
                        Console.Write(roomInTree);
                        Console.Write(value: ",");
                    }

                    if (tree.Count != 0)
                    {
                        Console.Write("\n");
                    }
                }
            }

            var startingRoom = edge.Item1;
            var startingRoomTreeIndex = roomToTree[startingRoom];
            var end_room = edge.Item2;
            var endRoomTreeIndex = roomToTree[end_room];

            if (startingRoomTreeIndex == endRoomTreeIndex)
            {
                // do nothing, already in the same tree
            }
            else
            {
                if (debug)
                {
                    Console.WriteLine("Added Edge: {0}", edge);
                }

                trees[startingRoomTreeIndex].UnionWith(trees[roomToTree[end_room]]);
                trees[roomToTree[end_room]] = [];

                // Set the new tree index for all rooms in the tree 
                foreach (var roomInMergedTree in trees[startingRoomTreeIndex])
                {
                    roomToTree[key: roomInMergedTree] = startingRoomTreeIndex;
                }

                resultingMazeEdges.Add(edge);
            }
        }

        edges = resultingMazeEdges;
    }

    public List<(int, int)> findFinalRooms()
    {
        // all rooms which have maximal distance can be final rooms
        Dictionary<(int, int), int> roomDistances = [];
        roomDistances.Add((0, 0), 0);
        HashSet<(int, int)> completed = new HashSet<(int, int)>();
        PriorityQueue<(int, int), int> dijkstra = new PriorityQueue<(int, int), int>();
        dijkstra.Enqueue((0, 0), 0);

        while (dijkstra.Count > 0)
        {
            (int, int) current = dijkstra.Dequeue();
            List<(int, int)> connectedRooms = GetAllEdgesFromRoom(current).Select(edge => edge.Item2).ToList();
            foreach (var connectedRoom in connectedRooms)
            {
                if (completed.Contains(connectedRoom)) continue;

                if (roomDistances.ContainsKey(connectedRoom) &&
                    roomDistances[connectedRoom] < roomDistances[current] + 1)
                {
                    roomDistances[connectedRoom] = roomDistances[current] + 1;
                    dijkstra.Enqueue(connectedRoom, roomDistances[current] + 1);
                }
                else if (!roomDistances.ContainsKey(connectedRoom))
                {
                    roomDistances.Add(connectedRoom, roomDistances[current] + 1);
                    dijkstra.Enqueue(connectedRoom, roomDistances[current] + 1);
                }
            }

            completed.Add(current);
        }

        int maxDistance = roomDistances.Max(room => room.Value);
        List<(int, int)> finalRooms = new List<(int, int)>();

        foreach (var room in roomDistances)
        {
            if (room.Value == maxDistance)
            {
                finalRooms.Add(room.Key);
            }
        }

        return finalRooms;
    }

    public void Draw((int, int) currentRoom, SpriteBatch spriteBatch, Vector2 screenSize, Texture2D miniMapTexture)
    {
        // const int offset = 550;
        var offsetX = (int)(screenSize.X*0.3f);
        var offsetY = (int)(screenSize.Y*0.38f);
        var roomSize = (int)(screenSize.X / 24f);
        var roomDistanceX = (int)(screenSize.X / 38f);
        var roomDistanceY = (int)(screenSize.X / 80f);
        var thickness = screenSize.Y / 160;

        //var coverSize = roomSize + 4; // Schwarzes Viereck etwas größer

        var debugTexture = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
        debugTexture.SetData(new[] { Color.White });

        // Zeichne alle Räume und Kanten basierend auf Besuchsstatus
        foreach (var room in allRooms)
        {
            var roomRect = new Rectangle(
                offsetX + room.Item1 * (roomSize + roomDistanceX),
                offsetY + room.Item2 * (roomSize + roomDistanceY),
                roomSize,
                roomSize
            );

            // Zeichne HotPink nur wenn Raum besucht
            if (_visitedRooms != null && _visitedRooms.Contains(room))
            {
                spriteBatch.Draw(debugTexture, roomRect, Color.BurlyWood);
            }
            else
            {
                // Schwarze Überdeckung für unbesuchte Räume
                var coverRect = new Rectangle(roomRect.X - 2, roomRect.Y - 2, roomSize, roomSize);
                spriteBatch.Draw(debugTexture, coverRect, Color.Sienna);
            }
        }
        
        // Zeichne alle Kanten des AKTUELLEN RAUMS, auch wenn Nachbarn unbesucht sind
        var currentRoomEdges = GetAllEdgesFromRoom(currentRoom);
        foreach (var edge in currentRoomEdges)
        {
            var start = new Vector2(
                offsetX + edge.Item1.Item1 * (roomSize + roomDistanceX) + roomSize / 2,
                offsetY + edge.Item1.Item2 * (roomSize + roomDistanceY) + roomSize / 2
            );
            var end = new Vector2(
                offsetX + edge.Item2.Item1 * (roomSize + roomDistanceX) + roomSize / 2,
                offsetY + edge.Item2.Item2 * (roomSize + roomDistanceY) + roomSize / 2
            );
            DrawLine(debugTexture, start, end, Color.Peru, thickness);
        }
        
        foreach (var edge in edges)
        {
            if (_visitedRooms != null && 
                _visitedRooms.Contains(edge.Item1) && 
                _visitedRooms.Contains(edge.Item2))
            {
                var start = new Vector2(
                    offsetX + edge.Item1.Item1 * (roomSize + roomDistanceX) + roomSize / 2,
                    offsetY + edge.Item1.Item2 * (roomSize + roomDistanceY) + roomSize / 2
                );
                var end = new Vector2(
                    offsetX + edge.Item2.Item1 * (roomSize + roomDistanceX) + roomSize / 2,
                    offsetY + edge.Item2.Item2 * (roomSize + roomDistanceY) + roomSize / 2
                );
                DrawLine(debugTexture, start, end, Color.BurlyWood, 10.0f);
            }
        }

        // Zeichne aktuellen Raum (blau) und Finalräume (rot)
        foreach (var finalRoom in finalRooms)
        {
            if (_visitedRooms.Contains(finalRoom))
            {
                var finalRect = new Rectangle(
                    offsetX + finalRoom.Item1 * (roomSize + roomDistanceX),
                    offsetY + finalRoom.Item2 * (roomSize + roomDistanceY),
                    roomSize,
                    roomSize
                );
                spriteBatch.Draw(debugTexture, finalRect, Color.LightCoral);
            }
        }
        
        var currentRect = new Rectangle(
            offsetX + currentRoom.Item1 * (roomSize + roomDistanceX),
            offsetY + currentRoom.Item2 * (roomSize + roomDistanceY),
            roomSize,
            roomSize
        );

        // Schwarze Umrandung (etwas größer)
        var borderSize = 4; // Dicke der Umrandung
        var borderRect = new Rectangle(
            currentRect.X - borderSize / 2,
            currentRect.Y - borderSize / 2,
            currentRect.Width + borderSize,
            currentRect.Height + borderSize
        );
        spriteBatch.Draw(debugTexture, borderRect, Color.Red);
        spriteBatch.Draw(debugTexture, currentRect, Color.BurlyWood);
    }

    private void DrawLine(Texture2D debugTexture, Vector2 start, Vector2 end, Color color, float thickness)
    {
        Vector2 direction = end - start;
        float length = direction.Length();
        direction.Normalize();

        // Calculate the angle of the line
        float angle = (float)Math.Atan2(direction.Y, direction.X);

        // Draw the line as a rectangle
        GameGlobals._spriteBatch.Draw(debugTexture, start, null, color, angle, Vector2.Zero,
            new Vector2(length, thickness), SpriteEffects.None, 0);
    }

    public void SetVisitedRooms(HashSet<(int, int)> visitedRooms)
    {
        _visitedRooms = visitedRooms;
    }
}