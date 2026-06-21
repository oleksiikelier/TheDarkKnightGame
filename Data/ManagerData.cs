using System.Collections.Generic;
using TheDarkKnight.Screens;
using TheDarkKnight.Screens.RoomGraph;

namespace TheDarkKnight.Data;

/// <summary>
/// Class which gets used for Loading the State of all Managers for an Existing Game
/// </summary>
public class ManagerData
{
    public GameType gameType;
    // Data for GameObjectManager
    public int gameObjectManagerId;

    // Data for RoomManager
    public Location location;
    public (int, int) roomLocation;
    public ((int, int), (int, int)) corridorLocation;
    public Connection currentConnectionDirection = Connection.None;
    public RoomGraph roomManagerGraph;
    public HashSet<(int,int)> allVisitedRooms = [];
    public HashSet<((int,int), (int,int))> allVisitedCorridors = [];
    public HashSet<(int,int)> visitedBreakableWallRooms = [];
}