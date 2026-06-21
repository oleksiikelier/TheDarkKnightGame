using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Movement;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class MimicDrawComponent: LayeredDrawComponent
{
    private enum Directions
    {
        None,
        TowardsPlayer
    }
    [JsonInclude]
    private Directions _currentDirection;
    
    [JsonInclude]
    private bool _isDying;
    [JsonInclude]
    private bool _isAttacking;
    [JsonInclude]
    private bool _isTakingDamage;

    [JsonInclude]
    private float _timeSinceLastDamage;
    [JsonInclude] 
    private float _timeSinceLastAttack;

    private const float IntervalBetweenAttacks = 3f;
    
    [JsonConstructor] public MimicDrawComponent() {}

    public MimicDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling) 
        : base(textures, scaling)
    {
        _type = GameObjectComponentType.DrawComponent;

        const int singleAnimationFrameWidth = 108;
        const int singleAnimationFrameHeight = 108;
        FramesPerSecond = 6;
        
        AddAnimationMatrix("crawl", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("attack", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("idle_hidden", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("idle_revealed", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("death", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("chest", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("dead", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("hit", 2, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "idle_revealed";

        _currentDirection = Directions.None;
        _isDying = false;
        _isAttacking = false;
        _isTakingDamage = false;
        _timeSinceLastDamage = 0;
        _timeSinceLastAttack = 0;

    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Mimic;
        FramesPerSecond = 6;

        _timeSinceLastDamage += (float)gameTime.ElapsedGameTime.TotalSeconds;
        _timeSinceLastAttack += (float)gameTime.ElapsedGameTime.TotalSeconds;


        var isPlayerAttacking = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetPlayerAttackState();
        var playerAttackHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetAttackHitbox();

        if (owner!.State.IsDead())
        {
            FramesPerSecond = 4;
            PlayAnimation("death");
            _isDying = true;
        }
        else if ((TakingDamageCondition(playerAttackHitbox, isPlayerAttacking) || memberName == "TriggerDamageAnimation") && !owner!.State.IsDead())
        {
            FramesPerSecond = 2;
            _isTakingDamage = true;
            PlayAnimation("hit");
            owner!.Immobilize(true);
            base.Update(gameTime);
            return;
        }

        
        if (WalkingCondition())
        {
            
            var toObject = owner!.GetSpriteMidPoint() - MoveTowardsPlayerPathfindingComponent.GetTargetPosition(owner!.GetSpriteMidPoint());
            toObject.Normalize();
            var dot = Vector2.Dot(ForwardDirection, toObject);
            SpriteEffect = (dot > 0) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            PlayAnimation("crawl");
            owner!.Immobilize(false);
            _currentDirection = Directions.TowardsPlayer;
        }

        if(AttackCondition())
        {
            _timeSinceLastAttack -= IntervalBetweenAttacks;
            PlayAnimation("attack");
            _isAttacking = true;
            owner!.Immobilize(true);
        }
        else if(IdleCondition())
        {
            PlayAnimation("idle_revealed");
            owner!.Immobilize(true);
        }

        _currentDirection = Directions.None;
        base.Update(gameTime);
    }

    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Mimic;
        switch (name)
        {
            case "attack":
                CurrentAnimation = "crawl";
                _isAttacking = false;
                owner!.Immobilize(false);
                break;
            
            case "hit":
                _isTakingDamage = false;
                owner!.Immobilize(false);
                break;
                
            case "death":
                CurrentAnimation = "dead";
                owner!.SetActive(false);
                owner!.SetNewAttackHitbox(Rectangle.Empty);
                owner!.SetNewBodyHitbox(Rectangle.Empty);
                owner!.Immobilize(true);
                GetBehavior().SpawnItem();
                GameGlobals._runStatistics.AddEnemyKilled();
                break;
            

        }
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Mimic;
        
        switch (CurrentAnimation)
        {
            case "attack" when RowIndex == 2:
                SoundControl.PlaySoundWithoutPause("mimic_attack_sound");
                owner!.DealDamage(owner.Damage, owner!.GetAttackHitbox());
                break;
            
            case "hit" when RowIndex == 0:
                //owner!.TakeDamage(player.State.AttackDamage);
                GameGlobals._runStatistics.AddDamageDealt(player.State.AttackDamage);
                break;
            
            case "death" when RowIndex == 0:
                SoundControl.PlaySoundWithoutPause("mimic_death_sound");
                break;
        }
    }


    public override void Initialize()
    {
        
    }

    private bool AttackCondition()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Mimic;
        return ConditionsCollection.EnemyIntersectsCharacter(owner!.GetAttackHitbox()) && _timeSinceLastAttack >= IntervalBetweenAttacks && !_isDying;
    }
    
    private bool WalkingCondition()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        return !_isDying && !_isTakingDamage && !ConditionsCollection.EnemyIntersectsCharacter(owner!.GetAttackHitbox());
    }
    
    private bool IdleCondition()
    {
        return !_isDying && !_isTakingDamage && !_isAttacking &&_currentDirection == Directions.None;
    }

    private bool TakingDamageCondition(Rectangle playerAttackHitbox, bool isPlayerAttacking)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Mimic;
        return owner!.GetSpriteHitbox().Intersects(playerAttackHitbox) && isPlayerAttacking;
    }
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private MimicBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                MimicBehaviorComponent;
        return behavior;
    }
}