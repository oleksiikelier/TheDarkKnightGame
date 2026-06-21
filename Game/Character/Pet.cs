using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Game.Components.Collision;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.PetDrawComponent;
using TheDarkKnight.Game.Spells.PetSpells;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Game.Character;


internal static class PetData
{
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static Dictionary<string, FileBackedTexture2D> PetLayeredTextures =
        new Dictionary<string, FileBackedTexture2D>(
            FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.PetLayeredTextures)
        );
    
    public const float InitialSpeed = 105f;
    public const float InitialHealth = 20f;
    public const float InitialHealthRegeneration = 0.2f;
    public const float RegenerationInverval = 1f;
    public const float InitialAttackDamage = 2.5f;
    
    public static Rectangle Hitbox = new Rectangle(0, 0, 64, 64);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 64, 80);
    public static  Point Offset = new Point(32, 32);
    
    public static float HealthUpdateInterval = 0.7f;
    public static Vector2 HealthDimensions = new Vector2(60.0f, 10.0f);
    public static Vector2 HealthOffsetToOwner = new Vector2(Offset.X, Offset.Y) + new Vector2(40.0f, -8.0f);
    
    public static Color HealthColor = Color.Red;
    public static Color HealthLosingColor = Color.Orange;
    
}


public class Pet : GameObject, IDamageable, IDamageDealer
{
    public event EventHandler<GameTime> EarthSpikesSpellAnimation; 
    public Dictionary<string, int> Spells;
    public PlayerStateComponent State { get; set; }
    public int? Price = 45;

    public bool IsArmored;
    private float _maxHealth;

    
    [JsonConstructor] public Pet() {}

    public Pet(Vector2 spawnPoint) : base(spawnPoint)
    {
        _objectType = GameObjectType.Pet;
        Spells = new Dictionary<string, int>();
        IsArmored = false;
        _maxHealth = AllyData.InitialHealth;
        AddSpells();
        
        State = new PlayerStateComponent(PetData.InitialHealth, 1, PetData.InitialAttackDamage);
        
        AddComponent(new MoveTowardsPlayerPathfindingComponent());
        AddComponent(new MoveByVelocityComponent(PetData.InitialSpeed));
        
        AddComponent(new PetDrawComponent(
            PetData.PetLayeredTextures,
            PetData.ScalingVector
            ));
        
        AddComponent(
            new CollisionComponent(
                PetData.Hitbox,
                PetData.AttackHitbox,
                PetData.Offset
                )
            );
        
        AddComponent(
            new HealthBarDrawComponent(
                PetData.HealthUpdateInterval,
                PetData.HealthDimensions,
                PetData.HealthOffsetToOwner,
                PetData.HealthColor,
                PetData.HealthLosingColor));
        
        AddComponent(new PetStateMachine());
    }
    
    private void AddSpells()
    {
        
        EarthSpikesSpell leftEarthSpikesSpell = new EarthSpikesSpell();
        leftEarthSpikesSpell.UpdateSpiteEffect(SpriteEffects.None);
        GameGlobals._gameObjectManager.AddGameObject(leftEarthSpikesSpell);
        EquipSpell("left_earth_spikes_spell", leftEarthSpikesSpell);
        EarthSpikesSpellAnimation += leftEarthSpikesSpell.TriggerAnimation;
        
        EarthSpikesSpell rightEarthSpikesSpell = new EarthSpikesSpell();
        rightEarthSpikesSpell.UpdateSpiteEffect(SpriteEffects.FlipHorizontally);
        GameGlobals._gameObjectManager.AddGameObject(rightEarthSpikesSpell);
        EquipSpell("right_earth_spikes_spell", rightEarthSpikesSpell);
        EarthSpikesSpellAnimation += rightEarthSpikesSpell.TriggerAnimation;
    }
    
    public void EquipSpell(string spellName, GameObject spell)
    {
        Spells.TryAdd(spellName, spell._id);
    }

    public void TriggerEarthSpikesSpellAnimation(object sender, GameTime gameTime)
    {
        EarthSpikesSpellAnimation?.Invoke(sender, gameTime);
    }

    public void TriggerPetAttackAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }
    
    public void TriggerPetSpellCastingAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void TriggerPetArmorBreakAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void TriggerPetArmorEquipAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    /// <summary>
    /// Drawing all the pet abilities in the Backpack
    /// </summary>
    /// <param name="spriteBatch"></param>
    /// <param name="icon"></param>
    /// <param name="spellSlotTexture"></param>
    /// <param name="graphics"></param>
    public void DrawSpells(SpriteBatch spriteBatch, Rectangle icon, Texture2D slotTexture,Texture2D[] spellTextures, GraphicsDeviceManager graphics)
    {
        // size of one slot
        var slot = new Rectangle(0, 0, icon.Width, icon.Height);
        
        // all positions around Icons
        var spell = Hud.Positioning(slot, HudPosition.LeftOf, icon, 76, graphics);
        spriteBatch.Draw(slotTexture, spell, Color.White);
        Hud.DrawInBackground(spriteBatch, spell, 0.5f, spellTextures[0], 0.5f);
        
        var basicAttack = Hud.Positioning(slot, HudPosition.BelowOf, spell, 76, graphics);
        spriteBatch.Draw(slotTexture, basicAttack, Color.White);
        Hud.DrawInBackground(spriteBatch, basicAttack, 0.5f, spellTextures[1], 0.5f);
        
        var armor = Hud.Positioning(slot, HudPosition.RightOf, icon, 76, graphics);
        spriteBatch.Draw(slotTexture, armor, Color.White);
        Hud.DrawInBackground(spriteBatch, armor, 0.5f, spellTextures[2], 0.5f);
        
        var healing = Hud.Positioning(slot, HudPosition.BelowOf, armor,76, graphics);
        spriteBatch.Draw(slotTexture, healing, Color.White);
        Hud.DrawInBackground(spriteBatch, healing, 0.5f, spellTextures[3], 0.5f);
        
    }
    
    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToEnemies(PetData.InitialAttackDamage, GetAttackHitbox(), 96);
    }

    
    /// <summary>
    /// Applies damage to the ally and checks if it is dead.
    /// </summary>
    /// <param name="damage">The amount of damage to apply.</param>
    public void TakeDamage(float damage)
    {
        State.DecreaseHealth(IsArmored ? damage / 2f: damage);
    }
    
    public void Heal(float amount)
    {
        State.Health.IncreaseHealth(amount);
    }
    
    public float GetInitialHealth()
    {
        return _maxHealth;
    }

    public void TriggerDamageAnimation(GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void TriggerReviveAnimation(GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    
    public override void OnReload()
    {
        foreach (var spellId in Spells){
            var spell = (EarthSpikesSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId.Value);
            EarthSpikesSpellAnimation += spell.TriggerAnimation;
        }
    }
}