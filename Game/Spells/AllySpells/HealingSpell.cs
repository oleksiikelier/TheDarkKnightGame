using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Game.Spells.AllySpells;


internal static class HealingSpellData
{
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D(Paths.AllyHealingSpellIcon);
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures = 
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.AllyHealingSpellLayeredTextures);

    // Usually center is X/2, Y/2, but since we are scaling our animation frames by 2 center is X,Y.
    public static Vector2 CenterOffset = new Vector2(193, 112);
    
    public static Point HitboxSize = new Point(200, 170);
    public static Point EffectOffset = new Point(100, 32);

}


public class HealingSpell: GameObject, ISpell
{
    public float SpellCooldown { get; set; }
    public const float SpellManaCost = 1f;
    public float SpellDamage { get; set; }
    
    public int HealthRegeneration { get; set; }
    public HealingSpell()
    {
        _objectType = GameObjectType.Spell;
        HealthRegeneration = 1;
        
        AddComponent(
            new HealingSpellDrawComponent(
                HealingSpellData.LayeredTextures,
                HealingSpellData.ScalingVector
            )
        );
        
        AddComponent(
            new CollisionComponent(
                Rectangle.Empty, 
                Rectangle.Empty,
                HealingSpellData.EffectOffset
            )
        );
    }
    
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}
    
    public FileBackedTexture2D GetSpellIcon()
    {
        return HealingSpellData.SpellIcon;
    }
    
    public void UpdatePosition(Vector2 position)
    {
        _position = position;
    }

    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }
}