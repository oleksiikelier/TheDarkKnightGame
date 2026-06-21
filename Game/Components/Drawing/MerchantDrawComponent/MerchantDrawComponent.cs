using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Runtime.CompilerServices;
using TheDarkKnight.Objects;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;

namespace TheDarkKnight.Game.Components.Drawing.MerchantDrawComponent;

public class MerchantDrawComponent: LayeredDrawComponent
{

    [JsonInclude] private const string MerchantMessage = "Press E to trade";
    
    [JsonConstructor]
    public MerchantDrawComponent() {}

    public MerchantDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scale): base(textures, scale)
    {
        const int singleAnimationFrameWidth = 65;
        const int singleAnimationFrameHeight = 64;
        FramesPerSecond = 9;
        SpriteEffect = SpriteEffects.FlipHorizontally;
        
        
        AddAnimationMatrix("MerchantIdle", 9, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        CurrentAnimation = "MerchantIdle";
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
        var toObject = (owner.GetSpriteMidPoint() - playerMidPoint);
        toObject.Normalize();
        var dot = Vector2.Dot(ForwardDirection, toObject);
        
        SpriteEffect = (dot > 0) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        
        PlayAnimation("MerchantIdle");

        GameGlobals._allowShop = IsPlayerNearby() && Keyboard.GetState().IsKeyDown(Keys.E);
        base.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (IsPlayerNearby())
        {
            var messagePosition = owner._position + new Vector2( -GameGlobals._spriteFont.MeasureString(MerchantMessage).X / 4, 0);
            GameGlobals._spriteBatch.DrawString(GameGlobals._spriteFont, MerchantMessage, messagePosition, Color.White);
        }
        
        base.Draw(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        
    }

    protected override void AnimationDone(string animation)
    {
        
    }

    public override void Initialize()
    {
        
    }
    
    /// <summary>
    /// Return true if the player is near enough the merchant
    /// </summary>
    /// <returns>bool: true if player nearby, else false</returns>
    private bool IsPlayerNearby()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var playerAttackHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetAttackHitbox();
        return owner.GetSpriteHitbox().Intersects(playerAttackHitbox);
    }
}