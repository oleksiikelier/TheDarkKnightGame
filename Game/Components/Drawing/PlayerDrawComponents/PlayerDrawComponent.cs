using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Managers.Sound;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Game.Components.Drawing.PlayerDrawComponents;

public class PlayerDrawComponent : LayeredDrawComponent
{
    public enum Directions
    {
        None,
        TowardsDestination
    };

    public Directions CurrentDirection;

    public bool _isAttacking;
    private bool _isTakingDamage;
    private bool _isHealing;
    private bool _isDying;
    
    [JsonIgnore] public Action<GameState> _setGameState;
    private const string TriggerDamageAnimation = "TriggerDamageAnimation";
    private const string TriggerHealingAnimation = "TriggerHealingAnimation";
    
    private float _timeSinceLastDamage;
    private float _timeSinceLastAttack;
    private const float TimeBetweenDamage = 2f;

    private KeyboardState _previousAttackState;
    private KeyboardState _currentAttackState;
    private const Keys AttackButton = Keys.Space;
    
    [JsonConstructor]
    public PlayerDrawComponent() {}
    public PlayerDrawComponent(Dictionary<string, FileBackedTexture2D> layeredTextures, Vector2 scale, Action<GameState> setGameState): base(layeredTextures, scale)
    {
        _type = GameObjectComponentType.DrawComponent;
        _setGameState = setGameState;

        const int singleAnimationFrameWidth = 129;
        const int singleAnimationFrameHeight = 64;
        FramesPerSecond = 8;
        
        AddAnimationMatrix("player_run", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("player_run_up", 2, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("player_run_down", 2, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("player_idle", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("player_death", 4, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("player_attack", 10, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("player_healing", 8, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("player_hurt", 3, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("player_dead", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "player_idle";
        
        _isAttacking = false;
        _isDying = false;
        _isHealing = false;
        _isTakingDamage = false;
        _timeSinceLastDamage = 0;
        _timeSinceLastAttack = 0;
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as PlayerCharacter;
        _currentAttackState = Keyboard.GetState();
        _timeSinceLastDamage += (float)gameTime.ElapsedGameTime.TotalSeconds;
        _timeSinceLastAttack += (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        if (CurrentAnimation == "player_dead")
        {
            _setGameState.Invoke(GameState.GameOver);
            owner._isActive = false;
            return;
        }
        else if (memberName == TriggerDamageAnimation && IsAnimationAllowed())
        {
            if (_timeSinceLastDamage >= TimeBetweenDamage)
            {
                _timeSinceLastDamage -= TimeBetweenDamage;
                FramesPerSecond = 4;
                PlayAnimation("player_hurt");
                _isTakingDamage = true;    
                base.Update(gameTime);
                return;
            }
            
        }
        
        if (IsAnimationAllowed())
        {
            FramesPerSecond = 8;

            if (owner!._velocity == new Vector2(0, -1))
            {
                SpriteEffect = SpriteEffects.FlipHorizontally;
                PlayAnimation("player_run_up");
                CurrentDirection = Directions.TowardsDestination;
            }
            
            if (owner._velocity == new Vector2(-1, -1))
            {
                SpriteEffect = SpriteEffects.FlipHorizontally;
                PlayAnimation("player_run");
                CurrentDirection = Directions.TowardsDestination;
            }

            if (owner._velocity == new Vector2(-1, 0) || owner._velocity == new Vector2(-1, 1))
            {
                SpriteEffect = SpriteEffects.FlipHorizontally;
                PlayAnimation("player_run");
                CurrentDirection = Directions.TowardsDestination;
            }

            if (owner._velocity == new Vector2(0, 1))
            {
                SpriteEffect = SpriteEffects.FlipHorizontally;
                PlayAnimation("player_run_down");
                CurrentDirection = Directions.TowardsDestination;
            }

            if (owner._velocity == new Vector2(1, 1))
            {
                SpriteEffect = SpriteEffects.None;
                PlayAnimation("player_run");
                CurrentDirection = Directions.TowardsDestination;
            }

            if (owner._velocity == new Vector2(1, 0) || owner._velocity == new Vector2(1, -1))
            {
                SpriteEffect = SpriteEffects.None;
                PlayAnimation("player_run");
                CurrentDirection = Directions.TowardsDestination;
            }
        }

        if (IsAnimationAllowed() && IsAttackButtonReleased() && _timeSinceLastAttack >= owner!.State.AttackSpeed)
        {
            Console.WriteLine("Current damage: " + owner!.State.AttackDamage);
            Console.WriteLine("Current time between attacks: " + owner!.State.AttackSpeed);
            
            _timeSinceLastAttack = 0;
            FramesPerSecond = 12;
            PlayAnimation("player_attack");
            _isAttacking = true; 
        }
        else if (IsAnimationAllowed() && memberName == TriggerHealingAnimation)
        {
            FramesPerSecond = 8;
            PlayAnimation("player_healing");
            _isHealing = true;
        }
        else if (IsAnimationAllowed() && CurrentDirection == Directions.None)
        {
            PlayAnimation("player_idle");
        }

        _previousAttackState = _currentAttackState;
        CurrentDirection = Directions.None;
        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as PlayerCharacter;

        if (CurrentAnimation == "player_attack" && RowIndex == 3)
        {
            owner!.DealDamage();
            SoundControl.PlaySoundWithoutPause("player_attacking");
        }

        if (CurrentAnimation.Contains("run_") && RowIndex is 1 or 0)
        {
            SoundControl.PlaySoundWithoutPause("player_running");
        }

        if (CurrentAnimation == "player_run" && RowIndex is 1 or 4)
        {
            SoundControl.PlaySoundWithoutPause("player_running");

        }

        if (CurrentAnimation == "player_healing" && RowIndex == 2)
        {
            SoundControl.PlaySoundWithoutPause("healing_potion_sound");
        }
        
        if (CurrentAnimation == "player_hurt" && RowIndex == 1)
        {
            if (owner.State.IsDead())
            {
                PlayAnimation("player_death");
                _isDying = true;
            }
        }

        if (CurrentAnimation == "player_death" && RowIndex == 0)
        {
            SoundControl.PlaySoundWithoutPause("player_dying");
        }
        
    }

    protected override void AnimationDone(string animation)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as PlayerCharacter;
        switch (animation)
        {
            case "player_attack":
                _isAttacking = false;
                break;
            
            case "player_hurt":
                _isTakingDamage = false;
                break;
            
            case "player_death":
                CurrentAnimation = "player_dead";
                owner!.SetNewAttackHitbox(Rectangle.Empty);
                owner!.SetNewBodyHitbox(Rectangle.Empty);
                break;
            
            case "player_healing":
                _isHealing = false;
                break;

        }
    }

    private bool IsAnimationAllowed()
    {
        return !_isAttacking && !_isDying && !_isHealing && !_isTakingDamage;
    }

    private bool IsAttackButtonReleased()
    {
        return _previousAttackState.IsKeyDown(AttackButton) && _currentAttackState.IsKeyUp(AttackButton);
    }
    
    public override void Initialize()
    {
        
    }
    
}






