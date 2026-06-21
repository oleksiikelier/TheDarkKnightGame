using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;

public class ChestDrawComponent : LayeredDrawComponent
{
    private const string OpenChestMessage = "Press [E] To Open The Chest";
    private const int OpenChestSoundFrame = 0;
    
    [JsonConstructor]
    public ChestDrawComponent() {}
    
    public ChestDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling) : base(textures, scaling)
    {

        const int singleFrameWidth = 108;
        const int singleFrameHeight = 108;
        FramesPerSecond = 6;
        
        AddAnimationMatrix("chest_idle", 1, 1, 0,0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("chest_opening", 4, 1, 0,0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("chest_opened", 1, 1, 0,0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("chest_end", 1, 1, 0,0, singleFrameWidth, singleFrameHeight);

        CurrentAnimation = "chest_idle";
    }
    
    public override void Draw(GameTime gameTime)
    {
        base.Draw(gameTime);
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior = GetBehavior();
    
        if (!behavior.IsChestClosed || !behavior.IsPlayerNearby()) return;
        
        var messagePosition = 
            owner._position + 
            ChestObjectData.HitboxOffset.ToVector2() + 
            new Vector2(-GameGlobals._spriteFont.MeasureString(OpenChestMessage).X / 4, -32);
        
        GameGlobals._spriteBatch.DrawString(
            GameGlobals._spriteFont, 
            OpenChestMessage, 
            messagePosition, 
            Color.White
            );
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        switch (CurrentAnimation)
        {
            case "chest_opening" when RowIndex == OpenChestSoundFrame:
                SoundControl.PlaySoundWithoutPause("chest_opening");
                break;
        }
    }

    protected override void AnimationDone(string animation)
    {
        if (animation == "chest_opening")
        {
            GetBehavior().SpawnItem();
            CurrentAnimation = "chest_opened";
        }
    }
    
    public void TriggerChestOpenAnimation() {
        PlayAnimation("chest_opening");
    }
    
    public void TriggerDisappearingAnimation()
    {
        PlayAnimation("chest_end");
    }
    
    public override void Initialize() {}
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private ChestBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                ChestBehaviorComponent;
        return behavior;
    }
}