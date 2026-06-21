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

internal static class MushroomData
{
    public const float InitialHealth = 17f;
    public const float InitialSpeed = 35.0f;
    public const float InitialDamage = 1.0f;
    public static Vector2 ScalingVector = new Vector2(2.0f, 2.0f);
    public static  Rectangle Hitbox = new Rectangle(0, 0, 70, 90);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 60, 100);
    public static Point HitboxOffset = new Point(120, 120);
    public static Dictionary<string, FileBackedTexture2D> MushroomTextures = FileManager.LoadLayeredTextures(
        GameGlobals._contentManager, Paths.MushroomEnemyLayeredTexturesFolder);

    public const float HealthUpdateInterval = 0.7f;
    public static Vector2 HealthDimensions = new Vector2(60.0f, 10.0f);
    public static Vector2 HealthOffsetToOwner = new Vector2(HitboxOffset.X, HitboxOffset.Y) + new Vector2(35.0f, -8.0f);
    
    public static Color HealthColor = Color.Red;
    public static Color HealthLosingColor = Color.Orange;

}


public class Mushroom: Enemy
{
    [System.Text.Json.Serialization.JsonConstructor]
    public Mushroom() {}

    // Hacky: We need a non-empty Constructor so we can have a empty defaultConstructor for serializiation to work
    public Mushroom(Vector2 spawnPosition) : base(spawnPosition)
    {
        
        SetInitialHealth(MushroomData.InitialHealth);
        Damage = MushroomData.InitialDamage;
        Speed = MushroomData.InitialSpeed;
        
        AddComponent(new MoveTowardsPlayerPathfindingComponent());
        
        AddComponent(
            new MoveByVelocityComponent(
                MushroomData.InitialSpeed
            ));
        
        AddComponent(
            new MushroomEnemyDrawComponent(
                MushroomData.MushroomTextures,
                MushroomData.ScalingVector
            )
        );
        
        AddComponent(
            new CollisionComponent(
                MushroomData.Hitbox,
                MushroomData.AttackHitbox,
                MushroomData.HitboxOffset
            )
        );
        
        AddComponent(
            new HealthBarDrawComponent(
                MushroomData.HealthUpdateInterval,
                MushroomData.HealthDimensions,
                MushroomData.HealthOffsetToOwner,
                MushroomData.HealthColor,
                MushroomData.HealthLosingColor)
        );
        
        AddComponent(new MushroomBehaviorComponent());
    }
}