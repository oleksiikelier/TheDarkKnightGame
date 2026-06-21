using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Environment;


internal static class PressurePlateData
{
    public static Vector2 ScalingVector = new Vector2(2f, 2f);
    public static FileBackedTexture2D PressurePlateTexture = new FileBackedTexture2D(Paths.PressurePlateTexture);

    //public static Rectangle Hitbox = new Rectangle(0, 0, 40, 15);
    public static Rectangle AttackHitbox = new Rectangle(0, 0, 40, 10);
    public static Point Offset = new Point(35, 2);

    // If we want to place the pressure plate to the left side from the flame trap.
    public static readonly Vector2 OffsetFromFlameTrap = new Vector2(80, 120);
    public static readonly Vector2 OffsetFromSpikeTrap = new Vector2(-50, 60);

}


public class PressurePlate: GameObject
{
    public List<int> linkedTraps = [];
    public event EventHandler<GameTime> TrapAnimationEvent;

    public PressurePlate()
    {
        _objectType = GameObjectType.TrapTrigger;
        AddComponent(new PressurePlateDrawComponent(PressurePlateData.PressurePlateTexture, PressurePlateData.ScalingVector));
        
        AddComponent(
            new CollisionComponent(
                Rectangle.Empty,
                PressurePlateData.AttackHitbox,
                PressurePlateData.Offset
                )
            );
        AddComponent(new PressurePlateBehaviorComponent());
    }
    
    public void TriggerAnimation(GameTime gameTime)
    {
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
    }

    public void TriggerTrapAnimation(GameTime gameTime)
    {
        Console.WriteLine($"Trying to call Trap! {TrapAnimationEvent.GetMethodInfo()}");
        TrapAnimationEvent?.Invoke(this, gameTime);
    }

    public override void OnReload()
    {
        foreach (var trap_id in linkedTraps) {
            var trap_obj = GameGlobals._gameObjectManager.GetGameObjectById(trap_id);
            if (trap_obj is SpikeTrap) {
                TrapAnimationEvent += (trap_obj as SpikeTrap)!.TriggerAnimation;
            } else if (trap_obj is FlameTrap) {
                TrapAnimationEvent += (trap_obj as FlameTrap)!.TriggerAnimation;
            } else {
                Console.WriteLine($"Error: OnRelaod on PressurePlate had object Ids linked that aren't Traps Id: {trap_id}, obj: {trap_obj}");
            }
        }
    }
}