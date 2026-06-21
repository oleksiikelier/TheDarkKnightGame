using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Spells.DarkKnightSpells;


internal static class ExplodingEyeSpellData
{
    public static float InitialSpellDamage = 0.5f;
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D("");

    public static Dictionary<string, FileBackedTexture2D> LayeredTextures = FileManager.LoadLayeredTextures(
        GameGlobals._contentManager, Paths.ExplodingEyeLayeredTextures
    );

    public static readonly Rectangle AttackHitbox = new Rectangle(0, 0, 96, 80);
    public static readonly Point OffsetToEye = new Point(96, 50);

    public const int SpellRadius = 150;
    public static int NumberOfEyes = 8;
    public static float Angle = MathF.PI / 4;
    public static int OnCirclePointCounter = 0;

    public static readonly int[] DamageFrames = [4, 8, 12];
}


public class ExplodingEyeSpell: GameObject, ISpell, IDamageDealer
{
    public float SpellCooldown { get; set; }
    public float SpellManaCost { get; set; }
    public float SpellDamage { get; set; }
    
    public ExplodingEyeSpell()
    {
        _objectType = GameObjectType.Spell;
        SpellDamage = ExplodingEyeSpellData.InitialSpellDamage;
        
        AddComponent(
            new ExplodingEyeDrawComponent(
                ExplodingEyeSpellData.LayeredTextures,
                ExplodingEyeSpellData.ScalingVector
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
        return ExplodingEyeSpellData.SpellIcon;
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