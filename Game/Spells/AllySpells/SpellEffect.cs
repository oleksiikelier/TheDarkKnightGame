using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers;
using System.Text.Json.Serialization;
using TheDarkKnight.Interfaces;

namespace TheDarkKnight.Game.Spells.AllySpells;


public enum SpellEffects
{
    Ice,
    Holy
}

internal static class SpellEffectData
{
    public const float InitialSpellDamage = 0.5f; 
    public const float SearchRadius = 128f;
    public static readonly int[] IceEffectDamageFrames = [7, 14, 21, 28, 32];
    public static readonly int[] HolyEffectDamageFrames = [3, 6, 9, 12, 15];


    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.SpellEffectsLayeredTextures);

    public const int NumberOfIceSpellEffects = 5;
    public const int NumberOfHolySpellEffecs = 7;
    
}

public class SpellEffect: GameObject, IDamageDealer
{
    [JsonConstructor]
    public SpellEffect() {}

    public SpellEffect(SpellEffects spellEffect)
    {
        _objectType = GameObjectType.Spell;
        
        AddComponent(
            new SpellEffectDrawComponent(
                SpellEffectData.LayeredTextures,
                SpellEffectData.ScalingVector,
                spellEffect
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
        (this as IDamageDealer).DealDamageToEnemies(
            SpellEffectData.InitialSpellDamage,
            GetAttackHitbox(),
            SpellEffectData.SearchRadius
            );
    }
    
    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }
}