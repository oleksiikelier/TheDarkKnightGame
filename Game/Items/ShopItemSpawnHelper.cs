using System;
using System.Collections.Generic;
using TheDarkKnight.Game.Character;

namespace TheDarkKnight.Game.Items;

/// <summary>
/// Helper class used to execute all Sales
/// Responsible for verifying Sale conditions, spawning the items, decreasing player gold
/// </summary>
public static class ShopItemSpawnHelper
{
    /// <summary>
    /// Verifies Sale conditions, spawns the items, decreases player gold
    /// </summary>
    /// <param name="player">Player Character</param>
    /// <param name="price">Price of the Item to be sold</param>
    /// <param name="type">ItemSubType of the Item to be sold</param>
    public static bool ExecuteSale(PlayerCharacter player, int price, ItemSubType type)
    {
        if (player.State.PlayerInventory.Gold >= price)
        {
            player.State.PlayerInventory.Gold -= price;
            if (type == ItemSubType.Bomb)
            {
                player.State.PlayerInventory.AddItem(GameGlobals._itemManager._items[ItemSubType.Bomb]);
            }
            else
            {
                ItemSpawner.SpawnItemAtPlayer(player, type);
            }

            if (type == ItemSubType.WyvernSlayer)
            {
                GameGlobals._runStatistics.boughtWeapon = true;
            }
            return true;
        }
        Console.WriteLine("Sale Denied. Not enough gold.");
        return false;
    }
    
    /// <summary>
    /// Verifies Sale conditions, spawns the items, decreases player runes
    /// </summary>
    /// <param name="player">Player Character</param>
    /// <param name="priceInRunes">List of tuples containing the rune type and the required amount</param>
    /// <param name="type">ItemSubType of the Item to be sold</param>
    public static bool ExecuteRuneSale(PlayerCharacter player, List<(ItemSubType Rune, int Amount)> priceInRunes, ItemSubType type)
    {
        // Check if the player has all needed runes
        foreach (var (rune, amount) in priceInRunes)
        {
            if (player.State.PlayerInventory.AmountRune(rune) >= amount) continue;
            Console.WriteLine("Sale Denied. Not enough runes");
            return false;
        }

        // If all the needed runes are there, remove them and spawn the item
        foreach (var (rune, amount) in priceInRunes)
        {
            for (var i = 0; i < amount; i++)
            {
                player.State.PlayerInventory.RemoveRune(rune);
            }
        }

        player.State.PlayerInventory.AddItem(GameGlobals._itemManager._items[type]);
        return true;
    }
}
