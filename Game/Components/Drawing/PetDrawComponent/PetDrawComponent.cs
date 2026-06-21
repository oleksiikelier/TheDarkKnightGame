using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Runtime.CompilerServices;
using TheDarkKnight.Objects;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;


namespace TheDarkKnight.Game.Components.Drawing.PetDrawComponent;

public class PetDrawComponent: LayeredDrawComponent
{
    [JsonInclude] private const string TriggerDamageAnimation = "TriggerDamageAnimation";
    [JsonInclude] private const string TriggerSpellAnimation = "TriggerPetSpellCastingAnimation";
    [JsonInclude] private const string TriggerAttackAnimation = "TriggerPetAttackAnimation";
    [JsonInclude] private const string TriggerArmorAnimation = "TriggerPetArmorEquipAnimation";
    [JsonInclude] private const string TriggerArmorBreakAnimation = "TriggerPetArmorBreakAnimation";
    [JsonInclude] private const string TriggerReviveAnimation = "TriggerReviveAnimation";
    
    [JsonInclude] private const int DamageDealingFrame = 15;
    
    [JsonInclude] private int _idleDistance; 
    [JsonInclude] private bool _isArmoredAnimation;
    [JsonInclude] private bool _isArmoredState;
    [JsonInclude] private bool _isAttackingAnimation;
    [JsonInclude] private bool _isTakingDamage;
    [JsonInclude] private bool _isArmorBreakAnimation;
    [JsonInclude] private bool _isDyingAnimation;
    [JsonInclude] private bool _isRevivingAnimation;

    [JsonInclude] private const int HighFrameRate = 10;
    [JsonInclude] private const int NormalFrameRate = 8;
    [JsonInclude] private const int LowFrameRate = 4;

    [JsonInclude] private const int EarthSpikesAnimationFrame = 6;
    [JsonInclude] private const int TakeDamageFrame = 3;

    [JsonInclude] private float _regenerationTimer;
    [JsonInclude] private float _damageInverval;
    
    [JsonConstructor]
    public PetDrawComponent() {}

    public PetDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling) 
        : base(textures, scaling)
    {
        const int singleAnimationFrameWidth = 64;
        const int singleAnimationFrameHeight = 64;
        FramesPerSecond = 4;

        _idleDistance = 100;
        _isAttackingAnimation = false;
        _isArmoredAnimation = false;
        _isTakingDamage = false;
        _isArmorBreakAnimation = false;
        _isDyingAnimation = false;
        _isRevivingAnimation = false;
        _regenerationTimer = 0f;
        
        AddAnimationMatrix("usual_idle", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("armored_idle", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        AddAnimationMatrix("usual_run", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("armored_run", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        AddAnimationMatrix("usual_attack_trigger", 12, 1, 0, 0, singleAnimationFrameWidth+1, singleAnimationFrameHeight);
        AddAnimationMatrix("armored_attack_trigger", 11, 1, 0, 0, singleAnimationFrameWidth+1, singleAnimationFrameHeight);
        
        AddAnimationMatrix("usual_hit", 5, 1, 0,0, singleAnimationFrameWidth + 1, singleAnimationFrameHeight);
        AddAnimationMatrix("armored_hit", 5, 1, 0,0, singleAnimationFrameWidth + 1, singleAnimationFrameHeight);
        
        AddAnimationMatrix("armored_attack", 8, 1, 0, 0, singleAnimationFrameWidth + 1, singleAnimationFrameHeight);
        AddAnimationMatrix("usual_attack", 17, 1, 0, 0, singleAnimationFrameWidth + 1, singleAnimationFrameHeight);
        
        AddAnimationMatrix("equip_armor", 11, 1, 0, 0, singleAnimationFrameWidth+1, singleAnimationFrameHeight);
        AddAnimationMatrix("armor_break", 5, 1, 0,0, singleAnimationFrameWidth + 1, singleAnimationFrameHeight);
        AddAnimationMatrix("usual_death", 9, 1, 0,0, singleAnimationFrameWidth + 1, singleAnimationFrameHeight);
        AddAnimationMatrix("dead_body", 1, 1, 0,0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("revive", 9, 1, 0,0, singleAnimationFrameWidth + 1, singleAnimationFrameHeight);

        CurrentAnimation = "usual_idle";
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Pet;
        
        if (memberName == TriggerReviveAnimation)
        {
            FramesPerSecond = 9;
            _isRevivingAnimation = true;
            PlayAnimation("revive");
            owner!.Immobilize(false);
            base.Update(gameTime);
            return;
        }

        if (CurrentAnimation == "dead_body")
        {
            base.Update(gameTime);
            return;
        }
        

        _regenerationTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        _damageInverval += (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        if (owner!.State.IsDead())
        {
            FramesPerSecond = 9;
            PlayAnimation("usual_death");
            _isDyingAnimation = true;
            base.Update(gameTime);
            return;
        }
        else if (memberName == TriggerDamageAnimation && !_isAttackingAnimation && _damageInverval >= 1.5f)
        {
            _damageInverval -= 1.5f;
            FramesPerSecond = NormalFrameRate;
            PlayAnimation(_isArmoredState ? "armored_hit" : "usual_hit");
            _isTakingDamage = true;
            owner.Immobilize(true);
            base.Update(gameTime);
            return;
        }

        if (_regenerationTimer >= PetData.RegenerationInverval)
        {
            _regenerationTimer -= PetData.RegenerationInverval;
            owner.Heal(PetData.InitialHealthRegeneration);
        }
        
        // Right now the ally either walking towards the player
        // with the help of MoveTowardsPlayerSimpleComponent
        // and playing the corresponding animation or,
        // he is idle if he is close enough to the player.
        if (!_isAttackingAnimation && !_isTakingDamage && !_isArmoredAnimation && !_isArmorBreakAnimation && !_isDyingAnimation && !_isRevivingAnimation)
        {
            FramesPerSecond = NormalFrameRate;

            var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteHitbox().Center.ToVector2();
            var ownerMidPoint = owner.GetSpriteHitbox().Center.ToVector2();
            var toObject = (owner.GetSpriteMidPoint() - playerMidPoint);
            toObject.Normalize();

            if(Vector2.Distance(playerMidPoint, ownerMidPoint) <= _idleDistance)
            {
                PlayAnimation(_isArmoredState ? "armored_idle" : "usual_idle");
                owner.Immobilize(true);
            }
            else
            {
                PlayAnimation(_isArmoredState ? "armored_run" : "usual_run");
                SpriteEffect = (owner._velocity.X < 0) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                owner.Immobilize(false);   
            }
        }

        if (memberName == TriggerArmorAnimation)
        {
            FramesPerSecond = HighFrameRate;
            PlayAnimation("equip_armor");
            _isArmoredState = true;
            owner.IsArmored = _isArmoredState;
            _isArmoredAnimation = true;
            owner.Immobilize(true);
        }
        else if (memberName == TriggerAttackAnimation)
        {
            FramesPerSecond = _isArmoredState ? HighFrameRate + 2 : NormalFrameRate;
            PlayAnimation(_isArmoredState ? "armored_attack" : "usual_attack");
            _isAttackingAnimation = true;
            owner.Immobilize(true);
        }
        else if (memberName == TriggerSpellAnimation)
        {
            FramesPerSecond = HighFrameRate;
            PlayAnimation(_isArmoredState ? "armored_attack_trigger" : "usual_attack_trigger");
            _isAttackingAnimation = true;
            owner.Immobilize(true);
        }
        else if (memberName == TriggerArmorBreakAnimation && _isArmoredState)
        {
            FramesPerSecond = NormalFrameRate;
            PlayAnimation("armor_break");
            _isArmorBreakAnimation = true;
            owner.Immobilize(true);
        }
        
        base.Update(gameTime);   

    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {

        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Pet;

        if (CurrentAnimation.Contains("attack_trigger") && RowIndex == EarthSpikesAnimationFrame)
        {
            owner!.TriggerEarthSpikesSpellAnimation(this, gameTime);
        }

        if (CurrentAnimation is "usual_attack" && RowIndex == DamageDealingFrame)
        {
            owner!.DealDamage();
        }
        
        if (CurrentAnimation is "armored_attack" && RowIndex == DamageDealingFrame)
        {
            owner!.DealDamage();
        }
        
    }

    protected override void AnimationDone(string animation)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Pet;

        if (CurrentAnimation == "equip_armor")
        {
            _isArmoredAnimation = false;
            owner!.IsArmored = true;
            owner.Immobilize(false);
        }
        else if (CurrentAnimation.Contains("attack"))
        {
            _isAttackingAnimation = false;
            owner!.Immobilize(false);
        }
        else if (CurrentAnimation.Contains("hit"))
        {
            _isTakingDamage = false;
            owner!.Immobilize(false);
        }
        else if (CurrentAnimation == "armor_break")
        {
            _isArmorBreakAnimation = false;
            _isArmoredState = false;
            owner!.IsArmored = _isArmoredState;
            CurrentAnimation = "usual_idle";
            owner.Immobilize(false);
        }
        else if (CurrentAnimation == "usual_death")
        {
            CurrentAnimation = "dead_body";
            _isDyingAnimation = false;
            owner!.SetNewAttackHitbox(Rectangle.Empty);
            owner!.SetNewBodyHitbox(Rectangle.Empty);
            owner!.SetNewStationaryEffectHitbox(
                new Rectangle(
                    owner._position.ToPoint() + new Point(32, 48), 
                    new Point(64, 64)
                    )
            );
            
        }
        else if(CurrentAnimation == "revive")
        {
            CurrentAnimation = "usual_run";
            owner!._isActive = true;
            _isDyingAnimation = false;
            _isRevivingAnimation = false;
            _isAttackingAnimation = false;
            _isArmoredAnimation = false;
            _isTakingDamage = false;
            _isArmorBreakAnimation = false;
            owner!.SetNewAttackHitbox(PetData.AttackHitbox);
            owner!.SetNewBodyHitbox(PetData.Hitbox);
            owner!.SetNewStationaryEffectHitbox(Rectangle.Empty);
            
        }
}

    public override void Initialize()
    {
        
    }
}