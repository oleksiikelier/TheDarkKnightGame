using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Managers;
using TheDarkKnight.Game.Components.Collision;
using System.Collections.Generic;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Enemies;

internal static class MimicData
{
    public const float InitialHealth = 12.0f;
    public const float InitialSpeed = 45f;
    public const float InitialDamage = 1.0f;
    
    public static Rectangle Hitbox = new Rectangle(0, 0, 96, 64);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 72, 80);
    public static Point HitboxOffset = new Point(64, 82);
    
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static Dictionary<string, FileBackedTexture2D> MimicLayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.MimicLayeredTextures);
    
    public const float HealthUpdateInterval = 0.7f;
    public static Vector2 HealthDimensions = new Vector2(60.0f, 10.0f);
    public static Vector2 HealthOffsetToOwner = new Vector2(HitboxOffset.X, HitboxOffset.Y) + new Vector2(48.0f, -8.0f);
    
    public static Color HealthColor = Color.Red;
    public static Color HealthLosingColor = Color.Orange;
    
}

public class Mimic: Enemy
{
    [System.Text.Json.Serialization.JsonConstructor]
    public Mimic() {}

    // Hacky: We need a non-empty Constructor so we can have a empty defaultConstructor for serializiation to work
    public Mimic(Vector2 spawnPosition) : base(spawnPosition)
    {
        SetInitialHealth(MimicData.InitialHealth);
        Damage = MimicData.InitialDamage;
        Speed = MimicData.InitialSpeed;
        
        AddComponent(new MoveTowardsPlayerPathfindingComponent());
        
        AddComponent(
            new MoveByVelocityComponent(MimicData.InitialSpeed)
            );
        
        AddComponent(
            new MimicDrawComponent(
                MimicData.MimicLayeredTextures,
                MimicData.ScalingVector
                )
            );
        
        AddComponent(
            new CollisionComponent(
                MimicData.Hitbox,
                MimicData.AttackHitbox,
                MimicData.HitboxOffset
                )
            );
        
        AddComponent(
            new HealthBarDrawComponent(
                MimicData.HealthUpdateInterval,
                MimicData.HealthDimensions,
                MimicData.HealthOffsetToOwner,
                MimicData.HealthColor,
                MimicData.HealthLosingColor
            )
        );
        
        AddComponent(new MimicBehaviorComponent(ChestItems.Instance));
        
    }
}
