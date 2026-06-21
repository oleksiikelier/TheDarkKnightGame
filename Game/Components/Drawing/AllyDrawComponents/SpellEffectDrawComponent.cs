using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.AllySpells;

namespace TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;

public class SpellEffectDrawComponent: LayeredDrawComponent
{
    [JsonInclude] 
    private const string AnimationCaller = "TriggerAnimation";

    [JsonInclude] public SpellEffects CurrentSpellEffect;
    [JsonConstructor]
    public SpellEffectDrawComponent() {}

    public SpellEffectDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling, SpellEffects spellEffect)
        : base(textures, scaling)
    {
        _type = GameObjectComponentType.DrawComponent;
        const int iceEffectFrameWidth = 33;
        const int iceEffectFrameHeight = 32;
        const int holyEffectFrameWidth = 48;
        const int holyEffectFrameHeight = 48;
        FramesPerSecond = 12;

        AddAnimationMatrix("ice_effect_start", 34, 1, 0, 0, iceEffectFrameWidth, iceEffectFrameHeight);
        AddAnimationMatrix("holy_effect_start", 16, 1, 0, 0, holyEffectFrameWidth, holyEffectFrameHeight);
        AddAnimationMatrix("effect_end", 1, 1, 0, 0, holyEffectFrameWidth, holyEffectFrameHeight);
        
        CurrentAnimation = "effect_end";
        CurrentSpellEffect = spellEffect;
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        if (memberName == AnimationCaller)
        {
            PlayAnimation(CurrentSpellEffect == SpellEffects.Ice ? "ice_effect_start" : "holy_effect_start");
        }
        base.Update(gameTime);
    }

    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as SpellEffect;
        if (CurrentAnimation.Contains("start"))
        {
            owner!.SetNewAttackHitbox(Rectangle.Empty);
            CurrentAnimation = "effect_end";
        }
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        switch (CurrentAnimation)
        {
            case "ice_effect_start" when SpellEffectData.IceEffectDamageFrames.Contains(RowIndex):
                (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as SpellEffect)!.DealDamage();
                break;
            
            case "holy_effect_start" when SpellEffectData.HolyEffectDamageFrames.Contains(RowIndex):
                (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as SpellEffect)!.DealDamage();
                break;

        }
    }

    public override void Initialize()
    {
        
    }
}