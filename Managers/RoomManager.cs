using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using TheDarkKnight.Data;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Screens;
using TheDarkKnight.Screens.RoomGraph;

namespace TheDarkKnight.Managers;

internal static class RoomSize
{
    public static Point Size = new (3, 3);
}
public class RoomManager{
    public event EventHandler<(int,int)> OnRoomEnterEvent;
    public event EventHandler<(int, int)> OnRoomExitEvent;
    // called whenever we enter a new room, we haven't seen before
    public event EventHandler<(int, int)> OnFreshRoomEnterEvent;

    private RoomGraph _roomGraph;

    // whether we are in a corridor or in a room
    public Location location;
    public (int, int) roomLocation;
    private ((int, int), (int, int)) corridorLocation;
    private Connection currentConnectionDirection = Connection.None;

    public BreakableWallRoom BreakableWallRoom;
    public RoomObject TechDemo;
    private RoomObject currentRoom;
    private Dictionary<(int,int), RoomObject> loadedRooms = [];
    private CorridorObject corridorVertical;
    private CorridorObject corridorHorizontal;

    // All already visited rooms
    private HashSet<(int,int)> allVisitedRooms = [];
    private HashSet<((int,int), (int,int))> allVisitedCorridors = [];
    // treat each Room to have a separate breakable Wall Room
    private HashSet<(int,int)> visitedBreakableWallRooms = [];
    
    // Whether we are in this room for the first time.
    private bool _areWeInFreshLocation = false;
    
    // Values for teleportation when entering a Room or Corridor
    private readonly Dictionary<(MapDesign, Connection), Vector2> spawnPositions = new Dictionary<(MapDesign, Connection), Vector2>{
        // Dead Ends
        {(MapDesign.DeadEndLeft, Connection.Left), new Vector2(100, 1100)},
        {(MapDesign.DeadEndRight, Connection.Right), new Vector2(2575, 1200)},
        {(MapDesign.DeadEndBottom, Connection.Bottom), new Vector2(1325, 1650)},
        {(MapDesign.DeadEndTop, Connection.Top), new Vector2(1350, 625)},
    
        // L Shapes
        {(MapDesign.LShapeRightBottom, Connection.Bottom), new Vector2(360, 1615)},
        {(MapDesign.LShapeRightBottom, Connection.Right), new Vector2(2525, 575)},
        {(MapDesign.LShapeLeftBottom, Connection.Left), new Vector2(100, 575)},
        {(MapDesign.LShapeLeftBottom, Connection.Bottom), new Vector2(2525, 1650)},
        {(MapDesign.LShapeLeftTop, Connection.Top), new Vector2(1975, 600)},
        {(MapDesign.LShapeLeftTop, Connection.Left), new Vector2(100, 1100)},
        {(MapDesign.LShapeRightTop, Connection.Top), new Vector2(100, 600)},
        {(MapDesign.LShapeRightTop, Connection.Right), new Vector2(2575, 1575)},


        // I Shapes
        {(MapDesign.IShapeHorizontal, Connection.Right), new Vector2(2575, 1100)},
        {(MapDesign.IShapeHorizontal, Connection.Left), new Vector2(110, 1100)},
        {(MapDesign.IShapeVertical, Connection.Bottom), new Vector2(315, 1650)},
        {(MapDesign.IShapeVertical, Connection.Top), new Vector2(2275, 625)},

        // T Shapes
        {(MapDesign.TShapeBottom, Connection.Right), new Vector2(2575, 666)},
        {(MapDesign.TShapeBottom, Connection.Left), new Vector2(140, 666)},
        {(MapDesign.TShapeBottom, Connection.Bottom), new Vector2(1375, 1650)},
        {(MapDesign.TShapeLeft, Connection.Left), new Vector2(110, 1100)},
        {(MapDesign.TShapeLeft, Connection.Bottom), new Vector2(1375, 1650)},
        {(MapDesign.TShapeLeft, Connection.Top), new Vector2(2075, 625)},
        {(MapDesign.TShapeRight, Connection.Right), new Vector2(2575, 1100)},
        {(MapDesign.TShapeRight, Connection.Bottom), new Vector2(1375, 1650)},
        {(MapDesign.TShapeRight, Connection.Top), new Vector2(1700, 625)},
        {(MapDesign.TShapeTop, Connection.Top), new Vector2(925, 625)},
        {(MapDesign.TShapeTop, Connection.Left), new Vector2(100, 1600)},
        {(MapDesign.TShapeTop, Connection.Right), new Vector2(2575, 875)},

        // Cross Shape
        {(MapDesign.Cross, Connection.Right), new Vector2(2575, 1100)},
        {(MapDesign.Cross, Connection.Left), new Vector2(110, 1100)},
        {(MapDesign.Cross, Connection.Bottom), new Vector2(1350, 1650)},
        {(MapDesign.Cross, Connection.Top), new Vector2(1375, 625)}
    };

    // Values for Teleportation in the Corridor
    private Dictionary<(CorridorDesign, Connection), Vector2> corridorSpawnPositions = new Dictionary<(CorridorDesign, Connection), Vector2>{
        {(CorridorDesign.Horizontal, Connection.Left), new Vector2(120, 750)},
        {(CorridorDesign.Horizontal, Connection.Right), new Vector2(1250, 750)},
        {(CorridorDesign.Vertical, Connection.Top), new Vector2(390, 475)},
        {(CorridorDesign.Vertical, Connection.Bottom), new Vector2(390, 1300)},
    };

    public RoomManager(int width, int height) {
        _roomGraph = new RoomGraph(height, width);
        location = Location.Room;
        roomLocation = (0,0);
        currentRoom = GetOrLoadRoom((0, 0));
        TechDemo = new RoomObject(MapDesign.TechDemo);
        BreakableWallRoom = new BreakableWallRoom();

        GameGlobals.roomManager = this;
        AddDebugCommand();
    }

    public RoomManager(ManagerData managerSaveData) {
        _roomGraph = managerSaveData.roomManagerGraph;
        location = managerSaveData.location;
        roomLocation = managerSaveData.roomLocation;
        corridorLocation = managerSaveData.corridorLocation;
        currentConnectionDirection = managerSaveData.currentConnectionDirection;
        allVisitedRooms = managerSaveData.allVisitedRooms;
        allVisitedCorridors = managerSaveData.allVisitedCorridors;
        visitedBreakableWallRooms = managerSaveData.visitedBreakableWallRooms;

        currentRoom = GetOrLoadRoom(roomLocation);
        TechDemo = new RoomObject(MapDesign.TechDemo);
        BreakableWallRoom = new BreakableWallRoom();

        GameGlobals.roomManager = this;

        LoadCurrentLocation();
        AddDebugCommand();
    }

    private void AddDebugCommand()
    {
        GameGlobals._debugConsole.Add("finalroom", "teleports the player to the final room", () =>
        {
            this.OnRoomExit();
            this.roomLocation = this._roomGraph.finalRooms[0];
            this.corridorLocation = this._roomGraph.GetAllEdgesFromRoom(this.roomLocation)[0];
            foreach (var edge in this._roomGraph.GetAllEdgesFromRoom(this.roomLocation))
            {
                Console.WriteLine($"edge connected to final room: {edge}");
            }
            if (this.corridorLocation.Item1 == this.roomLocation)
            {
                this.corridorLocation = (this.corridorLocation.Item2, this.corridorLocation.Item1);
            }

            Console.WriteLine($"final Room: {this.roomLocation}");
            Console.WriteLine($"corridor Location: {this.corridorLocation}");
            if (this.corridorLocation.Item1.Item1 == this.roomLocation.Item1)
            {
                // Same x
                this.currentConnectionDirection = this.corridorLocation.Item1.Item2 == this.roomLocation.Item2 - 1 ? Connection.Bottom : Connection.Top;
            }
            else
            {
                // different x
                this.currentConnectionDirection = this.corridorLocation.Item1.Item1 == this.roomLocation.Item1 - 1 ? Connection.Right : Connection.Left;
            }

            currentRoom = GetOrLoadRoom(roomLocation);
            this.OnRoomEnter();
        });
    }

    public void EnterFirstRoom()
    {
        OnRoomEnter();
    }

    public RoomObject GetCurrentRoomObject() {
        if (GameGlobals._gameType == GameType.TechDemo)
        {
            return TechDemo;
        } 
        else 
        {
            return currentRoom;
        }
    }

    public CorridorObject GetCurrentCorridor() {
        if (currentConnectionDirection == Connection.Top || currentConnectionDirection == Connection.Bottom) {
            return GetOrLoadCorridor(CorridorDesign.Vertical);
        } else {
            return GetOrLoadCorridor(CorridorDesign.Horizontal);
        }
    }

    public Location GetCurrentLocation() {
        return location;
    }

    public bool AreWeInFinalRoom()
    {
        return _roomGraph.finalRooms.Contains(roomLocation);
    }

    public int GetRoomCounter()
    {
        return allVisitedRooms.Count;
    }
    
    public void SaveCurrentLocation() {
        if (location == Location.Room) {
            SaveRoom();
        } else if (location == Location.Corridor){
            SaveCorridor();
        } else {
            SaveBreakableWall();
        }
    }

    public void LoadCurrentLocation() {
        if (location == Location.Room) {
            LoadOrSpawnRoom();
        } else if (location == Location.Corridor){
            LoadOrSpawnCorridor();
        } else {
            LoadOrSpawnBreakableWall();
        }
    }
    
    public void OnRoomEnter() {
        LoadOrSpawnRoom();
        GameObjectsSpawnerManager.UpdateRoomData();
        
        // Move the Player, Ally and Pet to reasonable Position
        var spawnPosition = currentConnectionDirection == Connection.None ? GetCurrentRoomObject().SpawnPosition: spawnPositions[(GameGlobals.roomManager.GetCurrentRoomObject().Design,ReverseConnectionDirection(currentConnectionDirection))];
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position = spawnPosition;
        var rotationVector = new Vector2(50, 0);
        rotationVector.Rotate((float)Random.Shared.NextDouble() * 2 * (float)Math.PI);
        var spawnPointAlly = spawnPosition + rotationVector;
        rotationVector.Rotate((float)Random.Shared.NextDouble() * (float)Math.PI + (float)Math.PI);
        var spawnPointPet = spawnPosition + rotationVector;
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)._position = spawnPointAlly;
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)._position = spawnPointPet;
        
        // Spawn some Environmental Objects, if it is a new/uncleared room:
        // Also only activate the Dark Knight in new locations.
        if (_areWeInFreshLocation){
            // Move and Activate the Dark Knight and its spells
            if (GameGlobals._darkKnightObjectId != 0) {
                var darkknight = (DarkKnightEnemy)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._darkKnightObjectId);
                int randomIndex = new Random().Next(0, GetCurrentRoomObject().DarkKnightPositions.Count);
                darkknight._position = GetCurrentRoomObject().DarkKnightPositions[randomIndex];
                darkknight._isActive = true;
                foreach ((_, var spellId) in darkknight.Spells)
                {
                    var spell = GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    spell._isActive = true;
                }
            }

            
            GameObjectsSpawnerManager.SpawnStationaryObjectsRandom(10);
            // GameObjectsSpawnerManager.SpawnRandomEnemies(200.0f, 4);
            var breakableWall = new BreakableWall(2); // 100% chance
            GameGlobals._gameObjectManager.AddGameObject(breakableWall);
            OnFreshRoomEnterEvent?.Invoke(this, roomLocation);
        }

        OnRoomEnterEvent?.Invoke(this, roomLocation);
    }

    public void OnRoomExit()
    {
        GameGlobals._game.SaveGame();
        GameGlobals._gameObjectManager.RemoveAllFromRoom();

        // Disable the Darkknight and its spells
        var darkknight = (DarkKnightEnemy)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._darkKnightObjectId);
        darkknight._isActive = false;
        foreach ((_, var spellId) in darkknight.Spells)
        {
            var spell = GameGlobals._gameObjectManager.GetGameObjectById(spellId);
            spell._isActive = false;
        }

        OnRoomExitEvent?.Invoke(this, roomLocation);
    }

    private void LoadOrSpawnRoom() {
        // Load the Objects of the Room if they exits
        Console.WriteLine($"LoadOrSpawnRoom: {roomLocation}");
        var roomName = $"room-{roomLocation.Item1}-{roomLocation.Item2}.json";
        if (!allVisitedRooms.Contains(roomLocation)){
            Console.WriteLine("Room not visited yet, spawning new Objects...");
            allVisitedRooms.Add(roomLocation);
            _areWeInFreshLocation = true;
        } else {
            var roomSaveData = FileManager.ReadAndDeserialize<RoomSaveData>(Path.Combine(Paths.SavesFolder, roomName));
            GetCurrentRoomObject().CurrentRoomState = roomSaveData.roomState;
            GameGlobals._gameObjectManager.ImportGameObjects(roomSaveData.gameObjects);
            _areWeInFreshLocation = false;
        }
    }
    
    private void SaveRoom() {
        // Save all the Objects, which belong to the room
        Console.WriteLine($"SaveRoom: {roomLocation}");
        var roomName = $"room-{roomLocation.Item1}-{roomLocation.Item2}.json";
        var roomSaveData = new RoomSaveData {
            roomState = GetCurrentRoomObject().CurrentRoomState,
            gameObjects = GameGlobals._gameObjectManager.GetAllNonCoreObjects(),
        };
        FileManager.WriteAndSerialize<RoomSaveData>(Path.Combine(Paths.SavesFolder, roomName), roomSaveData);
    }

    public void OnBreakableWallEnter() {
        Console.WriteLine($"OnBreakableWallEnter");
        GameObjectsSpawnerManager.UpdateRoomData();
        LoadOrSpawnBreakableWall();
        
        // Move the Player, Ally and Pet
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position = new Vector2(200, 200);
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)._position = new Vector2(100, 100);
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)._position = new Vector2(200, 400);

        
        // Only Spawn when we first enter the Breakable wall in question
        if (_areWeInFreshLocation)
        {
            // Spawn Breakable Wall Stuff:
            for (int i = 0; i < 10; i ++)  {
                var coinItem = ItemSpawner.CreateGold(new Vector2(300 + i * 10, 100));
                GameGlobals._gameObjectManager.AddGameObject(coinItem);
            }

            for (int i = 0; i < 3; i += 1)
            {
                
                var chestRight = new Chest();
                chestRight.SetGameObjectInitialPosition(new Vector2(0, 50 + i * 300));
                GameGlobals._gameObjectManager.AddGameObject(chestRight);
                
                var chestLeft = new Chest();
                chestLeft.SetGameObjectInitialPosition(new Vector2(700, 50 + i * 300));
                GameGlobals._gameObjectManager.AddGameObject(chestLeft);
            }
        }
    }
    public void OnBreakableWallExit() {
        Console.WriteLine($"OnBreakableWallExit");

        GameGlobals._game.SaveGame();
        GameGlobals._gameObjectManager.RemoveAllFromRoom();
        // Only Change the Location to Room, once we saved.
        LoadOrSpawnRoom();
        GameGlobals.roomManager.location = Location.Room;
        GameObjectsSpawnerManager.UpdateRoomData();
        
        // Move the Player to where we Spawned
        BreakableWallData.IsEntered = false;
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position = BreakableWallData.SpawnPoint;
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)._position = BreakableWallData.SpawnPoint;
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)._position = BreakableWallData.SpawnPoint;

        // Move and Activate the Dark Knight and its spells
        if (GameGlobals._darkKnightObjectId != 0 && GetCurrentRoomObject().CurrentRoomState == RoomState.RoomIsNotCleared) {
            var darkknight = (DarkKnightEnemy)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._darkKnightObjectId);
            int randomIndex = new Random().Next(0, GetCurrentRoomObject().DarkKnightPositions.Count);
            darkknight._position = GetCurrentRoomObject().DarkKnightPositions[randomIndex];
            darkknight._isActive = true;
            foreach ((_, var spellId) in darkknight.Spells)
            {
                var spell = GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                spell._isActive = true;
            }
        }
    }

    private void LoadOrSpawnBreakableWall() {
        Console.WriteLine($"LoadOrSpawnBreakableWall");
        var fileName = $"breakableWall-{roomLocation.Item1}-{roomLocation.Item2}.json";
        if (!visitedBreakableWallRooms.Add(roomLocation)){
            var breakableWallData = FileManager.ReadAndDeserialize<RoomSaveData>(Path.Combine(Paths.SavesFolder, fileName));
            GameGlobals._gameObjectManager.ImportGameObjects(breakableWallData.gameObjects);
            _areWeInFreshLocation = false;
        } else {
            _areWeInFreshLocation = true;
        }
    }
    private void SaveBreakableWall() {
        Console.WriteLine($"SaveBreakableWall");
        var fileName = $"breakableWall-{roomLocation.Item1}-{roomLocation.Item2}.json";
        var breakableWallData = new RoomSaveData {
            roomState = GetCurrentRoomObject().CurrentRoomState,
            gameObjects = GameGlobals._gameObjectManager.GetAllNonCoreObjects(),
        };
        FileManager.WriteAndSerialize<RoomSaveData>(Path.Combine(Paths.SavesFolder, fileName), breakableWallData);
    }

    public void OnCorridorEnter() {
        LoadOrSpawnCorridor();
        
        // Teleport Player, Ally and Pet to Corridor Spawn Point
        var corridorSpawnPoint = corridorSpawnPositions[(GameGlobals.roomManager.GetCurrentCorridor().Design, GameGlobals.roomManager.ReverseConnectionDirection(currentConnectionDirection))];
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position = corridorSpawnPoint;
        var rotationVector = new Vector2(50, 0);
        rotationVector.Rotate((float)Random.Shared.NextDouble() * 2 * (float)Math.PI);
        var spawnPointAlly = corridorSpawnPoint + rotationVector;
        rotationVector.Rotate((float)Random.Shared.NextDouble() * (float)Math.PI + (float)Math.PI);
        var spawnPointPet = corridorSpawnPoint + rotationVector;
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)._position = spawnPointAlly;
        GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)._position = spawnPointPet;

        
    
        // Only add the Merchant the first time we enter a Corridor.
        if (_areWeInFreshLocation)
        {
            GameGlobals.roomManager.GetCurrentCorridor().AddMerchant(MerchantData.SpawnPosition);
        }
    }
    public void OnCorridorExit() {
        GameGlobals._game.SaveGame();
        GameGlobals._gameObjectManager.RemoveAllFromRoom();
    }

    public void LoadOrSpawnCorridor() {
        Console.WriteLine($"LoadOrSpawnCorridor: {corridorLocation}");
        var corridorName = $"corridor-{corridorLocation.Item1}-{corridorLocation.Item2}.json";
        if (!allVisitedCorridors.Add(corridorLocation)){
            Console.WriteLine("Already visited!");
            var corridorSaveData = FileManager.ReadAndDeserialize<RoomSaveData>(Path.Combine(Paths.SavesFolder, corridorName));
            GameGlobals._gameObjectManager.ImportGameObjects(corridorSaveData.gameObjects);
            _areWeInFreshLocation = false;
        } else {
            _areWeInFreshLocation = true;
        }
    }
    private void SaveCorridor() {
        Console.WriteLine($"SaveCorridor: {corridorLocation}");
        var corridorName = $"corridor-{corridorLocation.Item1}-{corridorLocation.Item2}.json";
        var corridorSaveData = new RoomSaveData {
            roomState = GetCurrentRoomObject().CurrentRoomState,
            gameObjects = GameGlobals._gameObjectManager.GetAllNonCoreObjects(),
        };
        FileManager.WriteAndSerialize<RoomSaveData>(Path.Combine(Paths.SavesFolder, corridorName), corridorSaveData);
    }

    public void UpdateRoomLocation(Connection connectionDirection) {
        if (location == Location.Room) {
            // Only Change Location if we have a Key
            if (((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                .PlayerInventory.ContainsSpecific(ItemSubType.Key) ||
                allVisitedCorridors.Contains((roomLocation, (roomLocation.Item1 - 1, roomLocation.Item2)))  ||
                allVisitedCorridors.Contains((roomLocation, (roomLocation.Item1 + 1, roomLocation.Item2)))  ||
                allVisitedCorridors.Contains((roomLocation, (roomLocation.Item1, roomLocation.Item2 - 1)))  ||
                allVisitedCorridors.Contains((roomLocation, (roomLocation.Item1, roomLocation.Item2 + 1)))  ||
                allVisitedCorridors.Contains(((roomLocation.Item1 - 1, roomLocation.Item2), roomLocation))  ||
                allVisitedCorridors.Contains(((roomLocation.Item1 + 1, roomLocation.Item2), roomLocation))  ||
                allVisitedCorridors.Contains(((roomLocation.Item1, roomLocation.Item2 - 1), roomLocation))  ||
                allVisitedCorridors.Contains(((roomLocation.Item1, roomLocation.Item2 + 1), roomLocation)))
            {
                OnRoomExit();
                location = Location.Corridor;
                currentConnectionDirection = connectionDirection;
                switch (connectionDirection) {
                    case Connection.Left:
                        corridorLocation = (roomLocation, (roomLocation.Item1 - 1, roomLocation.Item2));
                        break;
                    case Connection.Right:
                        corridorLocation = (roomLocation, (roomLocation.Item1 + 1, roomLocation.Item2));
                        break;

                    case Connection.Top:
                        corridorLocation = (roomLocation, (roomLocation.Item1, roomLocation.Item2 - 1));
                        break;

                    case Connection.Bottom:
                        corridorLocation = (roomLocation, (roomLocation.Item1, roomLocation.Item2 + 1));
                        break;
                }
                OnCorridorEnter();
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                    .PlayerInventory.RemoveFromInventoryTotalByType(ItemSubType.Key);
            }
            
        } else {
            OnCorridorExit();
            location = Location.Room;
            var corridorDesign = GetCurrentCorridor().Design;
            if (connectionDirection == currentConnectionDirection){
                // Go To Next Room
                Console.WriteLine($"Moving to Next Room: {corridorLocation}");
                roomLocation = roomLocation = corridorLocation.Item2;
            } else {
                roomLocation = corridorLocation.Item1;
                currentConnectionDirection = ReverseConnectionDirection(currentConnectionDirection);
                Console.WriteLine($"Moving to Previous Room: {corridorLocation}");
            }
            currentRoom = GetOrLoadRoom(roomLocation);
            OnRoomEnter();
        }
    }

    public Connection DetermineConnectionDirection((int, int) tileMapLocation) {
        var height = currentRoom.RoomSize.Height;
        var width = currentRoom.RoomSize.Width;
        // Adjust for Position in Room
        var x = tileMapLocation.Item2 - currentRoom.RoomSize.X;
        var y = tileMapLocation.Item1 - currentRoom.RoomSize.Y;

        // Extra Handling for L shapes, as they are weirdly formed
        if (currentRoom.Design == MapDesign.LShapeLeftTop) {
            if (x < width / 4) {
                return Connection.Left;
            } else {
                return Connection.Top;
            }
        }
        if (currentRoom.Design == MapDesign.LShapeLeftBottom) {
            if (x < width / 4) {
                return Connection.Left;
            } else {
                return Connection.Bottom;
            }
        }
        if (currentRoom.Design == MapDesign.LShapeRightTop) {
            if (x > 3 * width / 4) {
                return Connection.Right;
            } else {
                return Connection.Top;
            }
        }
        if (currentRoom.Design == MapDesign.LShapeRightBottom) {
            if (x > 3 * width / 4) {
                return Connection.Right;
            } else {
                return Connection.Bottom;
            }
        }

        // Extra handling for IShapeVertical
        if (currentRoom.Design == MapDesign.IShapeVertical) {
            if (y < height / 4) {
                return Connection.Top;
            } else {
                return Connection.Bottom;
            }
        }

        if (x < width / 4) {
            return Connection.Left;
        } else if (x > 3 * width / 4) {
            return Connection.Right;
        } else if (y < height / 4) {
            return Connection.Top;
        } else if (y > 3 * height / 4) {
            return Connection.Bottom;
        } else {
            return Connection.None;
        }
    }

    private RoomObject GetOrLoadRoom((int, int) roomLocation){
        if (!loadedRooms.ContainsKey(roomLocation)) {
            loadedRooms.Add(roomLocation,  new RoomObject(DetermineMapFromEdges(roomLocation)));
        }
        return loadedRooms[roomLocation];
    }
    
    private MapDesign DetermineMapFromEdges((int, int) roomLocation) {
        var allEdgesFromThisRoom = _roomGraph.GetAllEdgesFromRoom(roomLocation);
        var neighbouringRooms = allEdgesFromThisRoom.Select(edge => edge.Item2).ToList();
        bool top = neighbouringRooms.Contains((roomLocation.Item1, roomLocation.Item2 - 1));
        bool right = neighbouringRooms.Contains((roomLocation.Item1 + 1, roomLocation.Item2));
        bool bottom = neighbouringRooms.Contains((roomLocation.Item1, roomLocation.Item2 + 1));
        bool left = neighbouringRooms.Contains((roomLocation.Item1 - 1, roomLocation.Item2));

        Dictionary<(bool, bool, bool, bool), MapDesign> lookupTable = new Dictionary<(bool, bool, bool, bool), MapDesign>{
            // Cross (all edges)
            {(true, true, true, true), MapDesign.Cross}, // All edges connected

            // I shapes
            {(true, false, true, false), MapDesign.IShapeVertical},    // Vertical I shape
            {(false, true, false, true), MapDesign.IShapeHorizontal},  // Horizontal I shape

            // L shapes
            {(true, false, false, true), MapDesign.LShapeLeftTop},     // Left top L shape
            {(true, true, false, false), MapDesign.LShapeRightTop},    // Right top L shape
            {(false, true, true, false), MapDesign.LShapeRightBottom}, // Right bottom L shape
            {(false, false, true, true), MapDesign.LShapeLeftBottom},  // Left bottom L shape

            // T shapes
            {(true, false, true, true), MapDesign.TShapeLeft},         // T shape left
            {(true, true, true, false), MapDesign.TShapeRight},        // T shape right
            {(true, true, false, true), MapDesign.TShapeTop},          // T shape top
            {(false, true, true, true), MapDesign.TShapeBottom},       // T shape bottom

            // Dead ends
            {(false, false, false, true), MapDesign.DeadEndLeft},      // Only left edge
            {(false, true, false, false), MapDesign.DeadEndRight},     // Only right edge
            {(true, false, false, false), MapDesign.DeadEndTop},       // Only top edge
            {(false, false, true, false), MapDesign.DeadEndBottom},    // Only bottom edge
        };

        return lookupTable[(top, right, bottom, left)];
    }

    private CorridorObject GetOrLoadCorridor(CorridorDesign corridorDesign) {
        // Load the Corridors if they don't exist (shorthand syntax)
        corridorVertical ??= new CorridorObject(CorridorDesign.Vertical);
        corridorHorizontal ??= new CorridorObject(CorridorDesign.Horizontal);

        if (corridorDesign == CorridorDesign.Horizontal) return corridorHorizontal;
        else return corridorVertical;
    }
    
    public RoomGraph GetRoomGraph()
    {
        return _roomGraph;
    }

    public Connection ReverseConnectionDirection(Connection connection) {
        switch (connection) {
            case Connection.Left:
                return Connection.Right;
            case Connection.Right:
                return Connection.Left;
            case Connection.Top:
                return Connection.Bottom;
            case Connection.Bottom:
                return Connection.Top;
            case Connection.None:
                return Connection.None;
        }
        return Connection.None;
    }

    public void PopulateManagerSaveData(ManagerData managerSaveData){
        managerSaveData.roomManagerGraph = _roomGraph;
        managerSaveData.location = location;
        managerSaveData.roomLocation = roomLocation;
        managerSaveData.corridorLocation = corridorLocation;
        managerSaveData.currentConnectionDirection = currentConnectionDirection;
        managerSaveData.allVisitedRooms = allVisitedRooms;
        managerSaveData.allVisitedCorridors = allVisitedCorridors;
        managerSaveData.visitedBreakableWallRooms = visitedBreakableWallRooms;
    }
    
    public HashSet<(int, int)> GetAllVisitedRooms()
    {
        return allVisitedRooms;
    }
}