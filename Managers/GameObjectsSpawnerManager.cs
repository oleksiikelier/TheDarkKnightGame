using System;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Enemies;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using TheDarkKnight.Managers.Pathfinding;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Managers;

public static class GameObjectsSpawnerManager
{
    private static readonly Random RandomOffset = new Random();
    private const string DarkKnightSpawnerCaller = "OnNextAnimationFrame";
    private const string TechDemoSpawnerCaller = "SpawnEnemiesForTechDemo";
    
    private static IllegalAreaMap illegalArea;
    static GameObjectsSpawnerManager() {
        illegalArea = new IllegalAreaMap(32);
        GameGlobals._debugConsole.Add("debugillegal", "Draws debug Info for the IllegalArea", () => illegalArea._drawDebugInfo = !illegalArea._drawDebugInfo);
        GameGlobals._debugConsole.Add("debugupdateillegal", "Updates debug Info for the IllegalArea from GameObjects", () => UpdateRoomData());
        UpdateRoomData();
    }

    /// <summary>
    /// Updates all Internal Information of the current Room, like the illegal Areas. 
    /// </summary>
    public static void UpdateRoomData() {
        // Console.WriteLine("Updating Room Information from current Room with Design: {0}", GameGlobals.roomManager.GetCurrentRoomObject().design);
        PointsManager.UpdateRoomData(illegalArea);
        illegalArea.ResetAndUpdate();
    }
    
    public static void DebugDrawIllegalAreas() {
        illegalArea.DrawDebugInfo();
    }

    /// <summary>
    /// Gives back a random point from a circle with radius "radius".
    /// Also, Random offsets were added in order to make points more sparse.
    /// </summary>
    /// <param name="origin"></param>
    /// <param name="radius"></param>
    /// <returns></returns>
    public static Vector2 GetSpawnPointAroundTheOrigin(Vector2 origin, int radius)
    {
        var angle = RandomOffset.NextDouble() * Math.PI * 2;
        var newRadius = Math.Sqrt(RandomOffset.NextDouble()) * radius;
        var x = (float)(origin.X + newRadius * Math.Cos(angle)) + RandomOffset.Next(-radius, radius);
        var y = (float)(origin.Y + newRadius * Math.Sin(angle)) + RandomOffset.Next(-radius, radius);

        return new Vector2(x, y);
    }

    /// <summary>
    /// This method is responsible for spawning enemies. It is generic, which means that it can spawn all enemies
    /// (Skeleton, Mushroom, FlyingEye, Goblin). This is possible due to the fact that all aforementioned classes
    /// inherit Enemy class.
    /// </summary>
    /// <param name="numberOfInstances">Number of enemies to be spawned.</param>
    /// <typeparam name="T"></typeparam>
    public static void SpawnEnemy<T>(int numberOfInstances) where T : Enemy, new()
    {
        var spawnPoints = PointsManager.PoissonDiskSamplingShuffledUntilMinimum(100, numberOfInstances * 4, numberOfInstances);
        Console.WriteLine("Size of PointsManager.PoissonDiskSampling: {0}", spawnPoints.Count);

        for (var i = 0; i < numberOfInstances; i++)
        {
            var enemy = (T)Activator.CreateInstance(typeof(T), Vector2.Zero);
            enemy!.SetGameObjectInitialPosition(spawnPoints[i] - enemy.GetHitboxOffset().ToVector2());
            GameGlobals._gameObjectManager.AddGameObject(enemy);
        }
    }

    public static int SpawnRandomEnemy(Vector2 position) {
        // If there is a chance of no enemy being spawned it fucks the IDs up!
        switch (RandomOffset.Next(1, 6))
        {
            case 1:
                return SpawnSingleEnemy<Skeleton>(position - SkeletonData.HitboxOffset.ToVector2());
                
            case 2:
                return SpawnSingleEnemy<Goblin>(position - GoblinData.HitboxOffset.ToVector2());
                
            case 3:
                return SpawnSingleEnemy<Mushroom>(position - MushroomData.HitboxOffset.ToVector2());
                
            case 4:
                return SpawnSingleEnemy<FlyingEye>(position - FlyingEyeData.HitboxOffset.ToVector2());
                
            case 5:
                if (GameGlobals._gameType == GameType.TechDemo)
                {
                    return SpawnSingleEnemy<Mimic>(position - MimicData.HitboxOffset.ToVector2());
                }
                else
                {
                    return SpawnSingleEnemy<BringerOfDeath>(position - BringerOfDeathData.HitboxOffset.ToVector2());   
                }   
        }
        
        return -1;
    }
    
    /// <summary>
    /// You can use this method if you need to spawn an enemy at specific location.
    /// However, if the location (represented by a Vector2) is inside the tilemap collision layer
    /// then the ArgumentException will be thrown.
    /// </summary>
    /// <param name="spawnPoint">Position of enemies.</param>
    /// <typeparam name="T"></typeparam>
    /// <exception cref="ArgumentException">Will be thrown if spawnpoint is inside tilemap collision layer.</exception>
    public static int SpawnSingleEnemy<T>(Vector2 spawnPoint) where T: Enemy, new()
    {
            var enemy = (T)Activator.CreateInstance(typeof(T), spawnPoint);
            return GameGlobals._gameObjectManager.AddGameObject(enemy);
    }

    
    
    /// <summary>
    /// You can use this method if you need to spawn an enemy at specific location.
    /// However, if the location (represented by a Vector2) is inside the tilemap collision layer
    /// then the ArgumentException will be thrown.
    /// </summary>
    /// <param name="numberOfInstances">Number of enemies to spawn.</param>
    /// <param name="spawnPoint">Position of enemies.</param>
    /// <typeparam name="T"></typeparam>
    /// <exception cref="ArgumentException">Will be thrown if spawnpoint is inside tilemap collision layer.</exception>
    public static void SpawnEnemy<T>(int numberOfInstances, Vector2 spawnPoint) where T: Enemy, new()
    {

        for (var i = 0; i < numberOfInstances; i++)
        {
            var enemy = (T)Activator.CreateInstance(typeof(T), spawnPoint);
            GameGlobals._gameObjectManager.AddGameObject(enemy);
        }
        
    }
    
    /// <summary>
    /// This method is responsible for spawning enemies. It is generic, which means that it can spawn all enemies
    /// (Skeleton, Mushroom, FlyingEye, Goblin, Mimic, BOD). This is possible due to the fact that all aforementioned classes
    /// inherit Enemy class.
    /// </summary>
    /// <param name="numberOfInstances">Number of enemies to be spawned.</param>
    /// <typeparam name="T"></typeparam>
    public static void SpawnEnvironmentObject<T>(int numberOfInstances) where T: GameObject, new()
    {
        var spawnPoints = PointsManager.PoissonDiskSamplingShuffledUntilMinimum(200, numberOfInstances * 2, numberOfInstances);
        Console.WriteLine("Size of PointsManager.PoissonDiskSampling: {0}", spawnPoints.Count);

        for (var i = 0; i < numberOfInstances; i++)
        {         
            var environmentalObject = new T();
            environmentalObject.SetGameObjectInitialPosition(spawnPoints[i]);
            GameGlobals._gameObjectManager.AddGameObject(environmentalObject);
            
        }
    }

    public static void SpawnTrapObject<T>(int numberOfInstances) where T : GameObject, new()
    {
        var spawnPoints = PointsManager.PoissonDiskSamplingShuffledUntilMinimum(
            200, 
            numberOfInstances * 2, 
            numberOfInstances
            );
        
        var trapType = typeof(T);
        
        Console.WriteLine("Size of PointsManager.PoissonDiskSampling in SpawnTrapObject: {0}", spawnPoints.Count);
        
        for (var i = 0; i < numberOfInstances; i++)
        {         
            var trap = new T();
            var pressurePlate = new PressurePlate();
            
            if (trapType == typeof(FlameTrap))
            {
                trap.SetGameObjectInitialPosition(spawnPoints[i] - FlameTrapData.IdleOffset.ToVector2());
                pressurePlate.SetGameObjectInitialPosition(trap._position + PressurePlateData.OffsetFromFlameTrap);
                pressurePlate.TrapAnimationEvent += (trap as FlameTrap)!.TriggerAnimation;
            }
            else if (trapType == typeof(SpikeTrap))
            {
                trap.SetGameObjectInitialPosition(spawnPoints[i] - SpikeTrapData.AttackHitboxOffset.ToVector2());
                pressurePlate.SetGameObjectInitialPosition(trap._position + PressurePlateData.OffsetFromSpikeTrap);
                pressurePlate.TrapAnimationEvent += (trap as SpikeTrap)!.TriggerAnimation;
            }
            
            GameGlobals._gameObjectManager.AddGameObject(trap);
            GameGlobals._gameObjectManager.AddGameObject(pressurePlate);
            pressurePlate.linkedTraps.Add(trap._id);
        }
    }
    
    /// <summary>
    /// Creates N spawnpoints for the eye spell in radius R on the circle circumference
    /// after every Theta degrees.
    ///
    /// N = ExplodingEyeSpellData.NumberOfEyes
    /// R = ExplodingEyeSpellData.SpellRadius
    /// Theta = ExplodingEyeSpellData.Angle
    /// 
    /// </summary>
    /// <param name="origin">Center point of the circle. As for now it's a middle point between the player and ally.</param>
    /// <returns></returns>
    public static Vector2 GetSpawnPointsForEyeSpell(Vector2 origin)
    {
        var angle = ExplodingEyeSpellData.OnCirclePointCounter * ExplodingEyeSpellData.Angle;
        ExplodingEyeSpellData.OnCirclePointCounter++;
        ExplodingEyeSpellData.OnCirclePointCounter %= ExplodingEyeSpellData.NumberOfEyes;

        var x = origin.X + ExplodingEyeSpellData.SpellRadius * MathF.Cos(angle);
        var y = origin.Y + ExplodingEyeSpellData.SpellRadius * MathF.Sin(angle);
        
        return new Vector2(x, y);
        
    }

    public static void SpawnRandomStationaryObject() {
        switch (RandomOffset.Next(1, 6))
        {
            case 1:
                SpawnEnvironmentObject<WoodenBox>(1);
                break;
            case 2:
                SpawnEnvironmentObject<WoodenBarrel>(1);
                break;
            case 3:
                SpawnEnvironmentObject<Chest>(1);
                break;
            case 4:
                SpawnTrapObject<FlameTrap>(1);
                break;
            case 5:
                SpawnTrapObject<SpikeTrap>(1);
                break;
        }
    }

    public static void SpawnStationaryObjectsRandom(int amount) {
        for (int i = 0; i < amount; i++) {
            SpawnRandomStationaryObject();
        }
    }

    public static void SpawnEnemiesForTechDemo()
    {
        const int rows = 20;
        const int cols = 50;
        const int verticalDistance = 128;
        const int  horizontalDistance = 196;
        const int numberOfSpecialEnemies = 4;
        
        var x = 128;
        var y = 4096;
        
        // Spawn 1k usual enemies.
        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < cols; j++)
            {
                SpawnRandomEnemy(new Vector2(x + i * horizontalDistance, y + j * verticalDistance));
            }
        }
        
        // Spawn N bringer of deaths to avoid tons of spells on the screen.
        SpawnEnemy<BringerOfDeath>(numberOfSpecialEnemies);
    }
    
        
}