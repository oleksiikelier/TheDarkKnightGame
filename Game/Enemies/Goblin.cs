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

internal static class GoblinData
{
    public const float InitialHealth = 9.0f;
    public const float InitialSpeed = 135.0f;
    public const float InitialDamage = 1.0f;
    
    public static Vector2 ScalingVector = new Vector2(1.5f, 1.5f);
    public static  Rectangle Hitbox = new Rectangle(0, 0, 30, 50);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 50, 65);
    public static Point HitboxOffset = new Point(100, 100);
    public static Dictionary<string, FileBackedTexture2D> GoblinTextures = FileManager.LoadLayeredTextures(
        GameGlobals._contentManager, Paths.GolbinLayeredTexturesFolder);

    public static float HealthUpdateInterval = 0.7f;
    public static Vector2 HealthDimensions = new Vector2(60.0f, 10.0f);
    public static Vector2 HealthOffsetToOwner = new Vector2(HitboxOffset.X, HitboxOffset.Y) + new Vector2(15.0f, -8.0f);
    
    public static Color HealthColor = Color.Red;
    public static Color HealthLosingColor = Color.Orange;

}



public class Goblin: Enemy
{
    [System.Text.Json.Serialization.JsonConstructor]
    public Goblin() {}

    // Hacky: We need a non-empty Constructor so we can have a empty defaultConstructor for serializiation to work
    public Goblin(Vector2 spawnPosition) : base(spawnPosition)
    {
        
        SetInitialHealth(GoblinData.InitialHealth);
        Damage = GoblinData.InitialDamage;
        Speed = GoblinData.InitialSpeed;
        
        AddComponent(new MoveTowardsPlayerPathfindingComponent());
        
        AddComponent(
            new MoveByVelocityComponent(
                GoblinData.InitialSpeed
            ));
        
        AddComponent(
            new GoblinDrawComponent(
                GoblinData.GoblinTextures,
                GoblinData.ScalingVector
            )
        );
        
        AddComponent(
            new CollisionComponent(
                GoblinData.Hitbox,
                GoblinData.AttackHitbox,
                GoblinData.HitboxOffset
            )
        );
        
        AddComponent(
            new HealthBarDrawComponent(
                GoblinData.HealthUpdateInterval,
                GoblinData.HealthDimensions,
                GoblinData.HealthOffsetToOwner,
                GoblinData.HealthColor,
                GoblinData.HealthLosingColor)
        );
        
        AddComponent(new GoblinBehaviorComponent());
    }
}