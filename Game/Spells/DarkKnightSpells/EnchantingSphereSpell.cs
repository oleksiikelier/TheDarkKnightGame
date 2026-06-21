using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Spells.DarkKnightSpells;


internal static class EnchantingSphereSpellData
{
    
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D("");
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.EnchantingSphereLayeredTextures);

    public const int NumberOfSpheres = 1;
    public const int SpellRadius = 200;
    public const int SpellEffectRadius = 240;
    public const int TimeToLive = 10;

    public const float DamageIncrease = 1.0f;
    public const float SpeedIncrease = 15.0f;
    public const float HealingPerTime = 0.25f;
    public const float HealingThreshold = 7.5f;
    
    public static readonly Random RandomBuff = new Random();

    public static Rectangle Hitbox = new Rectangle(0, 0, 96*5, 96*5);
    public static Point Offset = new Point(-192, -192);

}


public class EnchantingSphereSpell : GameObject, ISpell
{
    public float SpellCooldown { get; set; }
    public float SpellManaCost { get; set; }
    public float SpellDamage { get; set; }
    public EnchantingSphereSpell()
    {
        _objectType = GameObjectType.Spell;
        
        AddComponent(
            new EnchantingSphereDrawComponent(
                EnchantingSphereSpellData.LayeredTextures,
                EnchantingSphereSpellData.ScalingVector
            )
        );

        AddComponent(
            new CollisionComponent(
                Rectangle.Empty, 
                Rectangle.Empty, 
                EnchantingSphereSpellData.Offset
            )
        );
        
    }
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}

    public FileBackedTexture2D GetSpellIcon()
    {
        return EnchantingSphereSpellData.SpellIcon;
    }
    public void UpdatePosition(Vector2 position)
    {
        _position = position;
    }

    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    private BuffType GetRandomBuff()
    {
        return (BuffType)EnchantingSphereSpellData.RandomBuff.Next(0, 3);
    }

    public void BuffEnemies()
    {
        var objects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            _position, EnchantingSphereSpellData.SpellEffectRadius
            );

        foreach (var gameObject in objects)
        {
            if (gameObject is Enemy enemy && enemy.GetSpriteHitbox().Intersects(GetSpriteHitbox()))
            {
                enemy.ApplyBuff(GetRandomBuff());
            }
        }
        
    }

    public void OnBuffEnd()
    {
        // Remove buffs from enemies.
        // We will need to go through all enemies (even outside the sphere range) since they
        // can move away from the sphere.
            
        var buffedEnemies = GameGlobals._gameObjectManager.GetAllBuffedEnemies();
        foreach (var buffedEnemy in buffedEnemies)
        {
            buffedEnemy.RemoveBuffs();
        }


    }
    
}