using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Game.Environment;


internal static class FlameTrapData
{
    public const float FlameTrapDamage = 0.5f;
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D FlameTrapTexture = new FileBackedTexture2D(Paths.FireTrapAtlas);

    public static Rectangle IdleHitbox = Rectangle.Empty;
    public static Rectangle FlameHitbox = new Rectangle(0, 0, 50, 120);
    
    public static Point IdleOffset = new Point(60, 118);

    public static readonly int[] DamageFrames = [3, 6, 9];
    public const int SearhRadius = 128;
}

public class FlameTrap : GameObject, IDamageDealer
{
    public FlameTrap()
    {
        _objectType = GameObjectType.Trap;

        AddComponent(new FlameTrapDrawComponent(FlameTrapData.FlameTrapTexture, FlameTrapData.ScalingVector));
        AddComponent(new CollisionComponent(Rectangle.Empty, Rectangle.Empty, FlameTrapData.IdleOffset));
        AddComponent(new FlameTrapBehaviorComponent());
    }

    public void TriggerAnimation(object sender, GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void DealDamage()
    {
        (this as IDamageDealer).DealDamageToAll(FlameTrapData.FlameTrapDamage, GetAttackHitbox(), FlameTrapData.SearhRadius);
    }
}