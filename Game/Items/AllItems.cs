using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Items;

public class ItemManager
{
    
    private static readonly Vector2 largeSize = new(32, 32);
    private static readonly Vector2 smallSize = new(16, 16);

    public Dictionary<ItemSubType, ItemData> _items { get; set; } = new Dictionary<ItemSubType, ItemData>();
    
    public ItemManager()
    {
        InitializeItems();
    }

    private void InitializeItems()
    {

        Swords knightSword = new Swords(ItemSubType.KnightSword, "KnightSword",
            new FileBackedTexture2D(Paths.KnightSwordsTexture), largeSize, ItemType.Sword, 6, 0, 1.5f,
            [3, 8, 10], null);

        Swords battleAxe = new Swords(ItemSubType.BattleAxe, "BattleAxe",
            new FileBackedTexture2D(Paths.BattleAxeTexture), largeSize, ItemType.Sword, 10, 0, 3f,
            [5, 12, 20], null);

        Swords wyvernSlayer = new Swords(ItemSubType.WyvernSlayer, "WyvernSlayer",
            new FileBackedTexture2D(Paths.WyvernSlayerTexture), largeSize, ItemType.Sword, 12, 0, 3f,
            [5, 12, 20], 28);

        Swords flail = new Swords(ItemSubType.Flail, "Flail",
            new FileBackedTexture2D(Paths.FlailTexture), largeSize, ItemType.Sword, 8, 0, 1.5f,
            [5, 12, 20], null);

        Swords dagger = new Swords(ItemSubType.Dagger, "Dagger",
            new FileBackedTexture2D(Paths.DaggerTexture), largeSize, ItemType.Sword, 6, 0, 0.5f,
            [5, 12, 20], null);

        Scroll holySwords = new Scroll(ItemSubType.HolySwords,
            "Holy Swords", new FileBackedTexture2D(Paths.HolySwordsTexture), largeSize, ItemType.Scroll, 3, null, 2, 15);
        
        Scroll healing = new Scroll(ItemSubType.Healing,
            "Healing", new FileBackedTexture2D(Paths.HealingTexture), largeSize, ItemType.Scroll, null, 1, 2,
            null);

        Scroll firebird = new Scroll(ItemSubType.Firebird,
            "Firebird", new FileBackedTexture2D(Paths.FirebirdTexture), largeSize, ItemType.Scroll, 3, null, 3, 35);
        
        Scroll iceSpikes = new Scroll(ItemSubType.IceSpikes,
            "Ice Spikes", new FileBackedTexture2D(Paths.IceSpikesTexture), largeSize, ItemType.Scroll, 2, null, 1,
            null);

        Potion healingPotion1 = new Potion(ItemSubType.HealingPotion1,
            "HealingPotion1", new FileBackedTexture2D(Paths.HealingPotion1Texture), largeSize, ItemType.Potion, 2, null, 2,
            true, 12, 5, 0, new FileBackedTexture2D(Paths.HealingPotion1Texture));
        
        Potion healingPotion2 = new Potion(ItemSubType.HealingPotion2,
            "HealingPotion2", new FileBackedTexture2D(Paths.HealingPotion2Texture), largeSize, ItemType.Potion, 4, null, 2,
            true, null, 5, 0, new FileBackedTexture2D(Paths.HealingPotion2Texture));

        Potion manaPotion1 = new Potion(ItemSubType.ManaPotion1,
            "ManaPotion1", new FileBackedTexture2D(Paths.ManaPotion1Texture), largeSize, ItemType.Potion, 1, null,
            "Mystical Flower", true, 10, 3, 0, new FileBackedTexture2D(Paths.ManaPotion1Texture));

        Potion manaPotion2 = new Potion(ItemSubType.ManaPotion2,
            "ManaPotion2", new FileBackedTexture2D(Paths.ManaPotion2Texture), largeSize, ItemType.Potion, 2, null,
            "Mystical Flower", true, null, 3, 0, new FileBackedTexture2D(Paths.ManaPotion2Texture));

        Bomb bomb = new Bomb(ItemSubType.Bomb,
            "Bomb", new FileBackedTexture2D(Paths.BombTexture), largeSize, ItemType.Bomb, 1, "Bomb", 5);
        
        PotionOfLife potionOfLife = new PotionOfLife(ItemSubType.PotionOfLife,
            "potion of life", new FileBackedTexture2D(Paths.PotionOfLifeTexture), largeSize, ItemType.PotionOfLife, 1, "PotionOfLife", 15);

        Permanent map = new Permanent(ItemSubType.Map,
            "Map", new FileBackedTexture2D(Paths.MapTexture), largeSize, ItemType.Permanent, true, "map", null, 1, [],
            []);

        Permanent iceShard = new Permanent(ItemSubType.IceShard,
            "Ice Shard", new FileBackedTexture2D(Paths.IceShardTexture), largeSize, ItemType.Permanent, false,
            "iceShard", 1, 0, [20], 
            [(ItemSubType.FrostRune, 2), (ItemSubType.ArcaneRune, 1)]);
        
        Permanent speedRing = new Permanent(ItemSubType.SpeedRing,
            "SpeedRing", new FileBackedTexture2D(Paths.SpeedRingTexture), largeSize, ItemType.Permanent, false,
            "speedRing", null, 0, [15], 
            [(ItemSubType.WindRune, 1), (ItemSubType.SpiritRune, 1)]);

        Permanent healthNecklace = new Permanent(ItemSubType.HealthNecklace,
            "HealthNecklace", new FileBackedTexture2D(Paths.HealthNecklaceTexture), largeSize, ItemType.Permanent,
            false, "healthNecklace", 2, 0, [15, 30], 
            [(ItemSubType.VitalityRune, 2), (ItemSubType.SpiritRune, 2)]);

        Permanent manaBracelet = new Permanent(ItemSubType.ManaBracelet,
            "ManaBracelet", new FileBackedTexture2D(Paths.ManaBraceletTexture), largeSize, ItemType.Permanent, false,
            "manaBracelet", 1, 0, [20], 
            [(ItemSubType.ArcaneRune, 2), (ItemSubType.VitalityRune, 1)]);

        Gold gold = new Gold(ItemSubType.Gold, "Gold", new FileBackedTexture2D(Paths.HudGoldCoin), largeSize, ItemType.Gold);
        
        MysticalFlower mysticalFlower = new MysticalFlower(ItemSubType.MysticalFlower, "MysticalFlower", new FileBackedTexture2D(Paths.MysticalFlowerTexture), largeSize, ItemType.Gold, true);
        
        Runes spiritRune = new Runes(ItemSubType.SpiritRune, "Spirit Rune", new FileBackedTexture2D(Paths.SpiritRuneTexture), largeSize, ItemType.Rune, true, ".");
        
        Runes frostRune = new Runes(ItemSubType.FrostRune, "Frost Rune", new FileBackedTexture2D(Paths.FrostRuneTexture), largeSize, ItemType.Rune, true, ".");
        
        Runes windRune = new Runes(ItemSubType.WindRune, "Wind Rune", new FileBackedTexture2D(Paths.WindRuneTexture), largeSize, ItemType.Rune, true, ".");
        
        Runes arcaneRune = new Runes(ItemSubType.ArcaneRune, "Arcane Rune", new FileBackedTexture2D(Paths.ArcaneRuneTexture), largeSize, ItemType.Rune, true, ".");
        
        Runes vitalityRune = new Runes(ItemSubType.VitalityRune, "Vitality Rune", new FileBackedTexture2D(Paths.VitalityRuneTexture), largeSize, ItemType.Rune, true, ".");
        
        Key key = new Key(ItemSubType.Key, "Key", new FileBackedTexture2D(Paths.KeyTexture), largeSize, ItemType.Key);
        
        Key bloodyKey = new Key(ItemSubType.BloddyKey, "Bloody Key", new FileBackedTexture2D(Paths.BloddyKeyTexture), largeSize, ItemType.Key);
        
        AddItem(knightSword);
        AddItem(battleAxe);
        AddItem(wyvernSlayer);
        AddItem(flail);
        AddItem(dagger);
        AddItem(holySwords);
        AddItem(healing);
        AddItem(firebird);
        AddItem(iceShard);
        AddItem(healingPotion1);
        AddItem(healingPotion2);
        AddItem(manaPotion1);
        AddItem(manaPotion2);
        AddItem(potionOfLife);
        AddItem(bomb);
        AddItem(map);
        AddItem(iceSpikes);
        AddItem(speedRing);
        AddItem(healthNecklace);
        AddItem(manaBracelet);
        AddItem(gold);
        AddItem(mysticalFlower);
        AddItem(spiritRune);
        AddItem(frostRune);
        AddItem(windRune);
        AddItem(arcaneRune);
        AddItem(vitalityRune);
        AddItem(key);
        AddItem(bloodyKey);
        
    }
    public void AddItem(ItemData item)
    {
        _items[item.itemSubType] = item;
    }
}