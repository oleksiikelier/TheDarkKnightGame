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

internal static class DarkPortalSpellData
{
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D SpellIcon = new FileBackedTexture2D("");
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.DarkPortalLayeredTextures);

    public const int NumberOfPortals = 6;
    public static int SpellRadius = 100;

    public static readonly Vector2 SpawnOffset = new Vector2(-20, 20);
    public static readonly Random RandonNoise = new Random();

}


public class DarkPortalSpell: GameObject, ISpell
{
    public float SpellCooldown { get; set; }
    public float SpellDamage { get; set; }
    
    public DarkPortalSpell()
    {
        _objectType = GameObjectType.Spell;
        
        AddComponent(
            new DarkPortalDrawComponent(
                DarkPortalSpellData.LayeredTextures,
                DarkPortalSpellData.ScalingVector
                )
            );
        
        AddComponent(
            new CollisionComponent(
                Rectangle.Empty,
                Rectangle.Empty,
                Point.Zero)
        );
        
    }
    public void UpdateSpiteEffect(SpriteEffects spriteEffect){}

    public FileBackedTexture2D GetSpellIcon()
    {
        return DarkPortalSpellData.SpellIcon;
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