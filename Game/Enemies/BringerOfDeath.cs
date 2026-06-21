using System;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Managers;
using TheDarkKnight.Game.Components.Collision;
using System.Collections.Generic;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Objects;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Spells.BringerOfDeathSpells;


namespace TheDarkKnight.Game.Enemies;

internal static class BringerOfDeathData
{
    public const float InitialHealth = 12.0f;
    public const float InitialSpeed = 45f;
    public static Random RandomValue = new Random();
    
    public static Rectangle Hitbox = new Rectangle(0, 0, 90, 95);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 80, 95);
    public static Point HitboxOffset = new Point(77, 70);
    
    public static Vector2 ScalingVector = new Vector2(1.5f, 1.5f);
    public static readonly Dictionary<string, FileBackedTexture2D> BringerOfDeathLayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.BringerOfDeathLayeredTextures);
    
    public const float HealthUpdateInterval = 0.7f;
    public static Vector2 HealthDimensions = new Vector2(60.0f, 10.0f);
    public static Vector2 HealthOffsetToOwner = new Vector2(HitboxOffset.X, HitboxOffset.Y) + new Vector2(35.0f, -8.0f);
    
    public static Color HealthColor = Color.Red;
    public static Color HealthLosingColor = Color.Orange;

}


public class BringerOfDeath: Enemy
{

    public event EventHandler<GameTime> DeathHandSpellAnimation;
    public event EventHandler<GameTime> DeathCrystalSpellAnimation;
    public Dictionary<string, int> Spells;
    
    [JsonConstructor]
    public BringerOfDeath() {}

    // Hacky: We need a non-empty Constructor so we can have a empty defaultConstructor for serializiation to work
    public BringerOfDeath(Vector2 spawnPosition) : base(spawnPosition)
    {
        Spells = new Dictionary<string, int>();
        
        SetInitialHealth(BringerOfDeathData.InitialHealth);
        AddSpells();
        
        AddComponent(new MoveTowardsPlayerPathfindingComponent());
        
        AddComponent(
            new MoveByVelocityComponent(
                BringerOfDeathData.InitialSpeed
                )
            );
        
        AddComponent(
            new BringerOfDeathDrawComponent(
                    BringerOfDeathData.BringerOfDeathLayeredTextures,
                    BringerOfDeathData.ScalingVector
                )
            );
        
        AddComponent(
            new CollisionComponent(
                BringerOfDeathData.Hitbox,
                BringerOfDeathData.AttackHitbox,
                BringerOfDeathData.HitboxOffset
                )
            );
        
        AddComponent(
            new HealthBarDrawComponent(
                BringerOfDeathData.HealthUpdateInterval,
                BringerOfDeathData.HealthDimensions,
                BringerOfDeathData.HealthOffsetToOwner,
                BringerOfDeathData.HealthColor,
                BringerOfDeathData.HealthLosingColor
                )
            );
        
        AddComponent(new BringerOfDeathBehaviorComponent());
    }


    private void AddSpells()
    {
        for (var i = 0; i < DeathHandSpellData.NumberOfProjectiles; i++)
        {
            var deathHandSpell = new DeathHandSpell();
            GameGlobals._gameObjectManager.AddGameObject(deathHandSpell);
            EquipSpell("death_hand_" + i, deathHandSpell);
            DeathHandSpellAnimation += deathHandSpell.TriggerAnimation;
        }

        var deathCrystalSpell = new DeathCrystalSpell();
        GameGlobals._gameObjectManager.AddGameObject(deathCrystalSpell);
        EquipSpell("death_crystal", deathCrystalSpell);
        DeathCrystalSpellAnimation += deathCrystalSpell.TriggerAnimation;
    }
    
    
    private void EquipSpell(string spellName, GameObject spell)
    {
        Spells.TryAdd(spellName, spell._id);
    }
    
    public void TriggerRandomSpell(GameTime gameTime)
    { 
        if (BringerOfDeathData.RandomValue.NextSingle() < 0.5)
        {
            TriggerDeathCrystalAnimation(this, gameTime);
        }
        else
        {
            TriggerDeathHandSpellAnimation(this, gameTime);
        }
    }
    
    private void TriggerDeathHandSpellAnimation(object sender, GameTime gameTime)
    {
        DeathHandSpellAnimation?.Invoke(sender, gameTime);
    }

    private void TriggerDeathCrystalAnimation(object sender, GameTime gameTime)
    {
        DeathCrystalSpellAnimation?.Invoke(sender, gameTime);
    }

    public override void OnReload()
    {
        foreach ((var spellName, var spellId) in Spells){
            switch (spellName[..10]) {
                case "death_hand":
                    var deathHandSpell = (DeathHandSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    DeathHandSpellAnimation += deathHandSpell.TriggerAnimation;
                    break;
                case "death_crys":
                    var deathCrystalSpell = (DeathCrystalSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    DeathCrystalSpellAnimation += deathCrystalSpell.TriggerAnimation;
                    break;
                default:
                    Console.WriteLine($"Error SpellName is not Recognised: {spellName} with Id: {spellId}");
                    break;
            }
            
        }
    }
}