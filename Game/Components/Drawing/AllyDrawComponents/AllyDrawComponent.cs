using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Objects;
using System.Linq;

namespace TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;

public class AllyDrawComponent : LayeredDrawComponent
{
    [JsonInclude] private int _idleDistance;
    [JsonInclude] private bool _isAttacking;
    [JsonInclude] private bool _isDying;
    [JsonInclude] private bool _isReviving;
    [JsonInclude] private bool _isTakingDamage;
    
    [JsonInclude] private const int TriggerFrame = 4;
    [JsonInclude] private const int TakeDamageFrame = 3;
    
    [JsonInclude] private const string TriggerDamageAnimation = "TriggerDamageAnimation";
    [JsonInclude] private const string TriggerReviveAnimation = "TriggerReviveAnimation";

    [JsonInclude] private string _lastSpellCaller;
    [JsonInclude] private readonly List<string> _spellsCallers = [
        "TriggerAllyFireSpellCasting", 
        "TriggerAllyHolySwordsSpellCasting", 
        "TriggerAllyIceSpellCasting", 
        "TriggerAllyHealingSpellCasting"
    ];

    [JsonInclude] private float _damageTimer;
    [JsonInclude] private const float TimeBetweenDamage = 1.5f;
        
    [JsonConstructor]
    public AllyDrawComponent()
    {
    }

    public AllyDrawComponent(Dictionary<string, FileBackedTexture2D> allyLayeredTexture, Vector2 scaling) : base(
        allyLayeredTexture, scaling)
    {
        FramesPerSecond = 10;
        _idleDistance = 100;
        const int singleFrameWidth = 193;
        const int singleFrameHeight = 112;

        AddAnimationMatrix("attack", 10, 1, 0, 0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("idle", 8, 1, 0, 0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("walk", 10, 1, 0, 0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("hurt", 5, 1, 0, 0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("death", 11, 1, 0, 0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("revive", 11, 1, 0, 0, singleFrameWidth, singleFrameHeight);
        AddAnimationMatrix("dead", 1, 1, 0, 0, singleFrameWidth, singleFrameHeight);

        CurrentAnimation = "idle";
        _isAttacking = false;
        _isDying = false;
        _isTakingDamage = false;
        _isReviving = false;
        _damageTimer = 0;
    }

    public Ally OwnerAsAlly()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (owner is Ally ally)
        {
            return ally;
        }
        throw new NullReferenceException("Null reference in OwnerAsAlly typecast in AllyDrawComponent.");
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Ally;
        
        if (memberName == TriggerReviveAnimation)
        {
            PlayAnimation("revive");
            _isReviving = true;
            owner!.Immobilize(false);
            base.Update(gameTime);
            return;
        }

        if (CurrentAnimation == "dead")
        {
            base.Update(gameTime);
            return;
        }
        
        _damageTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        if (owner!.State.IsDead())
        {
            FramesPerSecond = 12;
            owner.Immobilize(true);
            PlayAnimation("death");
            base.Update(gameTime);
            return;
        }
        else if (memberName == TriggerDamageAnimation && _damageTimer >= TimeBetweenDamage && IsAnimationAllowed())
        {
            _damageTimer -= TimeBetweenDamage;
            FramesPerSecond = 5;
            PlayAnimation("hurt");
            _isTakingDamage = true;
            base.Update(gameTime);
            return;
        }
        
        var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
        var toObject = (owner.GetSpriteMidPoint() - playerMidPoint);
        toObject.Normalize();
        var dot = Vector2.Dot(ForwardDirection, toObject);
        
        // Right now the ally either walking towards the player
        // with the help of MoveTowardsPlayerSimpleComponent
        // and playing the corresponding animation or,
        // he is idle if he is close enough to the player.
        if (IsAnimationAllowed())
        {
            if(Vector2.Distance(playerMidPoint, owner.GetSpriteMidPoint()) <= _idleDistance)
            {
                PlayAnimation("idle");
               owner.Immobilize(true);
            }
            else
            {
                PlayAnimation("walk");
                SpriteEffect = (dot > 0) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                owner.Immobilize(false);   
            }

            foreach (var spellCaller in _spellsCallers.Where(spellCaller => memberName == spellCaller))
            {
                FramesPerSecond = 10;
                _lastSpellCaller = spellCaller;
                _isAttacking = true;
                PlayAnimation("attack");
                owner.Immobilize(true);
            }
            
        }
        
        
        base.Update(gameTime);
    }
    
    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "attack" && RowIndex == TriggerFrame)
        {
            switch (_lastSpellCaller)
            {
                case "TriggerAllyFireSpellCasting":
                    OwnerAsAlly().TriggerFireSpellAnimation(this, gameTime);
                    break;
                case "TriggerAllyHolySwordsSpellCasting":
                    OwnerAsAlly().TriggerHolySwordsSpellAnimation(this, gameTime);
                    break;
                case "TriggerAllyIceSpellCasting":
                    Console.WriteLine("is casted");
                    OwnerAsAlly().TriggerIceSpikesSpellAnimation(this, gameTime);
                    break;
                case "TriggerAllyHealingSpellCasting":
                    OwnerAsAlly().TriggerHealingSpellAnimation(this, gameTime);
                    break;
            }
        }
        
    }
    

    protected override void AnimationDone(string animation)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Ally;
        
        switch (animation)
        {
            case "attack":
                owner!.DecreaseMana(1f);
                _isAttacking = false;
                _lastSpellCaller = "";
                break;
            
            case "hurt":
                _isTakingDamage = false;
                break;
            
            case "death":
                CurrentAnimation = "dead";
                _isDying = false;
                owner!.SetNewAttackHitbox(Rectangle.Empty);
                owner!.SetNewBodyHitbox(Rectangle.Empty);
                owner!.SetNewStationaryEffectHitbox(
                    new Rectangle(
                        owner._position.ToPoint() + new Point(20, 80), 
                        new Point(150, 90))
                    );
                break;
            
            case "revive":
                CurrentAnimation = "idle";
                FramesPerSecond = 11;
                
                _isReviving = false;
                _isDying = false;
                _isAttacking = false;
                _isTakingDamage = false;
                
                owner!.SetNewAttackHitbox(AllyData.Hitbox);
                owner!.SetNewBodyHitbox(AllyData.AttackHitbox);
                owner!.SetNewStationaryEffectHitbox(Rectangle.Empty);
                break;
                
        }
    }

    private bool IsAnimationAllowed()
    {
        return !_isDying && !_isAttacking && !_isTakingDamage && !_isReviving;
    }
    
    public override void Initialize()
    {
        
    }
}

