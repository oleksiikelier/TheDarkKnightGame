using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;

public class ExplosionEffectDrawComponent: LayeredDrawComponent
{
    [JsonConstructor]
    public ExplosionEffectDrawComponent() {}
    
    [JsonInclude]
    private const string AnimationCaller = "TriggerAnimation";

    [JsonInclude] private const int ExplosionSoundFrame = 0;
    
    public ExplosionEffectDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scale)
        : base(textures, scale)
    {
        const int frameWidth = 128;
        const int frameHeight = 128;
        FramesPerSecond = 12;
        
        AddAnimationMatrix("explosion_effect", 12, 1, 0, 0, frameWidth, frameHeight);
        AddAnimationMatrix("explosion_end", 1, 1, 0, 0, frameWidth, frameHeight);

        CurrentAnimation = "explosion_end";
    }

    public override void Update(GameTime gameTime, string memberName = "")
    {
        if (memberName == AnimationCaller)
        {
            PlayAnimation("explosion_effect");
        }
        base.Update(gameTime, memberName);
    }

    protected override void AnimationDone(string name)
    {
        if (CurrentAnimation == "explosion_effect")
        {
            CurrentAnimation = "explosion_end";
        }
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        
        if (CurrentAnimation == "explosion_effect" && RowIndex == ExplosionSoundFrame)
        {
            SoundControl.PlaySoundWithoutPause("bomb_explosion");
        }
    }
}