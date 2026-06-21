using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Components.Movement;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class SkeletonEnemyDrawComponent : AnimatedDrawComponent
{
    private enum Directions
    {
        None,
        TowardsPlayer
    }
    
    [JsonInclude]
    private Directions _currentDirection;
    [JsonInclude]
    private Rectangle _skeletonHitbox;

    [JsonInclude] private Rectangle _skeletonAttackHitbox;
    [JsonInclude]
    private Rectangle _playerHitbox;
    [JsonInclude]
    private Rectangle _playerAttackHitbox;
    
    [JsonInclude]
    private bool _isAttacking;

    [JsonInclude] private bool _isDying;
    [JsonInclude]
    private bool _isTakingDamage; 

    [JsonInclude]
    private float _currentTime;
    [JsonInclude]
    private readonly Vector2 _forwardDirection = new Vector2(1, 0);
    
    // We will need low frame rate for animations like idling and taking damage,
    // since they have significantly fewer sprites.
    private const int NormalFramerate = 12;
    private const int LowFramerate = 4;
    
    // Specific frames for sound allignment.
    private const int AttackSoundFrame = 3;
    private const int HealthDecreaseSoundFrame = 0;
    private const int DeathSoundFrame = 4;

    private const string TriggerDamageAnimation = "TriggerDamageAnimation";

    private const float AttackDuration = 2f;
    
    [JsonConstructor]
    public SkeletonEnemyDrawComponent() {}
    public SkeletonEnemyDrawComponent(FileBackedTexture2D texture, Vector2 scaling) : base(texture, scaling)
    {
        const int singleAnimationFrameHeight = 63;
        const int singleAnimationFrameWidth = 64;

        FramesPerSecond = NormalFramerate;
        
        GameGlobals._inputManager.GetMovementDirection();
           
        AddAnimation(13, 15, 0, "skeleton_attacking", singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimation(13, 70, 0, "skeleton_dying", singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimation(12, 144, 0, "skeleton_walking", singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimation(4, 207, 0, "skeleton_idle", singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimation(3, 270, 0, "skeleton_taking_damage", singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimation(1, 70, 12, "skeleton_dead", singleAnimationFrameWidth, singleAnimationFrameHeight);
        
        _isAttacking = false;
        _isDying = false;
        CurrentAnimation = "skeleton_walking";
        _currentDirection = Directions.None;
        _type = GameObjectComponentType.DrawComponent;
    }

    /// <summary>
    /// Instead of giving the constructor reference to the Skeleton: Enemy class we can use type casting.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NullReferenceException">Despite it cannot be null IDE complains about it,
    /// so I added the null check.</exception>
    private Enemy OwnerAsEnemy()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (owner is Enemy enemy)
        {
            return enemy;
        }
        
        throw new NullReferenceException("Null reference in ownerAsEnemy typecast in SkeletonEnemyDrawComponent.");
    }
    
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Skeleton;
        _currentTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        var isPlayerAttacking = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetPlayerAttackState();
        var playerPos = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position;
        FramesPerSecond = NormalFramerate;
        _skeletonHitbox = owner!.GetSpriteHitbox();
        _skeletonAttackHitbox = owner.GetAttackHitbox();
        _playerHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteHitbox();
        _playerAttackHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetAttackHitbox();

        if (owner!.State.IsDead())
        {
            FramesPerSecond = 13;
            PlayAnimation("skeleton_dying");
            _isDying = true;
        }
        else if(TakingDamageCondition(_playerAttackHitbox, isPlayerAttacking) || memberName == TriggerDamageAnimation)
        {
            PlayAnimation("skeleton_taking_damage");
            _isTakingDamage = true;
            owner.Immobilize(true);
            base.Update(gameTime);
            return;
        }
        
        if(WalkingCondition())
        {
            
            var toObject = owner._position - MoveTowardsPlayerPathfindingComponent.GetTargetPosition(owner.GetSpriteMidPoint());
            toObject.Normalize();

            // Dot product tells us if one point lies behind another point. So if it's positive it means
            // that the player is in front of the skeleton and if it's negative it means that the skeleton
            // is behind the player.
            var dot = Vector2.Dot(_forwardDirection, toObject);

            PlayAnimation("skeleton_walking");
            owner.Immobilize(false);

            // By using this information we can flip the sprite of the skeleton in order
            // for it to look more appropriate hence avoiding the case where it runs in the direction of the player 
            // but the sprite is looking in the opposite direction.

            SpriteEffect = (dot > -0.5f) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            _currentDirection = Directions.TowardsPlayer;    
            
        }

        
        // If hitboxes are intersecting attack animation will be played.
        // Otherwise, if skeleton isn't attacking and doesn't run towards the player,
        // then he is idle.
        // Finally, we would like to skeleton taking damage and die otherwise.
        if (AttackCondition(_playerHitbox, owner.State.IsDead()))
        {
            _currentTime -= AttackDuration;
            PlayAnimation("skeleton_attacking");
            _isAttacking = true;    
            owner.Immobilize(true);
        }
        else if (IdleCondition())
        {
            FramesPerSecond = LowFramerate;
            PlayAnimation("skeleton_idle");
            owner.Immobilize(true);
        } 
        
        _currentDirection = Directions.None;
        base.Update(gameTime);

    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Skeleton;
        
        if (CurrentAnimation == "skeleton_attacking" && FrameIndex == AttackSoundFrame)
        {
            SoundControl.PlaySoundWithoutPause("skeleton_attacking");
            owner!.DealDamage(owner.Damage, owner.GetAttackHitbox());
            
        }

        if (CurrentAnimation == "skeleton_taking_damage" && FrameIndex == HealthDecreaseSoundFrame)
        {
            //OwnerAsEnemy().TakeDamage(player.State.AttackDamage); 
            GameGlobals._runStatistics.AddDamageDealt(player.State.AttackDamage);
        }

        if (CurrentAnimation == "skeleton_dying" && FrameIndex == DeathSoundFrame)
        {
            SoundControl.PlaySoundWithoutPause("skeleton_dying");
        }
    }

    protected override void AnimationDone(string animation)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Skeleton;
        switch (CurrentAnimation)
        {
            case "skeleton_attacking":
                CurrentAnimation = "skeleton_walking";
                _isAttacking = false;
                owner!.Immobilize(false);
                break;
            
            case "skeleton_dying":
                CurrentAnimation = "skeleton_dead";
                owner!.Immobilize(true);
                owner.SetActive(false);
                owner.SetNewBodyHitbox(Rectangle.Empty);
                owner.SetNewAttackHitbox(Rectangle.Empty);
                GetBehavior().SpawnItem();
                GameGlobals._runStatistics.AddEnemyKilled();
                break;
            
            case "skeleton_taking_damage":
                FramesPerSecond = NormalFramerate;
                _isTakingDamage = false;
                owner!.Immobilize(false);
                break;
        }
        
    }

    /// <summary>
    /// If player hitbox collides with skeleton attack hitbox and enought time past since
    /// the last attack (AttackDuration) then the skeleton should attack again.
    /// </summary>
    /// <param name="playerHitbox">Hitbox of the player.</param>
    /// <param name="isSkeletonDead"></param>
    /// <returns></returns>
    private bool AttackCondition(Rectangle playerHitbox, bool isSkeletonDead)
    {
        return ConditionsCollection.EnemyIntersectsCharacter(_skeletonAttackHitbox) 
               && !isSkeletonDead && _currentTime >= AttackDuration;
    }

    /// <summary>
    /// If skeleton isn't attacking and player is, and in addition player's attack hitbox collides with skeleton
    /// hitbox then skeleton should take damage.
    /// </summary>
    /// <param name="playerAttackHitbox"></param>
    /// <param name="isPlayerAttacking"></param>
    /// <returns></returns>
    private bool TakingDamageCondition(Rectangle playerAttackHitbox, bool isPlayerAttacking)
    {
        return !_isDying && !_isAttacking  && _skeletonHitbox.Intersects(playerAttackHitbox) && isPlayerAttacking;
    }

    /// <summary>
    /// If skeleton isn't attacking / taking damage and doesn't move towards palyer then he should stay idle.
    /// </summary>
    /// <returns></returns>
    private bool IdleCondition()
    {
        return !_isDying && !_isTakingDamage && !_isAttacking && _currentDirection == Directions.None;
    }

    /// <summary>
    /// If skeleton isn't attacking and distance between him and player is small enough (_idleDistance) and their hitboxes
    /// aren't intersecting and skeleton isn't currently taking damage then the skeleton should walk towards the player.
    /// </summary>
    /// <returns></returns>
    private bool WalkingCondition()
    {
        return !_isDying && !_isTakingDamage && !_isAttacking && !ConditionsCollection.EnemyIntersectsCharacter(_skeletonAttackHitbox);
    }
    
    public override void Initialize()
    {
    }
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private SkeletonBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                SkeletonBehaviorComponent;
        return behavior;
    }
}