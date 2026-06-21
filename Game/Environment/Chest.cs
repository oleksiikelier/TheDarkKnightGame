using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Environment;


internal static class ChestObjectData
{
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static Rectangle Hitbox = new Rectangle(0, 0, 64, 64);
    public static Point HitboxOffset = new Point(64, 82);
    public static readonly Dictionary<string, FileBackedTexture2D> ChestObjectTexture 
        = FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.ChestLayeredTextures);
}

public class ChestItems
{
    private static readonly Lazy<ChestItems> _instance = new Lazy<ChestItems>(() => new ChestItems());

    public static ChestItems Instance => _instance.Value;

    public List<ItemSubType> AvailableItems { get; private set; }

    public ChestItems()
    {
        AvailableItems = [
            ItemSubType.BattleAxe,
            ItemSubType.Flail,
            ItemSubType.Dagger,
            ItemSubType.Gold,
            ItemSubType.Gold,
            ItemSubType.Gold,
        ];
    }
    
    // allow to update the state during deserialization
    public void UpdateState(List<ItemSubType> availableItems)
    {
        AvailableItems = availableItems;
    }

    /// <summary>
    /// Logic for the Chest/Mimic Item Spawning
    /// </summary>
    /// <param name="pos">Position of the Chest/Mimic</param>
    public void SpawnItem(Vector2 pos)
    {
        // Spawn a coin as base reward
        var coin = ItemSpawner.CreateGold(pos);
        GameGlobals._gameObjectManager.AddGameObject(coin);
        
        // Select one item randomly from the list of available items
        var random = new Random();
        var itemSubType = AvailableItems[random.Next(AvailableItems.Count)];
        var item = ItemSpawner.CreateByType(itemSubType, pos + ItemSpawner.offset1);
        GameGlobals._gameObjectManager.AddGameObject(item);
        // Replace the chosen Item with gold.
        // Chance to receive gold next time increases, chance to receive another item decreases
        // (I only have a limited number of non-gold items to give)
        AvailableItems.Remove(itemSubType);
        AvailableItems.Add(ItemSubType.Gold);
    }
}

public class Chest : GameObject
{
    public Chest()
    {
        _objectType = GameObjectType.Chest;
        
        AddComponent(new ChestDrawComponent(
            ChestObjectData.ChestObjectTexture,
            ChestObjectData.ScalingVector
            ));
        
        AddComponent(new CollisionComponent(
            ChestObjectData.Hitbox,
            Rectangle.Empty, 
            ChestObjectData.HitboxOffset
            ));
        AddComponent(new ChestBehaviorComponent(ChestItems.Instance));
    }

}