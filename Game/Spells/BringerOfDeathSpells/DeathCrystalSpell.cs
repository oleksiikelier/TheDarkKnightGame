using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Spells.BringerOfDeathSpells;

internal static class DeathCrystalSpellData
{
    public static Vector2 ScalingVector = new Vector2(2f, 2f);

    public static Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.DeathCrystalSpellLayeredTextures);

    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D("");
    public const int SpellRadius = 150;
    public static Point HitboxSize = new Point(144, 144);

    public static Point OffsetToDeathCrystal = new Point(144, 77);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 144, 144);
}

public class DeathCrystalSpell: GameObject, ISpell, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public float SpellManaCost { get; set; }
    public float SpellDamage { get; set; }
    
    public DeathCrystalSpell()
    {
        _objectType = GameObjectType.Spell;
        SpellDamage = 0.5f;

        AddComponent(
            new DeathCrystalDrawComponent(
                DeathCrystalSpellData.LayeredTextures,
                DeathCrystalSpellData.ScalingVector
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
        (this as IDamageDealer).DealDamageToCharacters(SpellDamage, GetAttackHitbox());
    }    
    
    public void UpdatePosition(Vector2 position)
    {
        _position = position;
    }
    
    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public FileBackedTexture2D GetSpellIcon()
    {
        return DeathCrystalSpellData.SpellIcon;
    }
    
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}

}