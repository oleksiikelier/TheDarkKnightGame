using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Items.ItemEffects;

internal static class ExplosionEffectData
{
    public static readonly Dictionary<string, FileBackedTexture2D> LayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.ExplosionEffectLayeredTextures);
    public static readonly Vector2 ScalingVector = new Vector2(2f, 2f);

    public static readonly Vector2 OffsetToBomb = new Vector2(-105, -190);
}


public class ExplosionEffect: GameObject
{
    public ExplosionEffect()
    {
        _objectType = GameObjectType.Effect;
        
        AddComponent(
            new ExplosionEffectDrawComponent(
                ExplosionEffectData.LayeredTextures,
                ExplosionEffectData.ScalingVector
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

    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }
}