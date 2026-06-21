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
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Components.Movement;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class MushroomEnemyDrawComponent: LayeredDrawComponent
{
    private enum Directions
    {
        None,
        TowardsPlayer
    }

    [JsonInclude]
    private Directions _currentDirection;
    [JsonInclude]
    private Rectangle _mushroomHitbox;
    [JsonInclude]
    private Rectangle _mushroomAttackHitbox;
    
    [JsonInclude]
    private bool _isAttacking;
    [JsonInclude]
    private bool _isTakingDamage;
    [JsonInclude]
    private bool _isDying;
    [JsonInclude]
    private float _currentTime;
    
    private const float IntervalBetweenAttacks = 3f;
    private const int HighFramerate = 8;
    private const int NormalFramerate = 4;
    private const int LowFrameRate = 1;
    
    private const int DeathSoundFrame = 0;
    private const int HealthLossFrame = 0;
    private const int AttackSoundFrame = 2;
    private const int DamageDealingFrame = 5;
    
    private const string TriggerDamageAnimation = "TriggerDamageAnimation";
    
    [JsonConstructor]
    public MushroomEnemyDrawComponent() {}
    public MushroomEnemyDrawComponent(Dictionary<string, FileBackedTexture2D> layeredTextures, Vector2 scale) : base(layeredTextures,
        scale)
    {

        const int singleAnimationFrameHeight = 100;
        const int singleAnimationFrameWidth = 150;
        FramesPerSecond = HighFramerate;
        
        AddAnimationMatrix("Run", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Attack", 8, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);
        
        AddAnimationMatrix("Idle", 4, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Hurt", 4, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("Death", 4, 1, 0, 0,singleAnimationFrameWidth, singleAnimationFrameHeight);

        AddAnimationMatrix("Dead", 1, 1, 0, 3,singleAnimationFrameWidth, singleAnimationFrameHeight);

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
        throw new NullReferenceException("Null reference in ownerAsEnemy typecast in MushroomEnemyDrawComponent.");
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Mushroom;
        _currentTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

        FramesPerSecond = HighFramerate;
        _mushroomHitbox = owner!.GetSpriteHitbox();
        _mushroomAttackHitbox = owner.GetAttackHitbox();
        
        var playerHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteHitbox();

        if (owner.State.IsDead())
        {
            FramesPerSecond = 4;
            _isDying = true;
            PlayAnimation("Death");
        }
        else if (memberName == TriggerDamageAnimation)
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
            FramesPerSecond = 8;
            var toObject = owner.GetSpriteMidPoint() - MoveTowardsPlayerPathfindingComponent.GetTargetPosition(owner.GetSpriteMidPoint());
            toObject.Normalize();

            // Dot product tells us if one point lies behind another point. So if it's positive it means
            // that the player is in front of the enemy and if it's negative it means that the enemy
            // is behind the player.
            var dot = Vector2.Dot(ForwardDirection, toObject);

            PlayAnimation("Run");
            owner.Immobilize(false);

            // By using this information we can flip the sprite of the enemy in order
            // for it to look more appropriate hence avoiding the case where it runs in the direction of the player 
            // but the sprite is looking in the opposite direction. Since we are taking the midpoints there is 
            // a small threshhold (RotationThreshold) instead of 0.

            SpriteEffect = (dot > RotationThreshold) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            _currentDirection = Directions.TowardsPlayer;
            
        }
        
        if (AttackCondition(playerHitbox))
        {
            FramesPerSecond = 8;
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
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Mushroom;
        
        if (CurrentAnimation == "Attack")
        {
            switch (RowIndex)
            {
                case AttackSoundFrame:
                    SoundControl.PlaySoundWithoutPause("mushroom_attacking");
                    break;
                case DamageDealingFrame:
                    owner!.DealDamage(owner.Damage, owner.GetAttackHitbox());
                    break;
            }
        }

        if (CurrentAnimation == "Hurt" && RowIndex == HealthLossFrame && ColIndex == HealthLossFrame)
        {
            //OwnerAsEnemy().TakeDamage(player.State.AttackDamage);
            GameGlobals._runStatistics.AddDamageDealt(player.State.AttackDamage);
        }

        if (CurrentAnimation == "Death" && RowIndex == DeathSoundFrame && ColIndex == DeathSoundFrame)
        {
            SoundControl.PlaySoundWithoutPause("mushroom_dying");
        }
    }

    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        switch (name)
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
    /// If player hitbox collides with enemy attack hitbox and enought time past since
    /// the last attack (IntervalBetweenAttacks) then enemy should attack again.
    /// </summary>
    /// <param name="playerHitbox">Hitbox of the player.</param>
    /// <returns></returns>
    private bool AttackCondition(Rectangle playerHitbox)
    {
        return ConditionsCollection.EnemyIntersectsCharacter(_mushroomAttackHitbox)
               && _currentTime >= IntervalBetweenAttacks && !_isDying;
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
        return !_isTakingDamage && 
               !ConditionsCollection.EnemyIntersectsCharacter(_mushroomAttackHitbox)
                                && !_isDying;
    }

    
    public override void Initialize()
    {
        
    }
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private MushroomBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                MushroomBehaviorComponent;
        return behavior;
    }
}