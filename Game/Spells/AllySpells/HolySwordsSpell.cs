using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers;
using System.Text.Json.Serialization;

namespace TheDarkKnight.Game.Spells.AllySpells;


internal static class HolySwordsSpellData
{
    public const float InitialSpellDamage = 3f; 
    public const float SearchRadius = 256f;
    public static readonly int[] DamageFrames = [2, 4, 6];
    
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D(Paths.AllyHolySwordsSpellIcon);
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures = 
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.AllyHolySwordsSpellLayeredTextures);

    public static Vector2 CenterOffset = new Vector2(193, 112);
    public static Vector2 AfterEffectOffset = new Vector2(48, 48);
    public static Vector2 OffsetForAfterEffect = CenterOffset / 2 + AfterEffectOffset;

    public static Point AfterEffectHitboxSize = new Point(96, 96);
    public static Point OffsetToSpell = new Point(0, 80);
    public static Point SpellHitboxSize = new Point(384, 113);
    
}


public class HolySwordsSpell: GameObject, ISpell, ISpellEffect, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public const float SpellManaCost = 1f;
    public float SpellDamage { get; set; }
    
    public Dictionary<string, int> Effects { get; set; }
    [JsonIgnore]
    public EventHandler<GameTime> SpellEffectAnimation {get; set;}
    
    public HolySwordsSpell()
    {
        _objectType = GameObjectType.Spell;
        Effects = new Dictionary<string, int>();
        
        AddComponent(
            new HolySwordsDrawComponent(
                HolySwordsSpellData.LayeredTextures,
                HolySwordsSpellData.ScalingVector
                )
            );
        
        AddComponent(
            new CollisionComponent(
                Rectangle.Empty, 
                Rectangle.Empty,
                Point.Zero
                )
            );
    }

    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToEnemies(
            HolySwordsSpellData.InitialSpellDamage, 
            GetAttackHitbox(), 
            HolySwordsSpellData.SearchRadius
            );
    }
    
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}
    
    public FileBackedTexture2D GetSpellIcon()
    {
        return HolySwordsSpellData.SpellIcon;
    }
    
    public void UpdatePosition(Vector2 position)
    {
        _position = position;
    }
    
    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void TriggerSpellEffectAnimation(object sender, GameTime gameTime)
    {
        SpellEffectAnimation?.Invoke(sender, gameTime);
    }

    public override void OnReload()
    {
        foreach (var effect in Effects) {
            SpellEffectAnimation += ((SpellEffect)GameGlobals._gameObjectManager.GetGameObjectById(effect.Value)).TriggerAnimation;
        }
    }
}