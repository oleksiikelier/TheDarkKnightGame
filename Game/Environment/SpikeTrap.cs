using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Environment;

internal static class SpikeTrapData
{
    public const float SpikeTrapDamage = 0.5f;
    public static readonly Vector2 ScalingVector = new Vector2(2f, 2f);
    public static readonly Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.SpikeTrapLayeredTextures);
    
    public static readonly Vector2 OffsetToSpikeTrap = new Vector2(-50, 60);
    public static readonly Rectangle AttackHitbox = new Rectangle(0, 0, 152, 64);
    public static Point AttackHitboxOffset = new Point(172, 32);
    
    public static readonly int[] DamageFrames = [4, 8, 12];
    public const int SearchRadius = 128;
}

public class SpikeTrap: GameObject, IDamageDealer
{
    public SpikeTrap()
    {
        _objectType = GameObjectType.Trap;
        
        AddComponent(
            new CollisionComponent(
                Rectangle.Empty,
                Rectangle.Empty,
                SpikeTrapData.AttackHitboxOffset)
            );
        
        AddComponent(
            new SpikeTrapDrawComponent(
                SpikeTrapData.LayeredTextures,
                SpikeTrapData.ScalingVector
                )
            );
    }

    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToAll(SpikeTrapData.SpikeTrapDamage, GetAttackHitbox(), SpikeTrapData.SearchRadius);   
    }
}