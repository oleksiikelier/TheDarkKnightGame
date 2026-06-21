using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;

public class SpikeTrapDrawComponent: LayeredDrawComponent
{
    [JsonConstructor] public SpikeTrapDrawComponent() {}
    [JsonInclude] private bool _isTrapTriggered;
    [JsonInclude] private const string AnimationCaller = "TriggerAnimation";
    
    public SpikeTrapDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling)
        : base(textures, scaling)
    {
        const int frameWidth = 96;
        const int frameHeight = 32;
        FramesPerSecond = 12;
        
        AddAnimationMatrix("spike_trap_active", 15, 1, 0, 0, frameWidth, frameHeight);
        AddAnimationMatrix("spike_trap_activation", 11, 1, 0, 0, frameWidth, frameHeight);
        AddAnimationMatrix("spike_trap_hide", 11, 1, 0, 0, frameWidth, frameHeight);
        AddAnimationMatrix("spike_trap_hidden", 1, 1, 0, 0, frameWidth, frameHeight);
        _isTrapTriggered = false;
        CurrentAnimation = "spike_trap_hidden";
         
    }

    public override void Update(GameTime gameTime, string memberName = "")
    {
        if (memberName == AnimationCaller && !_isTrapTriggered)
        {
            _isTrapTriggered = true;
            PlayAnimation("spike_trap_activation");
        }
        base.Update(gameTime, memberName);
    }

    protected override void AnimationDone(string name)
    {
        switch (name)
        {
            case "spike_trap_activation":
                CurrentAnimation = "spike_trap_active";
                break;
            case "spike_trap_active":
                CurrentAnimation = "spike_trap_hide";
                break;
            case "spike_trap_hide":
                _isTrapTriggered = false;
                CurrentAnimation = "spike_trap_hidden";
                break;
            
        }
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {

        if (CurrentAnimation == "spike_trap_active" && SpikeTrapData.DamageFrames.Contains(RowIndex))
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as SpikeTrap;
            owner!.DealDamage();
        }
        
        if (CurrentAnimation == "spike_trap_active" && RowIndex == 1)
        {
                    
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as SpikeTrap;
            owner!.SetNewAttackOffset(SpikeTrapData.AttackHitboxOffset);
            owner.SetNewAttackHitbox(SpikeTrapData.AttackHitbox);
            SoundControl.PlaySoundWithoutPause("spike_trap_activated"); 
        }

        if (CurrentAnimation == "spike_trap_hide" && RowIndex == 1)
        {
                    
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as SpikeTrap;
            owner!.SetNewAttackHitbox(Rectangle.Empty);
        }
    }

    public override void Initialize()
    {
    }
}