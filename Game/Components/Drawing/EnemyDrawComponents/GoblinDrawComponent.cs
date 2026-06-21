using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Movement;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class GoblinDrawComponent : LayeredDrawComponent
{
    private enum Directions
    {
        None,
        TowardsPlayer
    }

    [JsonInclude]
    private Directions _currentDirection;
    [JsonInclude]
    private Rectangle _goblinHitbox;
    [JsonInclude]
    private Rectangle _goblinAttackHitbox;
    
    [JsonInclude]
    private bool _isAttacking;
    [JsonInclude]
    private bool _isTakingDamage;
    [JsonInclude]
    private bool _isDying;

    [JsonInclude]
    private float _currentTime;

    private const float IntervalBetweenAttacks = 2f;
    
    private const int HighFramerate = 8;
    private const int NormalFramerate = 4;
    private const int LowFrameRate = 1;
    
    private const int HealthLossFrame = 0;
    private const int DamageDealingFrame = 3;
    private const string TriggerDamageAnimation = "TriggerDamageAnimation";
    
    [JsonConstructor]
    public GoblinDrawComponent() {}
    public GoblinDrawComponent(Dictionary<string, FileBackedTexture2D> layeredTextures, Vector2 scale) : base(layeredTextures,
        scale)
    {
        const int singleAnimationFrameHeight = 100;
        const int singleAnimationFrameWidth = 150;
        FramesPerSecond = HighFramerate;

        GameGlobals._inputManager.GetMovementDirection();
        
        AddAnimationMatrix("Attack", 8, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Death", 4, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Dead", 1, 1, 0, 3, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Run", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Idle", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Hurt", 4, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "Run";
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
        throw new NullReferenceException("Null reference in ownerAsEnemy typecast in GoblinDrawComponent.");
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {

        if (CurrentAnimation == "Dead")
        {
            base.Update(gameTime);
            return;
        }
        
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Goblin;
        _currentTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        FramesPerSecond = HighFramerate;
        _goblinHitbox = owner!.GetSpriteHitbox();
        _goblinAttackHitbox = owner.GetAttackHitbox();

        if (owner.State.IsDead())
        {
            FramesPerSecond = 4;
            PlayAnimation("Death");
            _isDying = true;
        }
        else if(memberName == TriggerDamageAnimation)
        {
            FramesPerSecond = NormalFramerate;
            PlayAnimation("Hurt");
            _isTakingDamage = true;
            bool immobilize = memberName != TriggerDamageAnimation;
            owner.Immobilize(immobilize);
            base.Update(gameTime);
            return;
        }
        
        if(WalkingCondition())
        {
            var toObject = owner.GetSpriteMidPoint() - MoveTowardsPlayerPathfindingComponent.GetTargetPosition(owner.GetSpriteMidPoint());
            toObject.Normalize();

            var dot = Vector2.Dot(ForwardDirection, toObject);

            PlayAnimation("Run");
            owner.Immobilize(false);

            SpriteEffect = (dot > 0) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            _currentDirection = Directions.TowardsPlayer;    
            
        }
        
        if (AttackCondition())
        {
            FramesPerSecond = HighFramerate;
            _currentTime -= IntervalBetweenAttacks;
            PlayAnimation("Attack");
            _isAttacking = true;    
            owner.Immobilize(true);
        }
        
        else if (IdleCondition())
        {
            FramesPerSecond = NormalFramerate;
            PlayAnimation("Idle");
            owner.Immobilize(true);
        } 
        
        _currentDirection = Directions.None;
        base.Update(gameTime);

    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Goblin;

        if (CurrentAnimation == "Attack" && RowIndex == DamageDealingFrame)
        {
            owner!.DealDamage(owner.Damage, owner!.GetAttackHitbox());
        }
        
        if (CurrentAnimation == "Hurt" && RowIndex == HealthLossFrame && ColIndex == HealthLossFrame)
        {
            //OwnerAsEnemy().TakeDamage(player.State.AttackDamage);
            GameGlobals._runStatistics.AddDamageDealt(player.State.AttackDamage);
        }
        
    }

    protected override void AnimationDone(string animation)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        switch (CurrentAnimation)
        {
            case "Attack":
                CurrentAnimation = "Run";
                _isAttacking = false;
                owner.Immobilize(false);
                break;
            
            case "Death":
                CurrentAnimation = "Dead";
                FramesPerSecond = LowFrameRate;
                owner.Immobilize(true);
                OwnerAsEnemy().SetActive(false);
                owner!.SetNewAttackHitbox(Rectangle.Empty);
                owner!.SetNewBodyHitbox(Rectangle.Empty);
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
    /// If player hitbox collides with enemy attack hitbox and enought time past since
    /// the last attack (IntervalBetweenAttacks) then enemy should attack again.
    /// </summary>
    /// <returns></returns>
    private bool AttackCondition()
    {
        return ConditionsCollection.EnemyIntersectsCharacter(_goblinAttackHitbox) && _currentTime >= IntervalBetweenAttacks && !_isDying;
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
    /// <returns></returns>
    private bool WalkingCondition()
    {
        return !_isTakingDamage && !ConditionsCollection.EnemyIntersectsCharacter(_goblinAttackHitbox) && !_isDying;
    }

    
    public override void Initialize()
    {
        
    }
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private GoblinBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                GoblinBehaviorComponent;
        return behavior;
    }
    
}