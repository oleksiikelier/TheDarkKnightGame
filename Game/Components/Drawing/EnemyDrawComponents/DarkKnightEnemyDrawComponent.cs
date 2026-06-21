using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class DarkKnightEnemyDrawComponent : LayeredDrawComponent
{
    [JsonInclude]
    private const int DarkBeamAnimationFrame = 10;

    [JsonInclude]
    private const int ExplodingEyeAnimationFrame = 15;
    
    [JsonInclude]
    private const int EnchantingSphereAnimationFrame = 21;

    [JsonInclude] 
    private const int DarkPortalAnimationFrame = 40;

    [JsonInclude]
    private const int DarkHandAnimationFrame = 16;
    
    [JsonConstructor]
    public DarkKnightEnemyDrawComponent()
    {
    }

    private const string DarkBeamAnimationCaller = "TriggerDarkKnightDarkBeamCasting";
    private const string DarkHandsAnimationCaller = "TriggerDarkKnightDarkHandCasting";
    private const string ExplodingEyesAnimationCaller = "TriggerDarkKnightExplodingEyeCasting";
    private const string EnhancingSphereAnimationCaller = "TriggerDarkKnightEnhancingSphereCasting";
    private const string DarkPortalAnimationCaller = "TriggerDarkKnightDarkPortalCasting";
    
    private const string DeathAnimationCaller = "TriggerDarkKnightDeath";
    private const string TpInAnimationCaller = "TriggerDarkKnightTpIn";
    private const string TpOutAnimationCaller = "TriggerDarkKnightTpOut";
    private const string IdleAnimationCaller = "TriggerDarkKnightIdle";

    public DarkKnightEnemyDrawComponent(Dictionary<string, FileBackedTexture2D> layeredTextures, Vector2 scale) 
        : base(layeredTextures, scale)
    {
        FramesPerSecond = 12;
        const int singleAnimationFrameHeight = 320;
        const int singleAnimationFrameWidth = 320;

        GameGlobals._inputManager.GetMovementDirection();
        
        AddAnimationMatrix(
            "idle",15, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
            );
        
        AddAnimationMatrix(
            "tp_in", 30, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
            );
        
        AddAnimationMatrix(
            "tp_out", 25, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
            );
        
        AddAnimationMatrix(
            "death_pt1", 31, 1, 0, 0, singleAnimationFrameWidth , singleAnimationFrameHeight
            );
        
        AddAnimationMatrix(
            "death_pt2", 32, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
        );

        
        AddAnimationMatrix(
            "skill_1", 17, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
            );
        
        AddAnimationMatrix(
            "skill_2", 24, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
            );
        
        AddAnimationMatrix(
            "skill_3_pt1", 35, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
        );

        AddAnimationMatrix(
            "skill_3_pt2", 35, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
        );

        AddAnimationMatrix(
            "skill_4", 42, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
        );
        
        AddAnimationMatrix(
            "skill_5", 42, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight
        );


        CurrentAnimation = "idle";
    }

    public DarkKnightEnemy OwnerAsDarkKnight()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (owner is DarkKnightEnemy darkKnight)
        {
            return darkKnight;
        }
        throw new NullReferenceException("Null reference in OwnerAsAlly typecast in AllyDrawComponent.");
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        switch (memberName)
        {
            case DarkBeamAnimationCaller:
                PlayAnimation("skill_1");
                break;
            case ExplodingEyesAnimationCaller:
                PlayAnimation("skill_2");
                break;
            case DarkHandsAnimationCaller:
                PlayAnimation("skill_3_pt1");
                break;
            case EnhancingSphereAnimationCaller:
                PlayAnimation("skill_4");
                break;
            case DarkPortalAnimationCaller:
                PlayAnimation("skill_5");
                break;
            case TpInAnimationCaller:
                PlayAnimation("tp_in");
                break;
            case TpOutAnimationCaller:
                PlayAnimation("tp_out");
                break;
            case DeathAnimationCaller:
                PlayAnimation("death_pt1");
                break;
            case IdleAnimationCaller:
                PlayAnimation("idle");
                break;
        }

        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        switch (CurrentAnimation)
        {
            case "skill_1" when RowIndex == DarkBeamAnimationFrame:
                 OwnerAsDarkKnight().TriggerDarkBeamSpellAnimation(this, gameTime);
                 break;
             case "skill_2" when RowIndex == ExplodingEyeAnimationFrame:
                 OwnerAsDarkKnight().TriggerExplodingEyeSpellAnimation(this, gameTime);
                 break;
            case "skill_4" when RowIndex == EnchantingSphereAnimationFrame:
                OwnerAsDarkKnight().TriggerEnchantingSphereAnimation(this, gameTime);
                break;
             case "skill_5" when RowIndex == DarkPortalAnimationFrame:
                 OwnerAsDarkKnight().TriggerDarkPortalAnimation(this, gameTime);
                 break;
             case "skill_3_pt1" when RowIndex == DarkHandAnimationFrame:
                 OwnerAsDarkKnight().TriggerDarkHandSpellAnimation(this, gameTime);
                 break;
             case "skill_3_pt2" when RowIndex == DarkHandAnimationFrame:
                 OwnerAsDarkKnight().TriggerDarkHandSpellAnimation(this, gameTime);
                 break;
        }
    }
    
    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DarkKnightEnemy;
        switch (CurrentAnimation)
        {
            case "death_pt1":
                CurrentAnimation = "death_pt2";
                break;
            case "death_pt2":
                owner!.SetActive(false);
                break;
            case "skill_3_pt1":
                CurrentAnimation = "skill_3_pt2";
                break;
            case "tp_out":
                CurrentAnimation = "tp_in";
                owner!.ChooseRandomSpawnPoint();
                break;
            default:
                CurrentAnimation = "idle";
                break;
        }
        
    }

}