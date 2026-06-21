using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers;


namespace TheDarkKnight.Game.Spells.AllySpells;


internal static class FireSpellData
{
    public const float FlyingSpeed = 10f;
    public const float MaxFlyingDistance = 512f;
    public const float InitialSpellDamage = 5.0f;
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D(Paths.AllyFireSpellIcon);
    public static Dictionary<string, FileBackedTexture2D> FireSpellLayeredTexture = FileManager.LoadLayeredTextures(
        GameGlobals._contentManager, 
        Paths.AllyFireSpellLayeredTexturesFolder
    );
    
    public static Point AttackHitboxOffset = new Point(72, 84);
    public static Point AttackHitboxSize = new Point(64, 64);
    public static Point ExplosionHitboxOffset = new Point(350, 100);
    public static Vector2 UpFactor = new Vector2(0, -90);

    public const int SearchRadius = 256;

}

public class FireSpell: GameObject, ISpell, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public const float SpellManaCost = 1f;
    public float SpellDamage { get; set; }
    public FireSpell()
    {
        _objectType = GameObjectType.Spell;
        AddComponent(new FireSpellDrawComponent(FireSpellData.FireSpellLayeredTexture, FireSpellData.ScalingVector));
        
        AddComponent(
            new CollisionComponent(
                Rectangle.Empty,
                Rectangle.Empty,
                FireSpellData.AttackHitboxOffset
                )
            );
    }
    
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}

    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToEnemies(FireSpellData.InitialSpellDamage, GetAttackHitbox(), FireSpellData.SearchRadius);
    }
    
    public FileBackedTexture2D GetSpellIcon()
    {
        return FireSpellData.SpellIcon;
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