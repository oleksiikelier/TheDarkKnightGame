using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;
using System.Reflection;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Managers;


namespace TheDarkKnight.Game.Items;

public enum ItemType{
    Gold,
    Sword,
    Potion,
    Scroll,
    Permanent,
    Map,
    Rune,
    Bomb,
    PotionOfLife,
    Key,
    MysticalFlower
    
}

public enum ItemSubType
{
    KnightSword,
    BattleAxe,
    WyvernSlayer,
    Flail,
    Dagger,
    
    HolySwords,
    Healing,
    Firebird,
    IceSpikes,
    
    HealingPotion1,
    HealingPotion2,
    ManaPotion1,
    ManaPotion2,
    Bomb,
    PotionOfLife,
    
    Map,
    IceShard,
    SpeedRing,
    HealthNecklace,
    ManaBracelet,
    
    Gold,
    SpiritRune,
    FrostRune,
    WindRune,
    ArcaneRune,
    VitalityRune,
    MysticalFlower,
    Key,
    BloddyKey,
}

[JsonDerivedType(derivedType: typeof(Swords), typeDiscriminator: "swords")]
[JsonDerivedType(derivedType: typeof(Scroll), typeDiscriminator: "scroll")]
[JsonDerivedType(derivedType: typeof(Potion), typeDiscriminator: "potion")]
[JsonDerivedType(derivedType: typeof(Bomb), typeDiscriminator: "bomb")]
[JsonDerivedType(derivedType: typeof(PotionOfLife), typeDiscriminator: "potionoflife")]
[JsonDerivedType(derivedType: typeof(Permanent), typeDiscriminator: "permanent")]
[JsonDerivedType(derivedType: typeof(Map), typeDiscriminator: "map")]
[JsonDerivedType(derivedType: typeof(Gold), typeDiscriminator: "gold")]
[JsonDerivedType(derivedType: typeof(Runes), typeDiscriminator: "runes")]
[JsonDerivedType(derivedType: typeof(MysticalFlower), typeDiscriminator: "mysticalflower")]
[JsonDerivedType(derivedType: typeof(Key), typeDiscriminator: "key")]


/// <summary>
/// All relevant Data of an Item.
/// </summary>
public class ItemData{
    // Name to be displayed above the Item.
    public string displayName;
    public FileBackedTexture2D texture;
    public Vector2 size;
    public ItemType itemType;
    public ItemSubType itemSubType;
    
    //Dynamische Attribute
    private Dictionary<string, object> _attributes = new Dictionary<string, object>(); 
    

    public PlayerStateComponent State { get; set; }
    public PlayerCharacter Character { get; set; }
    [JsonConstructor]
    public ItemData() {}

    public ItemData(ItemSubType itemSubType, string displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize, ItemType itemType){
        this.itemSubType = itemSubType;
        this.displayName = displayName;
        this.texture = fileBackedTexture;
        this.size = itemSize;
        this.itemType = itemType;
        
        AssignAttributesToProperties();
    }
    
    private void AssignAttributesToProperties()
    {
        foreach (var kvp in _attributes)
        {
            try
            {
                // Sucht nach der Eigenschaft mit erweitertem Zugriff (öffentlich, nicht-öffentlich, instanziiert)
                PropertyInfo property = this.GetType().GetProperty(kvp.Key, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                if (property != null && property.CanWrite)
                {
                    // Überprüfung der Kompatibilität des Typs des Wertes
                    if (property.PropertyType.IsAssignableFrom(kvp.Value.GetType()))
                    {
                        property.SetValue(this, kvp.Value);
                    }
                    else
                    {
                        Console.WriteLine($"Typinkompatibilität: Kann Wert für '{kvp.Key}' nicht setzen. Erwartet '{property.PropertyType}', aber bekam '{kvp.Value.GetType()}'.");
                    }
                }
                else
                {
                    Console.WriteLine($"Eigenschaft '{kvp.Key}' nicht gefunden oder nicht schreibbar.");
                }
            }
            catch (Exception ex)
            {
                // Fehlerbehandlung und Logging
                Console.WriteLine($"Fehler beim Setzen der Eigenschaft '{kvp.Key}': {ex.Message}");
            }
        }
    }
}

public class Swords : ItemData
{
    public int AttackDamage { get; set; }
    
    public int Level { get; set; }
    public float AttackSpeed  { get; set; }
    public List<int> UpgradePrizes { get; set; }
    public int? BuyPrize { get; set; }
    
    [JsonConstructor]
    public Swords() {}

    public Swords(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture,
        Vector2 itemSize, ItemType itemType, int attackDamage, int level, float attackSpeed, List<int> upgradePrizes,
        int? buyPrize) 
        : base(_itemSubType, _displayName, fileBackedTexture, itemSize, itemType)
    {
        //base.itemType = ItemType.Sword;
        
        this.AttackDamage = attackDamage;
        this.Level = level;
        this.AttackSpeed = attackSpeed;
        this.UpgradePrizes = upgradePrizes;
        if (buyPrize != null)
        {
            this.BuyPrize = buyPrize;
        }
    }
    
    /// <summary>
    /// Used to upgrade weapons.
    /// Only upgrades if at least one more upgrade is available and the player has enough gold
    /// Deducts gold for the upgrade
    /// </summary>
    public void Upgrade()
    {
        Console.WriteLine($"Before Upgrade: Level of {displayName} is {Level}");
        
        if (Level >= UpgradePrizes.Count) return;
        var player =
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId));
        if (UpgradePrizes[Level] > player.State.PlayerInventory.Gold) return; // Not enough gold
        
        player.State.PlayerInventory.Gold -= UpgradePrizes[Level];
        Level += 1;
        AttackDamage += 1;
        
        Console.WriteLine($"After successful Upgrade: Level of {displayName} is {Level}");
    }

    public void SetAttackDamage()
    {
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
            .AttackDamage = this.AttackDamage;
    }

    public void SetAttackSpeed()
    {
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
            .AttackSpeed = this.AttackSpeed;
    }
    
}

public class Scroll : ItemData
{
    public int? Damage { get; set; }
    public int? Healing { get; set; }
    public int ManaCost { get; set; }
    public int? Prize { get; set; }
    
    [JsonConstructor]
    public Scroll() {}

    public Scroll(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize, ItemType itemType,int? damage, int? healing, int manaCost, int? prize) : base(_itemSubType, _displayName, fileBackedTexture, itemSize, itemType)
    {
        base.itemType = ItemType.Scroll;

        if (damage != null)
        {
            this.Damage = damage;
        }

        if (healing != null)
        {
            this.Healing = healing;
        }
        this.ManaCost = manaCost;

        if (prize != null)
        {
            this.Prize = prize;
        }
        
    }
}

public class Potion : ItemData
{
    public int Usage { get; set; }
    public int? UpgradePrize { get; set; }
    public dynamic RefillPrize { get; set; }
    public bool Refillable { get; set; }
    public int? Prize { get; set; }
    
    public int Amount { get; set; }
    public int used { get; set; }
    
    public FileBackedTexture2D initialFileBackedTexture { get; set; }
    
    [JsonConstructor]
    public Potion() {}

    public Potion(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize,
        ItemType itemType,int usage, int? upgradePrize, dynamic refillPrize, bool refillable, int? prize, int amount,
        int used, FileBackedTexture2D initialFileBackedTexture)  : base(_itemSubType, _displayName, fileBackedTexture, itemSize, itemType)
    {
        base.itemType = ItemType.Potion;
        
        this.Usage = usage;
        if (upgradePrize != null)
        {
            this.UpgradePrize = upgradePrize;
        }

        if (refillPrize != null)
        {
            this.RefillPrize = refillPrize;
        }

        this.Refillable = refillable;
        
        this.Amount = amount;
        this.used = used;

        if (prize != null)
        {
            this.Prize = prize;
        }
        this.initialFileBackedTexture = initialFileBackedTexture;
        
    }

    public bool Upgrade()
    {
        var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        var ally = (Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId);
        
        if (itemSubType == ItemSubType.HealingPotion1 && Prize != null)
        {
            if (player.State.PlayerInventory.Gold >= Prize)
            {
                player.State.PlayerInventory.Gold -= Prize.Value;
                Prize = null;
                if (player.State.PlayerInventory.ContainsSpecific(ItemSubType.HealingPotion1))
                {
                    player.State.PlayerInventory.RemoveFromInventoryTotalByType(ItemSubType.HealingPotion1);
                    player.State.PlayerInventory.AddItem(GameGlobals._itemManager._items[ItemSubType.HealingPotion2]);
                    return true;
                }

                if (ally.AllyInventory.ContainsItem(ItemSubType.HealingPotion1))
                {
                    ally.AllyInventory.RemoveSpecificItem(ItemSubType.HealingPotion1);
                    ally.AllyInventory.AddToInventory(GameGlobals._itemManager._items[ItemSubType.HealingPotion2]);
                    return true;
                }
            }
        }
        else if (itemSubType == ItemSubType.ManaPotion1 && Prize != null)
        {
            if (player.State.PlayerInventory.Gold >= Prize)
            {
                player.State.PlayerInventory.Gold -= Prize.Value;
                Prize = null;
                if (player.State.PlayerInventory.ContainsSpecific(ItemSubType.ManaPotion1))
                {
                    player.State.PlayerInventory.RemoveFromInventoryTotalByType(ItemSubType.ManaPotion1);
                    player.State.PlayerInventory.AddItem(GameGlobals._itemManager._items[ItemSubType.ManaPotion2]);
                    return true;
                }
                if (ally.AllyInventory.ContainsItem(ItemSubType.ManaPotion1))
                {
                    ally.AllyInventory.RemoveSpecificItem(ItemSubType.ManaPotion1);
                    ally.AllyInventory.AddToInventory(GameGlobals._itemManager._items[ItemSubType.ManaPotion2]);
                    return true;
                }
            }
        }
        return false;
    }

    public void Healing()
    {
        Console.WriteLine($"{this.used}");
        var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        var ally = (Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId);
        
        if (this.used < this.Usage)
        {
            if (((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                .Health._health <
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId))
                .GetMaxHealth())
            {
                if (player.State.PlayerInventory.ContainsSpecific(ItemSubType.HealingPotion1) ||
                    player.State.PlayerInventory.ContainsSpecific(ItemSubType.HealingPotion2))
                {
                    player.Heal(this.Amount);
                    (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId) as
                        PlayerCharacter)!.TriggerHealingAnimation();
                    this.used += 1;
                    if (this.used == this.Usage)
                    {
                        this.texture = new FileBackedTexture2D(Paths.EmptyPotionTexture);
                    }
                }
            }

            if (((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State
                .Health._health <
                ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                .GetMaxHealth())
            {
                if (ally.AllyInventory.ContainsItem(ItemSubType.HealingPotion1) ||
                    ally.AllyInventory.ContainsItem(ItemSubType.HealingPotion2))
                {
                    ally.Heal(this.Amount);
                    this.used += 1;
                    if (this.used == this.Usage)
                    {
                        this.texture = new FileBackedTexture2D(Paths.EmptyPotionTexture);
                    }
                }
            }
        }
    }

    public void Refill()
    {
        this.used = 0;
        this.texture = this.initialFileBackedTexture;
        
    }

    public void ManaIncrease()
    {
        if (((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).GetMana() <
            ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
            .GetMaxMana())
        {
            if (this.used < this.Usage)
            {
                ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                    .IncreaseMana(this.Amount);
                this.used += 1;
            }
            else
            {
                this.texture = new FileBackedTexture2D(Paths.EmptyPotionTexture);
            }
        }
    }
}

public class Bomb : ItemData
{
    public int Usage { get; set; }
    public string EffectName { get; set; }
    public int Price { get; set; }
    
    public Vector2 Position { get; set; }
    
    public Rectangle Hitbox { get; set; }
    
    public int ObjectId { get; set; }
    
    [JsonConstructor]
    public Bomb() {}

    public Bomb(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize, ItemType itemType,int usage, string effectName, int price) : base(_itemSubType, _displayName, fileBackedTexture, itemSize, itemType)
    {
        base.itemType = ItemType.Bomb;
        
        this.Usage = usage;
        this.EffectName = effectName;
        this.Price = price;
    }
}

public class PotionOfLife : ItemData
{
    public int Usage { get; set; }
    public string EffectName { get; set; }
    public int Price { get; set; }
    
    [JsonConstructor]
    public PotionOfLife() {}

    public PotionOfLife(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize, ItemType itemType,int usage, string effectName, int price) : base(_itemSubType, _displayName, fileBackedTexture, itemSize, itemType)
    {
        base.itemType = ItemType.PotionOfLife;
        this.Usage = usage;
        this.EffectName = effectName;
        this.Price = price;
    }

    public void Revive()
    {
        var petObject = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId) as Pet;
        var playerObject = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId) as PlayerCharacter;
        var allyObject = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId) as Ally;

        var petStationaryHitbox = petObject!.GetSpriteStationaryEffectHitbox();
        var allyStationaryHitbox = allyObject!.GetSpriteStationaryEffectHitbox();
        var playerHitbox = playerObject!.GetSpriteHitbox();
        

        if (allyObject!.State.IsDead() && allyStationaryHitbox.Intersects(playerHitbox))
        {
            Console.WriteLine("In revive ally: ");
            allyObject.Heal(allyObject.GetInitialHealth());
            playerObject.State.PlayerInventory.RemoveFromInventoryTotal();
            allyObject.TriggerReviveAnimation(GameGlobals._gameTime);
            GameGlobals._runStatistics.AllyRevived();
        }
        
        else if (petObject!.State.IsDead() && petStationaryHitbox.Intersects(playerHitbox))
        {
            petObject.Heal(petObject.GetInitialHealth());
            playerObject.State.PlayerInventory.RemoveFromInventoryTotal();
            petObject.TriggerReviveAnimation(GameGlobals._gameTime);
        }
        
    }
}



public class Permanent : ItemData
{
    private double _elapsedTime = 0;
    public bool Available { get; set; }
    public dynamic EffectName { get; set; }
    public int? Upgrades { get; set; }
    public int Level { get; set; }
    public List<int> UpgradePrizes { get; set; }
    public List<(ItemSubType, int)> Price { get; set; }
    
    [JsonConstructor]
    public Permanent() {}

    public Permanent(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize,
        ItemType itemType,bool available, dynamic effectName, int? upgrades, int level, List<int> upgradePrizes,
        List<(ItemSubType, int)> price) : base(_itemSubType, _displayName, fileBackedTexture, itemSize, itemType)
    {
        base.itemType = ItemType.Permanent;
        
        this.Available = available;

        if (effectName != null)
        {
            this.EffectName = effectName;
        }

        if (upgrades != null)
        {
            this.Upgrades = upgrades;
        }
        
        this.Level = level;
        this.UpgradePrizes = upgradePrizes;
        this.Price = price;
    }

    public void Use(GameTime gameTime)
    {
        switch (this.itemSubType)
        {
            case ItemSubType.Map:
                //TODO Implement Logik to Open the Map Sebastian 26.01
                break;
            case ItemSubType.IceShard:
                
                foreach (var enemie in GameGlobals._gameObjectManager.GetEnemiesWithoutDarkKnight())
                {
                    float initialSpeed =
                        (GameGlobals._gameObjectManager.GetGameObjectById(enemie._id)
                                .GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as
                            MoveByVelocityComponent)!._speed;

                    Rectangle pos = new Rectangle(GameGlobals._gameObjectManager
                            .GetGameObjectById(GameGlobals._allyObjectId)._position.ToPoint(),
                        new Point(600, 600));
                    
                    if (enemie.GetAttackHitbox().Intersects(pos) && (GameGlobals._gameObjectManager.GetGameObjectById(enemie._id)
                                .GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as
                            MoveByVelocityComponent)!._speed >= 25.0f)
                    {
                        
                        if (this.Level == 0)
                        {
                            (GameGlobals._gameObjectManager.GetGameObjectById(enemie._id)
                                    .GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as
                                MoveByVelocityComponent)!._speed = 25.0f;
                        }
                        if (this.Level == 1)
                        {
                            (GameGlobals._gameObjectManager.GetGameObjectById(enemie._id)
                                    .GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as
                                MoveByVelocityComponent)!._speed = 20.0f;
                        }
                        if (this.Level == 2)
                        {
                            (GameGlobals._gameObjectManager.GetGameObjectById(enemie._id)
                                    .GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as
                                MoveByVelocityComponent)!._speed = 15.0f;
                        }
                        
                        
                    }
                    else
                    {
                        (GameGlobals._gameObjectManager.GetGameObjectById(enemie._id)
                                .GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as
                            MoveByVelocityComponent)!._speed = ((Enemy)GameGlobals._gameObjectManager.GetGameObjectById(enemie._id)).GetSpeed();
                        
                    }

                }

                break;
            case ItemSubType.SpeedRing:
                try 
                {
                    if (((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId))
                        .State.PlayerInventory._permanentObjects[0].itemSubType == ItemSubType.SpeedRing)
                    {
                        (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)
                                    .GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as
                                MoveByVelocityComponent)
                            !._speed = 2 * PlayerCharacterData.InitialSpeed;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                break;
            
            case ItemSubType.HealthNecklace:
                if (this.Level == 0)
                {
                    var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
                    player.IncreaseMaxHealth(5);
                    Console.WriteLine($"{player.GetMaxHealth()}");
                    player.Heal(player.GetMaxHealth());
                    Console.WriteLine($"{player.State.Health._health}");
                }

                if (this.Level == 1)
                {
                    var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
                    player.IncreaseMaxHealth(5);
                    player.Heal(player.GetMaxHealth());
                }

                if (this.Level == 2)
                {
                    var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
                    _elapsedTime += gameTime.ElapsedGameTime.TotalMilliseconds;

                    if (_elapsedTime >= 1000)
                    {
                        player.Heal(2);
                        _elapsedTime = 0;
                    }
                }
                
                break;
            case ItemSubType.ManaBracelet:
                if (this.Level == 0)
                {
                    var ally = (Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId);
                    ally.IncreaseMaxMana(5);
                    ally.IncreaseMana(ally.GetMaxMana());
                }
                if (this.Level == 1)
                {
                    var ally = (Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId);
                    ally.IncreaseMaxMana(5);
                    ally.IncreaseMana(ally.GetMaxMana());
                }
                break;
                
        }
    }
}

public class Map : ItemData
{
    [JsonConstructor]
    public Map() {}
    
    public Map(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize,
        ItemType itemType) : base(_itemSubType, _displayName, fileBackedTexture, itemSize, itemType)
    {
        base.itemType = ItemType.Map;
        
    }
}

public class Gold : ItemData
{
    //public int Amount { get; set; }
    [JsonConstructor]
    public Gold() {}

    public Gold(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize,
        ItemType itemType) : base(_itemSubType, _displayName, fileBackedTexture, itemSize, itemType)
    {
        base.itemType = ItemType.Gold;
        
    }
    
}

public class Runes : ItemData
{
    public bool Available { get; set; }
    public string ConnectedItem { get; set; }
    
    [JsonConstructor]
    public Runes() {}

    public Runes(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture, Vector2 itemSize,
        ItemType itemType, bool available, string connectedItem) : base(_itemSubType, _displayName, fileBackedTexture,
        itemSize, itemType)
    {
        base.itemType = ItemType.Rune;
        
        this.Available = available;
        this.ConnectedItem = connectedItem;
    }
}

public class MysticalFlower : ItemData
{
    public bool Available { get; set; }
    
    [JsonConstructor]
    public MysticalFlower() {}

    public MysticalFlower(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture,
        Vector2 itemSize,
        ItemType itemType, bool available) : base(_itemSubType, _displayName, fileBackedTexture,
        itemSize, itemType)
    {
        base.itemType = ItemType.MysticalFlower;
    }
    
    public void Use()
    {

        var playerState =
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State;
        var ally = (Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId);
        if (playerState.PlayerInventory.ContainsSpecific(ItemSubType.ManaPotion1))
        {
            if (((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).used ==
                ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).Usage)
            {
                ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).Refill();
                Console.WriteLine($"{((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).used}");
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                    .PlayerInventory.RemoveFromInventoryTotal();
                playerState.mysticalFlowerAmount--;
            }
        }
        if (playerState.PlayerInventory.ContainsSpecific(ItemSubType.ManaPotion2))
        {
            if (((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).used ==
                ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).Usage)
            {
                ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).Refill();
                Console.WriteLine($"{((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).used}");
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                    .PlayerInventory.RemoveFromInventoryTotal();
                playerState.mysticalFlowerAmount--;
            }
        }
        if (ally.AllyInventory.ContainsItem(ItemSubType.ManaPotion1))
        {
            if (((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).used ==
                ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).Usage)
            {
                ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).Refill();
                Console.WriteLine($"{((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).used}");
                ally.AllyInventory.RemoveSpecificItem(ItemSubType.MysticalFlower);
                playerState.mysticalFlowerAmount--;
            }
        }
        if (ally.AllyInventory.ContainsItem(ItemSubType.ManaPotion2))
        {
            if (((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).used ==
                ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).Usage)
            {
                ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).Refill();
                Console.WriteLine($"{((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).used}");
                ally.AllyInventory.RemoveSpecificItem(ItemSubType.MysticalFlower);
                playerState.mysticalFlowerAmount--;
            }
        }
    }
}

public class Key : ItemData
{
    [JsonConstructor]
    public Key() {}

    public Key(ItemSubType _itemSubType, string _displayName, FileBackedTexture2D fileBackedTexture,
        Vector2 itemSize,
        ItemType itemType) : base(_itemSubType, _displayName, fileBackedTexture,
        itemSize, itemType)
    {
        base.itemType = ItemType.Key;
    }
    
}