using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Spells.DarkKnightSpells;

internal static class DarkBeamSpellData
{
    public const float InitialDamage = 0.5f;
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D("");
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.DarkBeamLayeredTextures);


    public static readonly Rectangle AttackHitbox = new Rectangle(0, 0, 64, 96);
    public static readonly Point OffsetToBeam = new Point(64, 50);
    public const int SpellRadius = 100;
    public static int NumberOfBeams = 3;

    public static readonly int[] DamageFrames = [4, 8, 12];
}


public class DarkBeamSpell: GameObject, ISpell, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public float SpellManaCost { get; set; }
    public float SpellDamage { get; set; }
    
    public DarkBeamSpell()
    {
        _objectType = GameObjectType.Spell;
        SpellDamage = DarkBeamSpellData.InitialDamage;
        
        AddComponent(
            new DarkBeamDrawComponent(
                DarkBeamSpellData.LayeredTextures, 
                DarkBeamSpellData.ScalingVector)
            );
        
        AddComponent(
            new CollisionComponent(
                Rectangle.Empty,
                Rectangle.Empty,
                Point.Zero)
            );
        
    }

    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToCharacters(SpellDamage, GetAttackHitbox());

    }

    
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}

    public FileBackedTexture2D GetSpellIcon()
    {
        return DarkBeamSpellData.SpellIcon;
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