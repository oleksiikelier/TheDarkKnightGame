using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Spells.AllySpells;

namespace TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;

public class HealingSpellDrawComponent: LayeredDrawComponent
{
    [JsonInclude] private const string AnimationCaller = "TriggerAnimation";
    
    [JsonInclude]
    private Vector2 _castPosition;
    [JsonConstructor] public HealingSpellDrawComponent() {}

    public HealingSpellDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling)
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
            _castPosition = ConditionsCollection.GetHealSpellAim() - HealingSpellData.CenterOffset;
            owner!.SetGameObjectInitialPosition(_castPosition);
            PlayAnimation("spell_cast");   
        }
        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "spell_hold" && RowIndex % 2 == 0)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as HealingSpell;
            var objects = GameGlobals._gameObjectManager.GetObjectsInRadius(
                owner!.GetSpatialHashPosition(), 128
                );

            foreach (var obj in objects)
            {
                switch (obj)
                {
                    case Ally ally:
                        ally.Heal(owner.HealthRegeneration);
                        break;
                    case Pet pet:
                        pet.Heal(owner.HealthRegeneration);
                        break;
                    case PlayerCharacter player:
                        player.Heal(owner.HealthRegeneration);
                        break;
                }
            }
        }
    }

    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as HealingSpell;
        switch (name)
        {
            case "spell_cast":
                owner!.SetNewBodyHitbox(
                    new Rectangle(_castPosition.ToPoint(), 
                        HealingSpellData.HitboxSize)
                    );
                CurrentAnimation = "spell_hold";
                break;
            
            case "spell_hold":
                owner!.SetNewBodyHitbox(Rectangle.Empty);
                CurrentAnimation = "spell_release";
                break;
            case "spell_release":
                CurrentAnimation = "spell_end";
                break;
        }
    }

    public override void Initialize()
    {
        
    }
}