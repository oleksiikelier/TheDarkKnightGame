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


namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class BringerOfDeathDrawComponent: LayeredDrawComponent
{
    
    private enum Directions
    {
        None,
        TowardsPlayer
    }
    [JsonInclude]
    private Directions _currentDirection;
    
    [JsonInclude]
    private bool _isCasting;
    [JsonInclude]
    private bool _isDying;
    [JsonInclude]
    private bool _isTakingDamage;

    [JsonInclude]
    private float _timeSinceLastCast;
    [JsonInclude]
    private float _timeSinceLastDamage;
    [JsonInclude] 
    private float _timeSinceLastAttack;

    private const int IdleDistance = 300;
    private const float IntervalBetweenCasts = 8f;
    private const int SpellCastFrame = 7;
    private const int HealthLossFrame = 0;

    [JsonConstructor]
    public BringerOfDeathDrawComponent(){}

    public BringerOfDeathDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scale) 
        : base(textures, scale)
    {
        _type = GameObjectComponentType.DrawComponent;

        const int singleAnimationFrameWidth = 141;
        const int singleAnimationFrameHeight = 93;
        FramesPerSecond = 8;

        AddAnimationMatrix("idle", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("walk", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("death", 10, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("dead", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("cast", 9, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("hurt", 3, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "idle";
        
        _currentDirection = Directions.None;
        _isCasting = false;
        _isDying = false;
        _timeSinceLastCast = 0;
        _timeSinceLastDamage = 0;
        _timeSinceLastAttack = 0;

    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as BringerOfDeath;
        
        FramesPerSecond = 8;
        _timeSinceLastCast += (float)gameTime.ElapsedGameTime.TotalSeconds;
        _timeSinceLastDamage += (float)gameTime.ElapsedGameTime.TotalSeconds;
        _timeSinceLastAttack += (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        var isPlayerAttacking = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetPlayerAttackState();
        var playerPos = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position;
        var playerHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteHitbox();
        var playerAttackHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetAttackHitbox();
        var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
        
        var toObject = owner!.GetSpriteMidPoint() - playerMidPoint;
        toObject.Normalize();
        var dot = Vector2.Dot(ForwardDirection, toObject);
        SpriteEffect = (dot > RotationThreshold) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        
        if (owner!.State.IsDead())
        {
            FramesPerSecond = 8;
            PlayAnimation("death");
            _isDying = true;
        }
        else if ((memberName == "TriggerDamageAnimation" || TakingDamageCondition(playerAttackHitbox, isPlayerAttacking)) && !owner.State.IsDead())
        {
            FramesPerSecond = 5;
            PlayAnimation("hurt");
            _isTakingDamage = true;
            owner.Immobilize(true);
            base.Update(gameTime);
            return;
        }
        
        if (WalkingCondition(playerPos, playerHitbox))
        {
            PlayAnimation("walk");
            owner.Immobilize(false);
            _currentDirection = Directions.TowardsPlayer;

        }
        
        if (Vector2.Distance(playerPos, owner._position) > IdleDistance && _timeSinceLastCast >= IntervalBetweenCasts && !owner.State.IsDead())
        {
            _timeSinceLastCast -= IntervalBetweenCasts;
            PlayAnimation("cast");
            _isCasting = true;
            owner.Immobilize(true);

        }
        else if(IdleCondition())
        {
            PlayAnimation("idle");
            owner.Immobilize(true);
        }

        _currentDirection = Directions.None;
        base.Update(gameTime);
        
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as BringerOfDeath;
        var player = (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        
        switch (CurrentAnimation)
        {
            case "cast" when RowIndex == SpellCastFrame:
                owner!.TriggerRandomSpell(gameTime);
                break;
            case "hurt" when RowIndex == HealthLossFrame:
                GameGlobals._runStatistics.AddDamageDealt(player.State.AttackDamage);
                break;
            case "death" when RowIndex == 1:
                SoundControl.PlaySoundWithoutPause("bod_death_sound");
                break;
        }
    }

    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as BringerOfDeath;
        switch (name)
        {
            case "cast":
                CurrentAnimation = "walk";
                _isCasting = false;
                owner!.Immobilize(false);
                break;
            
            case "death":
                CurrentAnimation = "dead";
                owner!.SetNewBodyHitbox(Rectangle.Empty);
                owner!.SetNewAttackHitbox(Rectangle.Empty);
                GetBehavior().SpawnItem();
                GameGlobals._runStatistics.AddEnemyKilled();
                owner!.SetActive(false);
                break;
            
            case "hurt":
                _isTakingDamage = false;
                owner!.Immobilize(false);
                break;
        }   
    }

    public override void Initialize()
    {
        
    }

    private bool WalkingCondition(Vector2 playerPosition, Rectangle playerHitbox)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        return !_isDying && !_isTakingDamage && !_isCasting && Vector2.Distance(playerPosition, owner._position) < IdleDistance &&
               !owner.GetSpriteHitbox().Intersects(playerHitbox);
    }
    
    private bool IdleCondition()
    {
        return !_isDying && !_isTakingDamage && !_isCasting &&_currentDirection == Directions.None;
    }

    private bool TakingDamageCondition(Rectangle playerAttackHitbox, bool isPlayerAttacking)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as BringerOfDeath;
        return owner!.GetSpriteHitbox().Intersects(playerAttackHitbox) && isPlayerAttacking && !_isDying;
    }
    
    /// <summary>
    /// Helper Function to get the Behavior Component of the object that owns this Drawing Component
    /// </summary>
    /// <returns>Behavior Component</returns>
    private BringerOfDeathBehaviorComponent GetBehavior()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var behavior =
            owner.GetComponentByType(GameObjectComponentType.BehaviorComponent) as
                BringerOfDeathBehaviorComponent;
        return behavior;
    }
}