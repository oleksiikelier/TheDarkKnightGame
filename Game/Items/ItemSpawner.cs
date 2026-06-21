using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Game.Items.ItemEffects;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Items;

/// <summary>
/// Defines every item and allows to create it at a given position
/// </summary>
public static class ItemSpawner
{
    // Whenever I want to spawn multiple items I don't want them placed at the same position
    // By adding these offsets to the item position I can spawn them slightly to the right/left/bottom/top
    public static readonly Vector2 offset1 = new(32, 0);
    public static readonly Vector2 offset2 = new(-32, 0);
    
    // Whenever I want to spawn multiple items I don't want them placed at the same position
    // By adding these offsets to the item position I can spawn them to slightly different Positions
    public static readonly List<Vector2> offsets =
        [new(32, 0), new(-32, 0), new(0, 32), new(32, 32), new (-32, 32)];
    
    private static readonly Vector2 largeSize = new(32, 32);
    private static readonly Vector2 smallSize = new(16, 16);
    
    // Bombs are drawn differently, this affects their position in the game, and thus they need small offsets for
    // their ItemCollisionComponent (item pickup) and their BombDrawComponent (draw item pickup string)
    // These values are Trial/Error by the way. I have no idea why this offsets needs to be different from the offset 
    // given to their "standard" collision component
    
    // TODO: Please make this an attribute of the bomb (attribute dictionary or whatever) once the item logic is added
    // TODO: Letting it remain inside the ItemSpawner is a temporary measure
    public static readonly Vector2 bombOffset = new (25f, 35f);
    
    /// <summary>
    /// Create an item by Subtype
    /// </summary>
    /// <param name="type">SubType of the Item</param>
    /// <param name="position">Position where the item should spawn</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">ItemSubType has no create function</exception>
    public static Item CreateByType(ItemSubType type, Vector2 position)
    {
        return type switch
        {
            ItemSubType.KnightSword => CreateKnightSword(position),
            ItemSubType.BattleAxe => CreateBattleAxe(position),
            ItemSubType.WyvernSlayer => CreateWyvernSlayer(position),
            ItemSubType.Flail => CreateFlail(position),
            ItemSubType.Dagger => CreateDagger(position),
    
            ItemSubType.HolySwords => CreateHolySwords(position),
            ItemSubType.Healing => CreateHealing(position),
            ItemSubType.Firebird => CreateFirebird(position),
            ItemSubType.IceSpikes => CreateIceSpikes(position),
    
            ItemSubType.HealingPotion1 => CreateHealingPotion1(position),
            ItemSubType.HealingPotion2 => CreateHealingPotion2(position),
            ItemSubType.ManaPotion1 => CreateManaPotion1(position),
            ItemSubType.ManaPotion2 => CreateManaPotion2(position),
            ItemSubType.Bomb => CreateBomb(position),
            ItemSubType.PotionOfLife => CreatePotionOfLife(position),
    
            ItemSubType.Map => CreateMap(position),
            ItemSubType.IceShard => CreateIceShard(position),
            ItemSubType.SpeedRing => CreateSpeedRing(position),
            ItemSubType.HealthNecklace => CreateHealthNecklace(position),
            ItemSubType.ManaBracelet => CreateManaBracelet(position),
    
            ItemSubType.Gold => CreateGold(position),
            ItemSubType.SpiritRune => CreateSpiritRune(position),
            ItemSubType.FrostRune => CreateFrostRune(position),
            ItemSubType.WindRune => CreateWindRune(position),
            ItemSubType.ArcaneRune => CreateArcaneRune(position),
            ItemSubType.VitalityRune => CreateVitalityRune(position),
            ItemSubType.MysticalFlower => CreateMysticalFlower(position),
            ItemSubType.Key => CreateKey(position),
            ItemSubType.BloddyKey => CreateBloddyKey(position),
    
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unhandled ItemSubType")
        };

    }
    
    // Weapons:
    
    public static Item CreateKnightSword(Vector2 position)
    {
        var swordItemData = GameGlobals._itemManager._items[ItemSubType.KnightSword] as Swords;
        return CreateItem(swordItemData, position);
    }
    
    public static Item CreateBattleAxe(Vector2 position)
    {
        var battleAxeItemData = GameGlobals._itemManager._items[ItemSubType.BattleAxe] as Swords;
        return CreateItem(battleAxeItemData, position);
    }
    
    public static Item CreateWyvernSlayer(Vector2 position)
    {
        var wyvernSlayerItemData = GameGlobals._itemManager._items[ItemSubType.WyvernSlayer] as Swords;
        return CreateItem(wyvernSlayerItemData, position);
    }
    
    public static Item CreateFlail(Vector2 position)
    {
        var flailItemData = GameGlobals._itemManager._items[ItemSubType.Flail] as Swords;
        return CreateItem(flailItemData, position);
    }
    
    public static Item CreateDagger(Vector2 position)
    {
        var daggerItemData = GameGlobals._itemManager._items[ItemSubType.Dagger] as Swords;
        return CreateItem(daggerItemData, position);
    }
    
    // Spells:
    
    public static Item CreateHolySwords(Vector2 position)
    {
        var holySwordsItemData = GameGlobals._itemManager._items[ItemSubType.HolySwords] as Scroll;
        return CreateItem(holySwordsItemData, position);
    }
    
    public static Item CreateHealing(Vector2 position)
    {
        var healingItemData = GameGlobals._itemManager._items[ItemSubType.Healing] as Scroll;
        return CreateItem(healingItemData, position);
    }
    
    public static Item CreateFirebird(Vector2 position)
    {
        var firebirdItemData = GameGlobals._itemManager._items[ItemSubType.Firebird] as Scroll;
        return CreateItem(firebirdItemData, position);
    }
    
    public static Item CreateIceSpikes(Vector2 position)
    {
        var iceSpikesItemData = GameGlobals._itemManager._items[ItemSubType.IceSpikes] as Scroll;
        return CreateItem(iceSpikesItemData, position);
    }
    
    // Consumable Items
    
    public static Item CreateHealingPotion1(Vector2 position)
    {
        var healthPotion1ItemData = GameGlobals._itemManager._items[ItemSubType.HealingPotion1] as Potion;
        return CreateItem(healthPotion1ItemData, position);
    }

    public static Item CreateHealingPotion2(Vector2 position)
    {
        var healthPotion2ItemData = GameGlobals._itemManager._items[ItemSubType.HealingPotion2] as Potion;
        return CreateItem(healthPotion2ItemData, position);
    }
    
    public static Item CreateManaPotion1(Vector2 position)
    {
        var manaPotion1ItemData = GameGlobals._itemManager._items[ItemSubType.ManaPotion1] as Potion;
        return CreateItem(manaPotion1ItemData, position);
    }
    
    public static Item CreateManaPotion2(Vector2 position)
    {
        var manaPotion2ItemData = GameGlobals._itemManager._items[ItemSubType.ManaPotion2] as Potion;
        return CreateItem(manaPotion2ItemData, position);
    }
    
    public static Item CreateBomb(Vector2 position)
    {
        var bombItemData = GameGlobals._itemManager._items[ItemSubType.Bomb] as Bomb;
        return CreateItem(bombItemData, position);
    }
    
    public static Item CreatePotionOfLife(Vector2 position)
    {
        var potionOfLifeItemData = GameGlobals._itemManager._items[ItemSubType.PotionOfLife] as PotionOfLife;
        return CreateItem(potionOfLifeItemData, position);
    }
    
    // Permament Items
    
    public static Item CreateMap(Vector2 position)
    {
        var mapItemData = GameGlobals._itemManager._items[ItemSubType.Map] as Permanent;
        return CreateItem(mapItemData, position);
    }
    
    public static Item CreateIceShard(Vector2 position)
    {
        var iceShardItemData = GameGlobals._itemManager._items[ItemSubType.IceShard] as Permanent;
        return CreateItem(iceShardItemData, position);
    }
    
    public static Item CreateSpeedRing(Vector2 position)
    {
        var speedRingItemData = GameGlobals._itemManager._items[ItemSubType.SpeedRing] as Permanent;
        return CreateItem(speedRingItemData, position);
    }
    
    public static Item CreateHealthNecklace(Vector2 position)
    {
        var healthNecklaceItemData = GameGlobals._itemManager._items[ItemSubType.HealthNecklace] as Permanent;
        return CreateItem(healthNecklaceItemData, position);
    }
    
    public static Item CreateManaBracelet(Vector2 position)
    {
        var manaBraceletItemData = GameGlobals._itemManager._items[ItemSubType.ManaBracelet] as Permanent;
        return CreateItem(manaBraceletItemData, position);
    }
    
    // Loot Items
    
    public static Item CreateGold(Vector2 position)
    {
        var coinItemData = GameGlobals._itemManager._items[ItemSubType.Gold] as Gold;
        return CreateItem(coinItemData, position);
    }
    
    public static Item CreateSpiritRune(Vector2 position)
    {
        var spiritRuneItemData = GameGlobals._itemManager._items[ItemSubType.SpiritRune] as Runes;

        return CreateItem(spiritRuneItemData, position);
    }
    
    public static Item CreateFrostRune(Vector2 position)
    {
        var frostRuneItemData = GameGlobals._itemManager._items[ItemSubType.FrostRune] as Runes;

        return CreateItem(frostRuneItemData, position);
    }
    
    public static Item CreateWindRune(Vector2 position)
    {
        var windRuneItemData = GameGlobals._itemManager._items[ItemSubType.WindRune] as Runes;

        return CreateItem(windRuneItemData, position);
    }
    
    public static Item CreateArcaneRune(Vector2 position)
    {
        var arcaneRuneItemData = GameGlobals._itemManager._items[ItemSubType.ArcaneRune] as Runes;

        return CreateItem(arcaneRuneItemData, position);
    }
    
    public static Item CreateVitalityRune(Vector2 position)
    {
        var vitalityRuneItemData = GameGlobals._itemManager._items[ItemSubType.VitalityRune] as Runes;

        return CreateItem(vitalityRuneItemData, position);
    }

    public static Item CreateMysticalFlower(Vector2 position)
    {
        var mysticalFlowerItemData = new MysticalFlower(
            ItemSubType.MysticalFlower,
            "Mystical Flower",
            new FileBackedTexture2D(Paths.MysticalFlowerTexture),
            smallSize,
            ItemType.MysticalFlower, true
        );

        return CreateItem(mysticalFlowerItemData, position);
    }
    
    public static Item CreateKey(Vector2 position)
    {
        var keyItemData = GameGlobals._itemManager._items[ItemSubType.Key] as Key;
        return CreateItem(keyItemData, position);
    }
    
    public static Item CreateBloddyKey(Vector2 position)
    {
        var bloddyKeyItemData = GameGlobals._itemManager._items[ItemSubType.BloddyKey] as Key;
        return CreateItem(bloddyKeyItemData, position);
    }
    
    private static Item CreateItem(ItemData itemData, Vector2 position)
    {
        var item = new Item(itemData, position);

        if (itemData.itemSubType != ItemSubType.Bomb)
        {
            item.AddComponent(new CollisionComponent(
                new Rectangle(Point.Zero, itemData.size.ToPoint()),
                Rectangle.Empty,
                (-itemData.size / 2).ToPoint()));
            item.AddComponent(new ItemHandleCollisionComponent(itemData));
            item.AddComponent(new ItemDrawComponent(itemData));
        }
        else
        {
            item.AddComponent(new CollisionComponent(
                new Rectangle(Point.Zero, itemData.size.ToPoint()),
                Rectangle.Empty, 
                new Point(11, 22)));
            item.AddComponent(new ItemHandleCollisionComponent(itemData));
            item.AddComponent(new BombDrawComponent(
                FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.BombLayeredTextures),  new Vector2(1f, 1f), itemData));
            
            var explosionEffect = new ExplosionEffect();
            explosionEffect.SetGameObjectInitialPosition(item._position + ExplosionEffectData.OffsetToBomb);
            GameGlobals._gameObjectManager.AddGameObject(explosionEffect);
            item.AddEffect(explosionEffect, "explosion_effect");
        }
        
        return item;
    }

    /// <summary>
    /// Helper function: Spawn one item of given type near the player character
    /// </summary>
    /// <param name="player">Player Character</param>
    /// <param name="type">ItemSubType of the Item to be sold</param>
    public static void SpawnItemAtPlayer(PlayerCharacter player, ItemSubType type)
    {
        // Spawn at one of the offset positions
        var rand = new Random();
        var offset = offsets[rand.Next(0, 5)];
        
        // offsets are minimal distance needed, I want a little more, so I multiply it with two
        var pos = player._position + new Vector2(100, 80) + 2 * offset;
        var item = CreateByType(type, pos);
        GameGlobals._gameObjectManager.AddGameObject(item);
    }
}