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

public class HolySwordsDrawComponent: LayeredDrawComponent
{
    [JsonInclude] 
    private const string AnimationCaller = "TriggerAnimation";

    [JsonInclude] 
    private const int EffectFrame = 3;
    
    [JsonInclude]
    private Vector2 _castPosition;
    [JsonConstructor] public HolySwordsDrawComponent() {}

    public HolySwordsDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling)
        : base(textures, scaling)
    {
        _type = GameObjectComponentType.DrawComponent;
        
        const int spellFrameWidth = 193;
        const int spellFrameHeight = 112;

        FramesPerSecond = 12;
        
        AddAnimationMatrix("spell_cast", 4,1, 0, 0, spellFrameWidth, spellFrameHeight);
        AddAnimationMatrix("spell_hold", 8,1, 0, 0, spellFrameWidth, spellFrameHeight);
        AddAnimationMatrix("spell_release", 6,1, 0, 0, spellFrameWidth, spellFrameHeight);
        AddAnimationMatrix("spell_end", 1,1, 0, 0, spellFrameWidth, spellFrameHeight);

        
        CurrentAnimation = "spell_end";

    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (memberName == AnimationCaller)
        {
            _castPosition = ConditionsCollection.GetSwordSpellAim() - HolySwordsSpellData.CenterOffset;
            owner!.SetGameObjectInitialPosition(_castPosition);
            owner!.SetNewAttackOffset(HolySwordsSpellData.OffsetToSpell + new Point(384, 64));
            PlayAnimation("spell_cast");   
        }
        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as HolySwordsSpell;

        if (CurrentAnimation is "spell_hold" or "spell_release"  && HolySwordsSpellData.DamageFrames.Contains(RowIndex))
        {
            owner!.DealDamage();
        }
        
        if (CurrentAnimation == "spell_release" && RowIndex == EffectFrame)
        {
            ((ISpell)owner)!.AddSpellEffect(owner._id, owner._position, SpellEffectData.NumberOfHolySpellEffecs, SpellEffects.Holy);
            owner!.TriggerSpellEffectAnimation(this, gameTime);
        }
    }

    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as HolySwordsSpell;
        switch (name)
        {
            case "spell_cast":
                CurrentAnimation = "spell_hold";
                break;
            
            case "spell_hold":
                owner!.SetNewAttackHitbox(
                    new Rectangle(
                        _castPosition.ToPoint(), 
                        HolySwordsSpellData.SpellHitboxSize)
                );
                CurrentAnimation = "spell_release";
                break;
            
            case "spell_release":
                CurrentAnimation = "spell_end";
                owner!.SetNewAttackHitbox(Rectangle.Empty);
                break;


        }
    }

    public override void Initialize()
    {
        
    }
}