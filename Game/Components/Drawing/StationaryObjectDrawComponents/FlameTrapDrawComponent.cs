using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;
using System.Linq;

namespace TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
///<summary>
/// A class for the firetrap. Right now consists of 3 animations: off, active, idle.
///</summary>
public class FlameTrapDrawComponent: AnimatedDrawComponent
{
    private const string AnimationCaller = "TriggerAnimation";
    
    [JsonConstructor]
    public FlameTrapDrawComponent() {}
    public FlameTrapDrawComponent(FileBackedTexture2D texture, Vector2 scaling) : base(texture, scaling)
    {
        FramesPerSecond = 8;
        int yPositionInAtlas = 0;
        
        const int singleSpriteWidth = 32;
        const int singleSpriteHeight = 64;
        CurrentAnimation = "flameTrapOff";
        
        AddAnimation(1, yPositionInAtlas, 0, "flameTrapOff", singleSpriteWidth, singleSpriteHeight);
        AddAnimation(11, yPositionInAtlas, 1, "flameTrapActive", singleSpriteWidth, singleSpriteHeight);
        AddAnimation(5, yPositionInAtlas, 7, "flameTrapIdle", singleSpriteWidth, singleSpriteHeight);

    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        if (memberName == AnimationCaller)
        {
            PlayAnimation("flameTrapActive");
        }
        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        switch (CurrentAnimation)
        {
            case "flameTrapActive" when FrameIndex is 1:
                // Since this animation is a bit longer, we need to sync sound in different way without delay.
                SoundControl.PlaySoundWithoutPause("fire_trap");
                GetBehavior().SetAttack(true);
                break;
            
            case "flameTrapActive" when FlameTrapData.DamageFrames.Contains(FrameIndex):
                (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as FlameTrap)!.DealDamage();
                break;
                
        }
    }
    protected override void AnimationDone(string animation)
    {
        // Make animation a bit longer, to match the sound.
        switch (CurrentAnimation)
        {
            case "flameTrapActive":
                CurrentAnimation = "flameTrapIdle";
                break;
            
            case "flameTrapIdle":
                CurrentAnimation = "flameTrapOff";
                GetBehavior().SetAttack(false);
                break;
        }
    }

    public override void Initialize()
    {
        
    }

    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private FlameTrapBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                FlameTrapBehaviorComponent;
        return behavior;
    }
}