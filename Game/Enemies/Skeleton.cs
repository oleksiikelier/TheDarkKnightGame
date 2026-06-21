using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Managers;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Enemies;



internal static class SkeletonData
{
    public const float InitialHealth = 10.0f;
    public const float InitialSpeed = 70.0f;
    public const float InitialDamage = 0.5f;
    
    public static Vector2 ScalingVector = new Vector2(2.0f, 2.0f);
    public static  Rectangle Hitbox = new Rectangle(0, 0, 50, 70);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 40, 85);
    public static Point HitboxOffset = new Point(40, 0);
    public static FileBackedTexture2D SkeletonTexture = new FileBackedTexture2D(Paths.EnemySkeletonAtlas);
    
    public const float HealthUpdateInterval = 0.7f;
    public static Vector2 HealthDimensions = new Vector2(60.0f, 10.0f);
    public static Vector2 HealthOffsetToOwner = new Vector2(HitboxOffset.X, HitboxOffset.Y) + new Vector2(25.0f, -8.0f);
    public static Color HealthColor = Color.Red;
    public static Color HealthLosingColor = Color.Orange;

}

public class Skeleton: Enemy
{
    [System.Text.Json.Serialization.JsonConstructor]
    public Skeleton() {}

    // Hacky: We need a non-empty Constructor so we can have a empty defaultConstructor for serializiation to work
    public Skeleton(Vector2 spawnPosition) : base(spawnPosition)
    {
        
        SetInitialHealth(SkeletonData.InitialHealth);
        Damage = SkeletonData.InitialDamage;
        Speed = SkeletonData.InitialSpeed;
        
        AddComponent(
            new MoveTowardsPlayerPathfindingComponent()
            );
        
        AddComponent(
            new MoveByVelocityComponent(
                SkeletonData.InitialSpeed
            ));
        
        AddComponent(
            new SkeletonEnemyDrawComponent(
                SkeletonData.SkeletonTexture,
                SkeletonData.ScalingVector
                )
            );
        
        AddComponent(
            new CollisionComponent(
                SkeletonData.Hitbox,
                SkeletonData.AttackHitbox,
                SkeletonData.HitboxOffset
                )
            );
        
        AddComponent(
            new HealthBarDrawComponent(
                SkeletonData.HealthUpdateInterval,
                SkeletonData.HealthDimensions,
                SkeletonData.HealthOffsetToOwner,
                SkeletonData.HealthColor,
                SkeletonData.HealthLosingColor)
            );
        AddComponent(new SkeletonBehaviorComponent());
    }

}