using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Interfaces;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Components;
using TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;
using TheDarkKnight.Game.Spells.AllySpells;
using TheDarkKnight.Game.Components.Behavior.StateMachine;

namespace TheDarkKnight.Game.Character;

internal static class AllyData
{
    public static Vector2 ScalingVector = new Vector2(1.5f, 1.5f);
    public const int InitialHealth = 10;
    public const float InitialSpeed = 65f;
    public const float InitialMaxMana = 10f;

    public static Dictionary<string, FileBackedTexture2D> AllyLayeredTextures = 
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.AllyLayeredTextures);

    public static Rectangle Hitbox = new Rectangle(0, 0, 60, 70);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 40, 80);
    public static Point Offset = new Point(120, 75);
    
}
public class Ally : GameObject, IDamageable
{
    public PlayerStateComponent State { get; set; }
    public AllyInventory AllyInventory { get; set; }
    
    
    /// <summary>
    /// Dictionary of String to GameObjects, but through their Object Id
    /// </summary>
    public Dictionary<string, int> Spells;

    public event EventHandler<GameTime> FireSpellAnimation;
    public event EventHandler<GameTime> HolySwordsSpellAnimation;
    public event EventHandler<GameTime> IceSpikesSpellAnimation;
    public event EventHandler<GameTime> HealingSpellAnimation;
    

    [JsonInclude] private float _mana;
    [JsonInclude] private float _maxMana;
    [JsonInclude] private float _maxHealth;
    
    [JsonConstructor]
    public Ally()
    {
    }

    public Ally(Vector2 startPosition) : base(startPosition)
    {
        _objectType = GameObjectType.Ally;
        _mana = AllyData.InitialMaxMana;
        _maxMana = AllyData.InitialMaxMana;
        _maxHealth = AllyData.InitialHealth;
        Spells = new Dictionary<string, int>();
        AllyInventory = new AllyInventory();
        AddSpells();
        
        // Initialize State Component with a specific initial health value
        State = new PlayerStateComponent(AllyData.InitialHealth, 0f, 0f); // Example initial health value
        
        AddComponent(new MoveTowardsPlayerPathfindingComponent());

        AddComponent(
            new MoveByVelocityComponent(
                AllyData.InitialSpeed
            )
        );

        AddComponent(new AllyDrawComponent(
            AllyData.AllyLayeredTextures,
            AllyData.ScalingVector
        ));

        AddComponent(
            new CollisionComponent(
                AllyData.Hitbox,
                AllyData.AttackHitbox,
                AllyData.Offset
            )
        );
        
        AddComponent(new AllyStateMachine());
    }

    public void AddSpells()
    {
        FireSpell fireSpell = new FireSpell();
        GameGlobals._gameObjectManager.AddGameObject(fireSpell);
        EquipSpell("fire_spell", fireSpell);
        FireSpellAnimation += fireSpell.TriggerAnimation;

        HolySwordsSpell holySwordsSpell = new HolySwordsSpell();
        GameGlobals._gameObjectManager.AddGameObject(holySwordsSpell);
        EquipSpell("holy_swords", holySwordsSpell);
        HolySwordsSpellAnimation += holySwordsSpell.TriggerAnimation;

        IceSpikesSpell iceSpikesSpell = new IceSpikesSpell();
        GameGlobals._gameObjectManager.AddGameObject(iceSpikesSpell);
        EquipSpell("ice_spikes", iceSpikesSpell);
        Console.WriteLine("Added the Ice Spell");
        IceSpikesSpellAnimation += iceSpikesSpell.TriggerAnimation;

        HealingSpell healingSpell = new HealingSpell();
        GameGlobals._gameObjectManager.AddGameObject(healingSpell);
        EquipSpell("healing_spell", healingSpell);
        HealingSpellAnimation += healingSpell.TriggerAnimation;
    }
    
    public void EquipSpell(string spellName, GameObject spell)
    {
        Spells.TryAdd(spellName, spell._id);
    }

    public void TriggerFireSpellAnimation(object sender, GameTime gameTime)
    {
        FireSpellAnimation?.Invoke(sender, gameTime);
    }

    public void TriggerHolySwordsSpellAnimation(object sender, GameTime gameTime)
    {
        HolySwordsSpellAnimation?.Invoke(sender, gameTime);
    }

    public void TriggerIceSpikesSpellAnimation(object sender, GameTime gameTime)
    {
        IceSpikesSpellAnimation?.Invoke(sender, gameTime);
    }

    public void TriggerHealingSpellAnimation(object sender, GameTime gameTime)
    {
        HealingSpellAnimation?.Invoke(sender, gameTime);
    }

    public void TriggerAllyFireSpellCasting(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }
    
    public void TriggerAllyHolySwordsSpellCasting(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void TriggerAllyIceSpellCasting(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }
    
    public void TriggerAllyHealingSpellCasting(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void TriggerReviveAnimation(GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }
    
    public void TriggerDamageAnimation(GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    /// <summary>
    /// Applies damage to the ally and checks if it is dead.
    /// </summary>
    /// <param name="damage">The amount of damage to apply.</param>
    public void TakeDamage(float damage)
    {
        State.DecreaseHealth(damage);
    }

    public float GetInitialHealth()
    {
        return _maxHealth;
    }

    /// <summary>
    /// Heals the ally by a specified amount.
    /// </summary>
    /// <param name="amount">The amount of health to restore.</param>
    public void Heal(float amount)
    {
        State.Health.IncreaseHealth(amount);
    }
    
    /// <summary>
    /// Increases mana of the ally. mana is capped at Ally._maxMana
    /// </summary>
    /// <param name="amount">int: amount of mana to restore</param>
    public void IncreaseMana(float amount)
    {
        _mana += amount;
        if (_mana > _maxMana)
        {
            _mana = _maxMana;
        }
    }

    public void IncreaseMaxMana(float amount)
    {
        _maxMana += amount;
    }

    public float GetMaxMana()
    {
        return _maxMana;
    }

    public float GetMana()
    {
        return _mana;
    }

    public float GetMaxHealth()
    {
        return _maxHealth;
    }

    /// <summary>
    /// Tries to decrease mana of the ally. Mana will ONLY be decreased if available mana >= amount.
    /// If I decrease the mana I return True, else I return False
    /// </summary>
    /// <param name="amount">amount by which mana should be decreases</param>
    /// <returns>True if decrease granted, False if decrease denied</returns>
    public bool DecreaseMana(float amount)
    {
        if (_mana < amount) return false;
        
        _mana -= amount;
        GameGlobals._runStatistics.AddManaSpent(amount);
        return true;
    }

    public float CurrentMana()
    {
        return _mana;
        
    }

    public float MaxMana()
    {
        return _maxMana;
    }

    public override void OnReload()
    {
        foreach ((var spellName, var spellId) in Spells){
            switch (spellName) {
                case "fire_spell":
                    var fireSpell = (FireSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    FireSpellAnimation += fireSpell.TriggerAnimation;
                    break;
                case "holy_swords":
                    var holySwordsSpell = (HolySwordsSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    HolySwordsSpellAnimation += holySwordsSpell.TriggerAnimation;
                    break;
                case "ice_spikes":
                    var iceSpikeSpell = (IceSpikesSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    IceSpikesSpellAnimation += iceSpikeSpell.TriggerAnimation;
                    break;
                case "healing_spell":
                    var healingSpellSpell = (HealingSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    HealingSpellAnimation += healingSpellSpell.TriggerAnimation;
                    break;
                default:
                    Console.WriteLine($"Error SpellName is not Recognised: {spellName} with Id: {spellId}");
                    break;
            }
            
        }
    }
}
