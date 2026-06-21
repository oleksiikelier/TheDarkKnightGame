using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;


namespace TheDarkKnight.Game.Environment;

public enum WoodenObjectType
{
    WoodenBox,
    WoodenBarrel
};


internal static class WoodenObjectsData
{
    public static readonly Vector2 ScalingVector = new Vector2(2.0f, 2.0f);
    public static readonly Rectangle WoodenObjectHitbox = new Rectangle(0, 0, 40, 40);
    public static readonly Point WoodenBoxHitboxOffset = new Point(50, 70);
    public static readonly Point WoodenBarrelHitboxOffset = new Point(45, 60);
    public static readonly FileBackedTexture2D WoodenObjectsTexture = new FileBackedTexture2D(Paths.BoxesAndBarrelsAtlas);
}

public class WoodenBox : GameObject
{
    public WoodenBox()
    {
        _objectType = GameObjectType.Box;
        
        
        AddComponent(
            new WoodenObjectDrawComponent(
                WoodenObjectsData.WoodenObjectsTexture, 
                WoodenObjectsData.ScalingVector, 
                WoodenObjectType.WoodenBox
                )
            );
        
        AddComponent(
            new CollisionComponent(
                WoodenObjectsData.WoodenObjectHitbox, 
                Rectangle.Empty, 
                WoodenObjectsData.WoodenBoxHitboxOffset)
            );
        
        AddComponent(new WoodenObjectBehaviorComponent());
    }
}

public class WoodenBarrel : GameObject
{
    public WoodenBarrel()
    {
        _objectType = GameObjectType.Barrel;
        
        
        AddComponent(
            new WoodenObjectDrawComponent(
                WoodenObjectsData.WoodenObjectsTexture, 
                WoodenObjectsData.ScalingVector, 
                WoodenObjectType.WoodenBarrel
            )
        );
        
        AddComponent(
            new CollisionComponent(
                WoodenObjectsData.WoodenObjectHitbox, 
                Rectangle.Empty, 
                WoodenObjectsData.WoodenBarrelHitboxOffset)
        );
        
        AddComponent(new WoodenObjectBehaviorComponent());
    }
}