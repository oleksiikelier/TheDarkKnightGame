using System.Linq;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class ExplodingEyeDrawComponent: LayeredDrawComponent
{
    [JsonConstructor]
    public ExplodingEyeDrawComponent() { }

    [JsonInclude]
    private const string AnimationCaller = "TriggerAnimation";

    public ExplodingEyeDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling) 
        : base(textures, scaling)
    {
        const int singleAnimationFrameWidth = 48;
        const int singleAnimationFrameHeight = 48;
        FramesPerSecond = 12;
        
        AddAnimationMatrix(
            "ExplodingEye", 
            26, 
            1, 
            0, 
            0, 
            singleAnimationFrameWidth, 
            singleAnimationFrameHeight
            );
        
        
        AddAnimationMatrix(
            "ExplodingEyeAttackIdle", 
            1, 
            1, 
            0, 
            0, 
            singleAnimationFrameWidth, 
            singleAnimationFrameHeight
        );


        CurrentAnimation = "ExplodingEyeAttackIdle";
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        
        if (memberName == AnimationCaller)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as ExplodingEyeSpell;
            var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
            var eyePosition = GameObjectsSpawnerManager.GetSpawnPointsForEyeSpell(playerMidPoint);
            
            owner!.UpdatePosition(eyePosition);
            owner!.SetNewAttackOffset(ExplodingEyeSpellData.OffsetToEye);
            owner!.SetNewAttackHitbox(ExplodingEyeSpellData.AttackHitbox);

            PlayAnimation("ExplodingEye");
        }
        
        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "ExplodingEye" && ExplodingEyeSpellData.DamageFrames.Contains(RowIndex))
        {
            (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as ExplodingEyeSpell)!.DealDamage();
        }
        
    }

    protected override void AnimationDone(string animation)
    {
        if (CurrentAnimation == "ExplodingEye")
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as ExplodingEyeSpell;
            CurrentAnimation = "ExplodingEyeAttackIdle";
            owner!.SetNewAttackHitbox(Rectangle.Empty);

        }
    }

    public override void Initialize()
    {
        
    }
    
}