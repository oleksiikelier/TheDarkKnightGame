using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.AllySpells;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Objects;
using System.Linq;

namespace TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;

public class IceSpikesDrawComponent: LayeredDrawComponent
{
    [JsonInclude] 
    private const string AnimationCaller = "TriggerAnimation";

    [JsonInclude] 
    private const int EffectFrame = 3;
    
    [JsonInclude]
    private Vector2 _castPosition;
    [JsonConstructor] public IceSpikesDrawComponent() {}

    public IceSpikesDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling)
        : base(textures, scaling)
    {
        _type = GameObjectComponentType.DrawComponent;
        
        const int spellFrameWidth = 193;
        const int spellFrameHeight = 112;

        const int spellAftereffectFrameWidth = 33;
        const int spellAftereffectFrameHeight = 32;

        FramesPerSecond = 12;
        
        AddAnimationMatrix("spell_cast", 4,1, 0, 0, spellFrameWidth, spellFrameHeight);
        AddAnimationMatrix("spell_hold", 8,1, 0, 0, spellFrameWidth, spellFrameHeight);
        AddAnimationMatrix("spell_release", 6,1, 0, 0, spellFrameWidth, spellFrameHeight);
        AddAnimationMatrix("spell_aftereffect", 34,1, 0, 0, spellAftereffectFrameWidth, spellAftereffectFrameHeight);
        AddAnimationMatrix("spell_end", 1,1, 0, 0, spellFrameWidth, spellFrameHeight);

        
        CurrentAnimation = "spell_end";

    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as IceSpikesSpell;
        if (memberName == AnimationCaller)
        {
            _castPosition = ConditionsCollection.GetIceSpellAim() - IceSpikesSpellData.CenterOffset;
            owner!.SetNewAttackOffset(IceSpikesSpellData.OffsetToSpell + new Point(384, 64));
            owner!.SetGameObjectInitialPosition(_castPosition);
            PlayAnimation("spell_cast");
        }
        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as IceSpikesSpell;
        if (CurrentAnimation is "spell_hold" or "spell_release"  && IceSpikesSpellData.DamageFrames.Contains(RowIndex))
        {
            owner!.DealDamage();
        }

        if (CurrentAnimation == "spell_release" && RowIndex == EffectFrame)
        {
            ((ISpell)owner)!.AddSpellEffect(owner._id, owner._position, SpellEffectData.NumberOfIceSpellEffects, SpellEffects.Ice);
            owner!.TriggerSpellEffectAnimation(this, gameTime);
        }
    }

    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as IceSpikesSpell;
        switch (name)
        {
            case "spell_cast":
                CurrentAnimation = "spell_hold";
                owner!.SetNewAttackHitbox(
                    new Rectangle(
                        _castPosition.ToPoint(),
                        IceSpikesSpellData.SpellHitboxSize)
                    );
                break;
            
            case "spell_hold":
                CurrentAnimation = "spell_release";
                break;
            case "spell_release": ;
                CurrentAnimation = "spell_end";
                owner!.SetNewAttackHitbox(Rectangle.Empty);
                break;

        }
    }

    public override void Initialize()
    {
        
    }
}