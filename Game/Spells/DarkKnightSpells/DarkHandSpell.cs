using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Spells.DarkKnightSpells;

internal static class DarkHandSpellData
{
    public const float InitialDamage = 0.5f;
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D("");
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.DarkHandLayeredTextures);

    public static readonly Vector2 RightOffset = new Vector2(0, -50);
    public static readonly Vector2 LeftOffset = new Vector2(-125, -50);

    public static readonly Rectangle AttackHitbox = new Rectangle(0, 0, 100, 80);
    public static readonly Point OffsetToHand = new Point(110, 50);
    
    public static readonly int[] DamageFrames = [6, 12];
}


public class DarkHandSpell: GameObject, ISpell, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public float SpellDamage { get; set; }
    
    public DarkHandSpell()
    {
        _objectType = GameObjectType.Spell;
        SpellDamage = DarkHandSpellData.InitialDamage;
        
        AddComponent(
            new DarkHandDrawComponent(
                DarkHandSpellData.LayeredTextures,
                DarkHandSpellData.ScalingVector
                )
        );
        
        AddComponent(
            new CollisionComponent(
                Rectangle.Empty,
                Rectangle.Empty,
                Point.Zero)
        );
        
    }

    public FileBackedTexture2D GetSpellIcon()
    {
        return DarkHandSpellData.SpellIcon;
    }
    
    public void UpdateSpiteEffect(SpriteEffects spriteEffect)
    {
        (GetComponentByType(GameObjectComponentType.DrawComponent) as LayeredDrawComponent)!.SpriteEffect = spriteEffect;
    }
    public void UpdatePosition(Vector2 position)
    {
        _position = position;
    }
    
    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }
    
    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToCharacters(SpellDamage, GetAttackHitbox());
        
    }
}