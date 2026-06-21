using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Game.Enemies;

public class EnemyWave
{
    [JsonInclude]
    private Stack<Vector2> _waveSpawnPoints;
    [JsonInclude]
    private Stack<int> _activeEnemies;

    public int ClearedWaves;
    [JsonInclude]
    private Random _random;

    public int MaxNumberOfWaves = 4;
    private const int DistanceBetweenPortals = 300;
    private const int TriesForPoissonSampling = 150;

    public int NumberOfEnemiesPerPortal;
    
    public EnemyWave()
    {
        _waveSpawnPoints = new Stack<Vector2>();
        _activeEnemies = new Stack<int>();
        ClearedWaves = 0;
        NumberOfEnemiesPerPortal = 1;
        _random = new Random();
        
        GeneratePortalPositions(DistanceBetweenPortals, DarkPortalSpellData.NumberOfPortals, TriesForPoissonSampling);
        
        GameGlobals._debugConsole.Add("ClearRoom", "Sets the Current Room to Cleared", this.OnAllWavesCleared);
    }
    
    /// <summary>
    /// Get spawn point position for the dark portal spell which will spawn the enemy.
    /// </summary>
    /// <returns></returns>
    public Vector2 GetSpawnPosition()
    {
        if (_waveSpawnPoints.Count == 0)
        {
            GeneratePortalPositions(DistanceBetweenPortals, DarkPortalSpellData.NumberOfPortals, TriesForPoissonSampling);
        }
        return _waveSpawnPoints.Pop();
    }

    /// <summary>
    /// Add spawned enemy to the list of active (in current Wave) enemies.
    /// </summary>
    /// <param name="enemyId"></param>
    public void AddEnemyToTheWave(int enemyId)
    {
        _activeEnemies.Push(enemyId);
    }
    
    /// <summary>
    /// Checks if current wave is cleared.
    /// </summary>
    /// <returns></returns>
    public bool IsWaveCleared()
    {
        // Fix Crash, when the enemyId doesn't exist anymore
        if (_activeEnemies.Any(enemyId => GameGlobals._gameObjectManager.ExistsObjectWithId(enemyId) && GameGlobals._gameObjectManager.GetGameObjectById(enemyId)._isActive))
        {
            return false;
        }
        if (ClearedWaves == MaxNumberOfWaves)
        {
            OnAllWavesCleared();
        }
        else
        {
            OnWaveCleared();   
        }

        Console.WriteLine($"Enemy wave # {ClearedWaves} is cleared.");
    
        return true;

    }

    /// <summary>
    /// Generates spawn points for the dark portal spell which will spawn the enemies.
    /// </summary>
    /// <param name="distanceBetweenPortals"></param>
    /// <param name="numberOfPortals"></param>
    /// <param name="tries"></param>
    private void GeneratePortalPositions(int distanceBetweenPortals, int numberOfPortals, int tries)
    {
        var points = PointsManager.PoissonDiskSamplingShuffledUntilMinimum(
            distanceBetweenPortals, 
            tries,
            numberOfPortals
        );
        
        Console.WriteLine("Number of candidate points for the portal location: " + points.Count);
        
        // If Poisson algorithm generated less than 5 points, some portals will share the same location.
        for (var i = 0; i < numberOfPortals; i++)
        {
            _waveSpawnPoints.Push(points[_random.Next(points.Count)]);
        }
        
    }
    
    /// <summary>
    /// Method for handling situation when player cleared single wave in the room.
    /// </summary>
    private void OnWaveCleared()
    {
        ClearedWaves++;
        _activeEnemies.Clear();
        GeneratePortalPositions(DistanceBetweenPortals, DarkPortalSpellData.NumberOfPortals, TriesForPoissonSampling);
    }

    /// <summary>
    /// Method for handling situation when player cleared all waves in the room.
    /// </summary>
    public void OnAllWavesCleared()
    {
        BalanceWaves();
        Console.WriteLine("-------------------------------------------------------------------");
        Console.WriteLine("Max Waves: {0}, Portals: {1}", MaxNumberOfWaves, DarkPortalSpellData.NumberOfPortals);
        Console.WriteLine("-------------------------------------------------------------------");
        ClearedWaves = 0;
        _activeEnemies.Clear();
        _waveSpawnPoints.Clear();
        
        // Set the Room to Cleared
        GameGlobals.roomManager.GetCurrentRoomObject().CurrentRoomState = RoomState.RoomCleared;
        
        // spawn dark knight items
        ((DarkKnightEnemyBehaviorComponent)GameGlobals._gameObjectManager.
            GetGameObjectById(GameGlobals._darkKnightObjectId).
            GetComponentByType(GameObjectComponentType.BreakableWallBehaivorComponent)).SpawnItem();
        
        // Add to the Statistics for clearing Rooms
        GameGlobals._runStatistics.AddRoomCleared();
    }   

    public bool AreAllWavesCleared()
    {
        return ClearedWaves == MaxNumberOfWaves;
    }

    private void BalanceWaves()
    {
        var currentRooms = GameGlobals.roomManager.GetRoomCounter();
        var maximumAmountOfRooms = RoomSize.Size.X * RoomSize.Size.Y;

        if (currentRooms < (int)(maximumAmountOfRooms * (1f / 4f)))
        {
            MaxNumberOfWaves = 3;
            NumberOfEnemiesPerPortal = 1;
        }
        else if (currentRooms < (int)(maximumAmountOfRooms * (1f / 2f)))
        {
            MaxNumberOfWaves = 5;
            NumberOfEnemiesPerPortal = 1;
        }
        else if (currentRooms <= (int)(maximumAmountOfRooms * (3f / 4f)))
        {
            MaxNumberOfWaves = 3;
            NumberOfEnemiesPerPortal = 2;
        }
        else
        {
            MaxNumberOfWaves = 6;
            NumberOfEnemiesPerPortal = 2;
        }
    }
        
}