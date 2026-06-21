using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;

public class WoodenObjectDrawComponent: AnimatedDrawComponent
{
    private SpriteFont _font;
    private const string DestroyObjectMessage = "Press [Space] To Destroy It";
    
    [JsonConstructor]
    public WoodenObjectDrawComponent() {}
    public WoodenObjectDrawComponent(FileBackedTexture2D texture, Vector2 scaling, WoodenObjectType woodenObjectType) : base(texture, scaling)
    {
        FramesPerSecond = 8;

        int yPositionInAtlas = woodenObjectType switch
        {
            WoodenObjectType.WoodenBox => 61 * 3,
            WoodenObjectType.WoodenBarrel => 61,
            _ => throw new ArgumentException("woodenObjectType can either be box or barrel!")
        };

        const int singleSpriteWidth = 64;
        const int singleSpriteHeight = 64;
        CurrentAnimation = "WoodenObjectIdle";
        
        AddAnimation(1, yPositionInAtlas, 0, "WoodenObjectIdle", singleSpriteWidth, singleSpriteHeight);
        AddAnimation(6, yPositionInAtlas, 1, "WoodenObjectDestruction", singleSpriteWidth, singleSpriteHeight);
        AddAnimation(1, yPositionInAtlas, 6, "WoodenObjectIdleDestroyed", singleSpriteWidth, singleSpriteHeight);
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        var isPlayerAttacking = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetPlayerAttackState();
        var behavior = GetBehavior();
        
        if (!behavior.isDestroyed && isPlayerAttacking && behavior.IsPlayerNearby())
        {
            PlayAnimation("WoodenObjectDestruction");
            behavior.isDestroyed = true;
            behavior.SpawnItem();
        }
        base.Update(gameTime);
    }
    
    public override void Draw(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        _font ??= GameGlobals._contentManager.Load<SpriteFont>("Fonts/Font");
        base.Draw(gameTime);
        
        var messagePosition = owner._position + new Vector2(
            -_font.MeasureString(DestroyObjectMessage).X / 4f, 1.5f*_font.MeasureString(DestroyObjectMessage).Y);
        
        var behavior = GetBehavior();
        if (!behavior.isDestroyed && behavior.IsPlayerNearby())
        {
            GameGlobals._spriteBatch.DrawString(_font, DestroyObjectMessage, messagePosition, Color.White);
        }
    }
    
    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        switch (CurrentAnimation)
        {
            case "WoodenObjectDestruction":
                if (FrameIndex == 1)
                {
                    // Since this animation is a bit longer, we need to sync sound in different way without delay.
                    SoundControl.PlaySoundWithoutPause("wooden_object_destruction");                            
                }
                break;
        }
    }
    
    protected override void AnimationDone(string animation)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (animation != "WoodenObjectDestruction") return;
        CurrentAnimation = "WoodenObjectIdleDestroyed";
        owner._isActive = false; // Disables collision (Disables all updates to be precise)
    }

    public override void Initialize()
    {
        _font = GameGlobals._contentManager.Load<SpriteFont>("Fonts/Font");
    }
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private WoodenObjectBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                WoodenObjectBehaviorComponent;
        return behavior;
    }
}