using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Objects;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers.Sound;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class FlyingEyeDrawComponent : LayeredDrawComponent, IDamageDealer
{
    
    private enum Directions
    {
        None,
        TowardsPlayer
    }

    [JsonInclude]
    private Directions _currentDirection;
    [JsonInclude]
    private Rectangle _flyingEyeHitbox;
    [JsonInclude]
    private Rectangle _flyingEyeAttackHitbox;
    [JsonInclude]
    private bool _isAttacking;
    [JsonInclude]
    private bool _isTakingDamage;
    [JsonInclude]
    private bool _isDying;

    [JsonInclude]
    private float _currentTime;

    private const float IntervalBetweenAttacks = 1.5f;
    
    private const int HighFramerate = 8;
    private const int NormalFramerate = 4;
    private const int LowFrameRate = 1;
    
    private const int HealthLossFrame = 0;
    private const int DamageDealingFrame = 3;

    private const string TriggerDamageAnimation = "TriggerDamageAnimation";
    
    [JsonConstructor]
    public FlyingEyeDrawComponent() {}
    public FlyingEyeDrawComponent(Dictionary<string, FileBackedTexture2D> layeredTextures, Vector2 scale) : base(layeredTextures,
        scale)
    {
        const int singleAnimationFrameHeight = 100;
        const int singleAnimationFrameWidth = 150;
        FramesPerSecond = HighFramerate;

        GameGlobals._inputManager.GetMovementDirection();
        
        AddAnimationMatrix("Attack", 8, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Flight", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Idle", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Hurt", 4, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Death", 4, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Dead", 4, 1, 0, 3, singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "Flight";
        _currentDirection = Directions.None;
        _isAttacking = false;
        _isDying = false;
        _type = GameObjectComponentType.DrawComponent;
    }

    private Enemy OwnerAsEnemy()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (owner is Enemy enemy)
        {
            return enemy;
        }
        throw new NullReferenceException("Null reference in ownerAsEnemy typecast in FlyingEyeEnemyDrawComponent.");
    }

    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as FlyingEye;
        _currentTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        FramesPerSecond = HighFramerate;
        _flyingEyeHitbox = owner!.GetSpriteHitbox();
        _flyingEyeAttackHitbox = owner.GetAttackHitbox();
        
        var isPlayerAttacking = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetPlayerAttackState();
        var playerHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteHitbox();
        var playerAttackHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetAttackHitbox();

        if (owner.State.IsDead())
        {
            FramesPerSecond = 4;
            PlayAnimation("Death");
            _isDying = true;
        }
        
        else if ((TakingDamageCondition(playerAttackHitbox, isPlayerAttacking) || memberName == TriggerDamageAnimation) && !owner.State.IsDead())
        {
            FramesPerSecond = NormalFramerate;
            PlayAnimation("Hurt");
            _isTakingDamage = true;
            bool immobilize = memberName != TriggerDamageAnimation;
            owner.Immobilize(immobilize);
            base.Update(gameTime);
            return;
        }
        
        if(WalkingCondition(playerHitbox))
        {
            var toObject = owner.GetSpriteMidPoint() - MoveTowardsPlayerPathfindingComponent.GetTargetPosition(owner.GetSpriteMidPoint());;
            toObject.Normalize();

            var dot = Vector2.Dot(ForwardDirection, toObject);

            PlayAnimation("Flight");
            owner.Immobilize(false);

            SpriteEffect = (dot > RotationThreshold) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            _currentDirection = Directions.TowardsPlayer;    
            
        }
        
        if (AttackCondition(playerHitbox, owner.GetAttackHitbox()))
        {
            _currentTime -= IntervalBetweenAttacks;
            PlayAnimation("Attack");
            _isAttacking = true;
            owner.Immobilize(true);
        }
        else if (IdleCondition())
        {
            FramesPerSecond = HighFramerate;
            PlayAnimation("Idle");
            owner.Immobilize(true);
        } 
        
        _currentDirection = Directions.None;
        base.Update(gameTime);

    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as FlyingEye;

        switch (CurrentAnimation)
        {
            case "Attack" when RowIndex == 1:
                SoundControl.PlaySoundWithoutPause("flying_eye_attack_sound");
                break;
            case "Attack" when RowIndex == DamageDealingFrame:
                owner!.DealDamage(owner.Damage, owner!.GetAttackHitbox());
                break;
            case "Hurt" when RowIndex == HealthLossFrame && ColIndex == HealthLossFrame:
                //OwnerAsEnemy().TakeDamage(player.State.AttackDamage);
                GameGlobals._runStatistics.AddDamageDealt(player.State.AttackDamage);
                break;
            
            case "Death" when RowIndex == 1:
                SoundControl.PlaySoundWithoutPause("flying_eye_death_sound");
                break;
                
        }
    }

    protected override void AnimationDone(string animation)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        switch (CurrentAnimation)
        {
            case "Attack":
                CurrentAnimation = "Flight";
                _isAttacking = false;
                owner.Immobilize(false);
                break;
            
            case "Death":
                CurrentAnimation = "Dead";
                FramesPerSecond = LowFrameRate;
                owner.Immobilize(true);
                owner.SetNewBodyHitbox(Rectangle.Empty);
                owner.SetNewAttackHitbox(Rectangle.Empty);
                OwnerAsEnemy().SetActive(false);
                GetBehavior().SpawnItem();
                GameGlobals._runStatistics.AddEnemyKilled();
                break;
            
            case "Hurt":
                FramesPerSecond = NormalFramerate;
                _isTakingDamage = false;
                owner.Immobilize(false);
                break;
        }

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="playerHitbox"></param>
    /// <param name="attackHitbox"></param>
    /// <returns></returns>
    private bool AttackCondition(Rectangle playerHitbox, Rectangle attackHitbox)
    {
        return ConditionsCollection.EnemyIntersectsCharacter(attackHitbox) && !_isDying && !_isTakingDamage
            && _currentTime >= IntervalBetweenAttacks;
    }

    /// <summary>
    /// If enemy doesn't attack but the player is, and in addition player's attack hitbox collides with the enemy
    /// hitbox then enemy should take damage.
    /// </summary>
    /// <param name="playerAttackHitbox">Hitbox of the player.</param>
    /// <param name="isPlayerAttacking">Current attack state of the player.</param>
    /// <returns></returns>
    private bool TakingDamageCondition(Rectangle playerAttackHitbox, bool isPlayerAttacking)
    {
        return !_isAttacking  &&
               _flyingEyeHitbox.Intersects(playerAttackHitbox) && isPlayerAttacking && !_isDying;
    }

    /// <summary>
    /// If enemy doesnt attack / take damage and doesn't move towards the player then the enemy should stay idle.
    /// </summary>
    /// <returns></returns>
    private bool IdleCondition()
    {
        return !_isDying && !_isTakingDamage && !_isAttacking && _currentDirection == Directions.None;
    }

    /// <summary>
    /// If enemy doesn't attack and distance between enemy and the player is small enough (_idleDistance) and their hitboxes
    /// aren't intersecting and enemy isn't currently taking damage then the enemy should walk towards the player.
    /// </summary>
    /// <param name="playerHitbox">Hitbox of the player.</param>
    /// <returns></returns>
    private bool WalkingCondition(Rectangle playerHitbox)
    {
        return !_isDying && !_isTakingDamage && !_isAttacking &&
               !ConditionsCollection.EnemyIntersectsCharacter(_flyingEyeAttackHitbox);
    }

    
    public override void Initialize()
    {
        
    }
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private FlyingEyeBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                FlyingEyeBehaviorComponent;
        return behavior;
    }

}