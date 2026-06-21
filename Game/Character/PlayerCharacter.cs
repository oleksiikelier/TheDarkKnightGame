using TheDarkKnight.Objects;
using TheDarkKnight.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Managers;
using TheDarkKnight.Game.Components;
using TheDarkKnight.Game.Components.Drawing.PlayerDrawComponents;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Game.Character;


internal static class PlayerCharacterData
{
    public static readonly Vector2 ScalingVector = new Vector2(1.5f, 1.5f);
    public static float InitialSpeed = 150f;
    public const float InitialHealth = 10;
    public const float InitialAttackDamage = 1;
    public static readonly Rectangle Hitbox = new Rectangle(0, 0, 40, 75);
    public static readonly Rectangle AttackHitbox = new Rectangle(0, 0, 50, 90);
    public static readonly Point Offset = new Point(75, 20);

    public static readonly Dictionary<string, FileBackedTexture2D> PlayerCharacterLayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.PlayerLayeredTexturesFolder);

    public const int SearchRadius = 128;
}


/// <summary>
///     This class represents player character.
/// </summary>
public class PlayerCharacter : GameObject, IDamageable, IDamageDealer
{
    public PlayerStateComponent State { get; set; } 
    
    private bool _invincible; // for 'godmode' debug option
    
    // This doesn't belong in here, but, it's a save place for it to be saved and I can easily access it, so whatever
    public Dictionary<ItemSubType, Sale> saleState = new()
    {
        {ItemSubType.WyvernSlayer, Sale.buyable},
        {ItemSubType.Dagger, Sale.upgradable},
        {ItemSubType.KnightSword, Sale.upgradable},
        {ItemSubType.BattleAxe, Sale.upgradable},
        {ItemSubType.Flail, Sale.upgradable},
        
        {ItemSubType.PotionOfLife, Sale.buyable},
        {ItemSubType.HealingPotion1, Sale.upgradable},
        {ItemSubType.ManaPotion1, Sale.upgradable},
        {ItemSubType.Firebird, Sale.buyable},
        {ItemSubType.HolySwords, Sale.buyable},

        {ItemSubType.Bomb, Sale.buyable},
        {ItemSubType.IceShard, Sale.buyable},
        {ItemSubType.SpeedRing, Sale.buyable},
        {ItemSubType.HealthNecklace, Sale.buyable},
        {ItemSubType.ManaBracelet, Sale.buyable}
    };

    public Dictionary<ItemSubType, int> levelState = new()
    {
        { ItemSubType.WyvernSlayer, 0 },
        { ItemSubType.Dagger, 0 },
        { ItemSubType.KnightSword, 0 },
        { ItemSubType.BattleAxe, 0 },
        { ItemSubType.Flail, 0 },
        { ItemSubType.IceShard, 0 },
        { ItemSubType.SpeedRing, 0 },
        { ItemSubType.HealthNecklace, 0 },
        { ItemSubType.ManaBracelet, 0 }
    };
    
    [JsonConstructor] public PlayerCharacter() {}
    
    public PlayerCharacter(Action<GameState> setGameState)
    {
        _objectType = GameObjectType.Player;
        State = new PlayerStateComponent(
            PlayerCharacterData.InitialHealth,
            1.0f,
            PlayerCharacterData.InitialAttackDamage
            );
        
        AddComponent(
            new PlayerMovementInputComponent()
            );

        var playerMovement = new MoveByVelocityComponent(PlayerCharacterData.InitialSpeed);
        AddComponent(playerMovement);
        
        AddComponent(new PlayerDrawComponent(
            PlayerCharacterData.PlayerCharacterLayeredTextures,
            PlayerCharacterData.ScalingVector,
            setGameState
        ));
        
        AddComponent(
            new CollisionComponent(
                PlayerCharacterData.Hitbox,
                PlayerCharacterData.AttackHitbox,
                PlayerCharacterData.Offset
                )
            );
    }

    public override void Initialize() {
        
        const int speedFactor = 2;
        const int damageFactor = 100;
        
        GameGlobals._debugConsole.Add(
            "speedup", 
            "Increases Player Speed", 
            () => (
                    GameGlobals.
                    _gameObjectManager.
                    GetGameObjectById(_id).
                    GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as MoveByVelocityComponent)!.
                    _speed = speedFactor * PlayerCharacterData.InitialSpeed
            );
        
        GameGlobals._debugConsole.Add(
            "damageup",
            "Increases player damage by 100",
            () =>
                (GameGlobals._gameObjectManager.GetGameObjectById(_id) as PlayerCharacter)!.State.AddDamage(damageFactor)
        );

        GameGlobals._debugConsole.Add(
            "damagereset",
            "Resets player damage",
            () =>
                (GameGlobals._gameObjectManager.GetGameObjectById(_id) as PlayerCharacter)!.State.AddDamage(-damageFactor)
            );
        
        
        GameGlobals._debugConsole.Add(
            "speedreset",
            "Resets Player Speed",  
            () => (
                    GameGlobals.
                    _gameObjectManager.
                    GetGameObjectById(_id).
                    GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as MoveByVelocityComponent)!.
                    _speed = PlayerCharacterData.InitialSpeed
            );
        GameGlobals._debugConsole.Add(
            "AddHealth", "Adds n health until maximum", (count) =>
            {((PlayerCharacter)GameGlobals.
                _gameObjectManager.
                GetGameObjectById(_id)).State.Health.IncreaseHealth(count);});
        
        GameGlobals._debugConsole.Add(
            "SubHealth", "Substracts n health until minimum", (count) =>
            {((PlayerCharacter)GameGlobals.
                _gameObjectManager.
                GetGameObjectById(_id)).State.Health.DecreaseHealth(count);});
        
        GameGlobals._debugConsole.Add(
            "Godmode", "Toggle Invincibility of the Player Character", () => _invincible = !_invincible );
    }
    
    public void TakeDamage(float damage)
    {
        if (_invincible) return;
        State.DecreaseHealth(damage);
        GameGlobals._runStatistics.AddDamageTaken(damage);
    }

    public void Heal(float amount)
    {
        State.Health.IncreaseHealth(amount);
        Console.WriteLine($"Player healed by {amount}. Current health: {State.Health._health}");
    }

    public void IncreaseMaxHealth(float amount)
    {
        State.Health.IncreaseMaxHealth(amount);
    }

    public float GetMaxHealth()
    {
        return State.Health._maxHealth;
    }

    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToEnemies(State.AttackDamage, GetAttackHitbox(), PlayerCharacterData.SearchRadius);
    }
    
    
    public void TriggerDamageAnimation(GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void TriggerHealingAnimation()
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(GameGlobals._gameTime);
    }

    public override void OnReload()
    {
        // set the ItemManager global
        GameGlobals._itemManager = State.PlayerInventory.ItemManager;
    }
}