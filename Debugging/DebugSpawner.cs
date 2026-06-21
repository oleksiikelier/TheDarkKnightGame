using System.Collections.Generic;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Debugging;

/// <summary>
/// Holds everything needed for the generic 'spawn object count' debug option
/// </summary>
public static class DebugSpawner
{
    public const string help = """
                               Manual for the generic spawn command
                               The syntax is 'spawn <object> <n>' where n is a positive number
                               valid values for <object> are listed below:

                               For Enemies use:
                               Skeleton, Goblin, Mushroom, FlyingEye, BringerOfDeath, Mimic
                               Example: 'Spawn Skeleton 5' spawns 5 skeletons on the map

                               For Environmental objects use:
                               Chest, Box, Barrel, FlameTrap, SpikeTrap
                               Example: 'Spawn Box 20' spawns 20 Boxes on the map

                               Items are spawned in groups. Use:
                               Weapons, Spells, Consumables, Permament, Loot
                               In the case of items <n> is applied to each item in the group
                               Example: 'Spawn Weapons 1' spawns each weapon once near the player

                               Note: The console is not case sensitive
                               Press 'Delete' to clear or 'F1' to close the console
                               """;
    
    public static readonly List<string> valid =
    [
        "skeleton", "mushroom", "flyingeye", "bringerofdeath", "mimic", "goblin",
        "chest", "barrel", "box", "flametrap", "spiketrap",
        "weapons", "spells", "consumables", "permament", "loot"
    ];
    
    public static void SpawnObject(string type, int n)
    {
        // Let's see if the object is an enemy
        switch (type)
        {
            case "skeleton":
                GameObjectsSpawnerManager.SpawnEnemy<Skeleton>(n);
                break;
            case "goblin":
                GameObjectsSpawnerManager.SpawnEnemy<Goblin>(n);
                break;
            case "mushroom":
                GameObjectsSpawnerManager.SpawnEnemy<Mushroom>(n);
                break;
            case "flyingeye":
                GameObjectsSpawnerManager.SpawnEnemy<FlyingEye>(n);
                break;
            case "bringerofdeath":
                GameObjectsSpawnerManager.SpawnEnemy<BringerOfDeath>(n);
                break;
            case "mimic":
                GameObjectsSpawnerManager.SpawnEnemy<Mimic>(n);
                break;
        }
        
        // Let's see if the object is environmental
        switch (type)
        {
            case "chest":
                GameObjectsSpawnerManager.SpawnEnvironmentObject<Chest>(n);
                break;
            case "barrel":
                GameObjectsSpawnerManager.SpawnEnvironmentObject<WoodenBarrel>(n);
                break;
            case "box":
                GameObjectsSpawnerManager.SpawnEnvironmentObject<WoodenBox>(n);
                break;
            case "flametrap":
                GameObjectsSpawnerManager.SpawnTrapObject<FlameTrap>(n);
                break;
            case "spiketrap":
                GameObjectsSpawnerManager.SpawnEnvironmentObject<SpikeTrap>(n);
                break;
        }
        
        // Let's see if the object is items
        var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        switch (type)
        {
            case "weapons":
                for (int i = 0; i < n; i++)
                {
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.KnightSword);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.BattleAxe);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.Flail);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.Dagger);
                }
                break;
            case "spells":
                for (int i = 0; i < n; i++)
                {
                     ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.HolySwords);
                     ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.Healing);
                     ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.IceSpikes);
                     ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.Firebird);
                }
                break;
            case "consumables":
                for (int i = 0; i < n; i++)
                {
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.HealingPotion1);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.HealingPotion2);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.ManaPotion1);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.ManaPotion2);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.PotionOfLife);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.Bomb);
                }
                break;
            case "loot":
                for (int i = 0; i < n; i++)
                {
                   ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.Gold);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.SpiritRune);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.FrostRune);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.WindRune);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.ArcaneRune);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.VitalityRune);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.Key);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.BloddyKey);
                    ItemSpawner.SpawnItemAtPlayer(player, ItemSubType.MysticalFlower); 
                }
                break;
        }
    }
}