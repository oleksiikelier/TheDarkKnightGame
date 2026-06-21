using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.PetDrawComponent;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Spells.PetSpells;



internal static class EarthSpikesSpellData
{
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D("");
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.PetSpellAttackLayeredTextures);


    public static Vector2 RightOffset = new Vector2(32, -48);
    public static Vector2 LeftOffset = new Vector2(-164, -48);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 64, 64);
    public static Point AttackOffset = new Point(100, 64);

}


public class EarthSpikesSpell: GameObject, ISpell, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public float SpellManaCost { get; set; }
    public float SpellDamage { get; set; }

    public EarthSpikesSpell()
    {
        _objectType = GameObjectType.Spell;
        SpellDamage = 1f;
        
        AddComponent(
            new EarthSpikesDrawComponent(
                EarthSpikesSpellData.LayeredTextures,
                EarthSpikesSpellData.ScalingVector
                )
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
        (this as IDamageDealer).DealDamageToEnemies(SpellDamage, GetAttackHitbox(), 128f);
    }
    
    public FileBackedTexture2D GetSpellIcon()
    {
        return EarthSpikesSpellData.SpellIcon;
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
}