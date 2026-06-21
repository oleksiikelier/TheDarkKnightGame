using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Spells.BringerOfDeathSpells;


internal static class DeathHandSpellData
{
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D("");
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.DeathHandSpellLayeredTextures);

    public const int SpellRadius = 128;
    public static int NumberOfProjectiles = 2;

    public static readonly Rectangle AttackHitbox = new Rectangle(0, 0, 64, 128);
    public static readonly Point OffsetToDeathHand = new Point(170, 64);
}


public class DeathHandSpell: GameObject, ISpell, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public float SpellManaCost { get; set; }
    public float SpellDamage { get; set; }
    public DeathHandSpell()
    {
        _objectType = GameObjectType.Spell;
        SpellDamage = 0.5f;
        
        AddComponent(
            new DeathHandDrawComponent(
                DeathHandSpellData.LayeredTextures,
                DeathHandSpellData.ScalingVector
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
    
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}

    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToCharacters(SpellDamage, GetAttackHitbox());
    }
    
    public FileBackedTexture2D GetSpellIcon()
    {
        return DeathHandSpellData.SpellIcon;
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