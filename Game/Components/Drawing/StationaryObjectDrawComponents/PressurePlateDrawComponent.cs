using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;

public class PressurePlateDrawComponent: AnimatedDrawComponent
{
    [JsonConstructor]
    public PressurePlateDrawComponent() {}
    public PressurePlateDrawComponent(FileBackedTexture2D texture, Vector2 scalingVector) : base(texture, scalingVector)
    {
        FramesPerSecond = 2;
        CurrentAnimation = "Idle";
        const int singleFrameWidth = 15;
        const int singleFrameHeight = 3;
        
        AddAnimation(1, 0, 0, "Idle", singleFrameWidth, singleFrameHeight);
        AddAnimation(2, 0, 0, "Pressed", singleFrameWidth, singleFrameHeight);

    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        if (GetBehavior().Trigger(memberName))
        {
            PlayAnimation("Pressed");
        }
        base.Update(gameTime);
    }
    
    protected override void AnimationDone(string animation)
    {
        if (CurrentAnimation == "Pressed")
        {
            CurrentAnimation = "Idle";
        }
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "Pressed" && FrameIndex == 0)
        {
            SoundControl.PlaySoundWithoutPause("pressure_plate_triggered");
            (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as PressurePlate)!.TriggerTrapAnimation(gameTime);
        }
        
    }

    public override void Initialize()
    {
        
    }
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private PressurePlateBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                PressurePlateBehaviorComponent;
        return behavior;
    }
    
}