using System;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;

namespace TheDarkKnight.Game.Items;

/// <summary>
/// The item spawn functions of several enemies ended up being very similar
/// This class contains the extracted code so that multiple enemies can share the same item spawn function
/// </summary>
public static class EnemyItemSpawner
{
    /// <summary>
    /// Spawns Items of the enemy
    /// </summary>
    /// <param name="pos">Position of the enemy</param>
    /// <param name="mysticalFlowerAllowed">If true there is a chance that a mystical flower is spawned</param>
    public static void SpawnItem(Vector2 pos, bool mysticalFlowerAllowed)
    {
        // If you have 0 items of this type in your inventory you get this chance
        int bloddyKeyBaseChance = 35; 
        int mysticalFlowerBaseChance = 45; // Set that a bit higher because not every enemy can spawn these

        var state = ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State;
        
        // Chance decreases by this for every item of this type in your inventory
        int bloddyKeyDecreasal = 15 * state.bloddyKeyAmount; // No more than 3 of those
        int mysticalFlowerDecreasal = 25 * state.mysticalFlowerAmount; // No more than 2 of those
        
        var rand  = new Random();
        
        // Spawn one coin
        var coin = ItemSpawner.CreateGold(pos);
        GameGlobals._gameObjectManager.AddGameObject(coin);
        
        // Check if a Bloddy key should be spawned
        if (rand.Next(0, 100) <= (bloddyKeyBaseChance - bloddyKeyDecreasal))
        {
            var bloddyKey = ItemSpawner.CreateBloddyKey(pos + ItemSpawner.offset1);
            GameGlobals._gameObjectManager.AddGameObject(bloddyKey);
            state.bloddyKeyAmount++;
        }
        
        if (!mysticalFlowerAllowed) return; // Not every enemy can spawn a mystical flower
        
        // Check if a mystical flower should be spawned
        if (rand.Next(0, 100) <= (mysticalFlowerBaseChance - mysticalFlowerDecreasal))
        {
            var mysticalFlower = ItemSpawner.CreateMysticalFlower(pos + ItemSpawner.offset1);
            GameGlobals._gameObjectManager.AddGameObject(mysticalFlower);
            state.mysticalFlowerAmount++;
        }
    }
}
