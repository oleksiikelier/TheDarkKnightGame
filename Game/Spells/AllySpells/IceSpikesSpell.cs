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


internal static class IceSpikesSpellData
{
    public const float InitialSpellDamage = 1.5f;
    public const float SearchRadius = 256;
    public static readonly int[] DamageFrames = [2, 4, 6];

    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D(Paths.AllyIceSpikesSpellIcon);
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures = 
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.AllyIceSpikesSpellLayeredTextures);

    public static Vector2 CenterOffset = new Vector2(193, 112);
    public static Vector2 OffsetForAfterEffect = CenterOffset / 2 + new Vector2(64, 64);
    public static Point AfterEffectHitboxSize = new Point(64, 64);

    public static Point OffsetToSpell = new Point(0, 80);
    public static Point SpellHitboxSize = new Point(384, 112);
    
}


public class IceSpikesSpell: GameObject, ISpell, ISpellEffect, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public const float SpellManaCost = 1f;
    public float SpellDamage { get; set; }
    
    public Dictionary<string, int> Effects { get; set; }
    [JsonIgnore]
    public EventHandler<GameTime> SpellEffectAnimation {get; set;}
    
    public IceSpikesSpell()
    {
        _objectType = GameObjectType.Spell;
        Effects = new Dictionary<string, int>();
        
        AddComponent(
            new IceSpikesDrawComponent(
                IceSpikesSpellData.LayeredTextures,
                IceSpikesSpellData.ScalingVector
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
            IceSpikesSpellData.InitialSpellDamage, 
            GetAttackHitbox(), 
            IceSpikesSpellData.SearchRadius);
    }
    
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}
    
    public FileBackedTexture2D GetSpellIcon()
    {
        return IceSpikesSpellData.SpellIcon;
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