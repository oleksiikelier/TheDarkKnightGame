using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Managers;
using TheDarkKnight.Game.Components.Collision;
using System.Collections.Generic;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Enemies;

internal static class FlyingEyeData
{
    public const float InitialHealth = 12.0f;
    public const float InitialSpeed = 90.0f;
    public const float InitialDamage = 1.0f;
    
    public static Vector2 ScalingVector = new Vector2(2.0f, 2.0f);
    public static  Rectangle Hitbox = new Rectangle(0, 0, 80, 70);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 45, 85);
    public static Point HitboxOffset = new Point(120, 120);
    public static Dictionary<string, FileBackedTexture2D> FlyingEyeTextures = FileManager.LoadLayeredTextures(
        GameGlobals._contentManager, Paths.FlyingEyeLayeredTexturesFolder);

    public static float HealthUpdateInterval = 0.7f;
    public static Vector2 HealthDimensions = new Vector2(60.0f, 10.0f);
    public static Vector2 HealthOffsetToOwner = new Vector2(HitboxOffset.X, HitboxOffset.Y) + new Vector2(40.0f, -8.0f);
    
    public static Color HealthColor = Color.Red;
    public static Color HealthLosingColor = Color.Orange;

}


public class FlyingEye: Enemy
{
    [System.Text.Json.Serialization.JsonConstructor]
    public FlyingEye() {}

    // Hacky: We need a non-empty Constructor so we can have a empty defaultConstructor for serializiation to work
    public FlyingEye(Vector2 spawnPosition) : base(spawnPosition)
    {
        
        SetInitialHealth(FlyingEyeData.InitialHealth);
        Damage = FlyingEyeData.InitialDamage;
        Speed = FlyingEyeData.InitialSpeed;
        
        AddComponent(new MoveTowardsPlayerPathfindingComponent());
        
        AddComponent(
            new MoveByVelocityComponent(
                FlyingEyeData.InitialSpeed
            ));
        
        AddComponent(
            new FlyingEyeDrawComponent(
                FlyingEyeData.FlyingEyeTextures,
                FlyingEyeData.ScalingVector
            )
        );
        
        AddComponent(
            new CollisionComponent(
                FlyingEyeData.Hitbox,
                FlyingEyeData.AttackHitbox,
                FlyingEyeData.HitboxOffset
            )
        );
        
        AddComponent(
            new HealthBarDrawComponent(
                FlyingEyeData.HealthUpdateInterval,
                FlyingEyeData.HealthDimensions,
                FlyingEyeData.HealthOffsetToOwner,
                FlyingEyeData.HealthColor,
                FlyingEyeData.HealthLosingColor)
        );
        
        AddComponent(new FlyingEyeBehaviorComponent());
    }
}