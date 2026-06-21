using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class DarkBeamDrawComponent : LayeredDrawComponent
{

    [JsonInclude]
    private const string AnimationCaller = "TriggerAnimation";
    
    [JsonConstructor]
    public DarkBeamDrawComponent()
    {
    }

    public DarkBeamDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling) : base(textures, scaling)
    {
        const int singleAnimationFrameWidth = 32;
        const int singleAnimationFrameHeight = 48;
        FramesPerSecond = 10;
        
        AddAnimationMatrix("BeamAttack",14, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("BeamAttackIdle",1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        CurrentAnimation = "BeamAttackIdle";
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memeberName = "")
    {
        if (memeberName == AnimationCaller)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DarkBeamSpell;
            var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
            var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId).GetSpriteMidPoint();
            var charactersMidPoint = (playerMidPoint + allyMidPoint) / 2;
            var beamPosition = GameObjectsSpawnerManager.GetSpawnPointAroundTheOrigin(charactersMidPoint, DarkBeamSpellData.SpellRadius);
            
            owner!.UpdatePosition(beamPosition);
            owner!.SetNewAttackOffset(DarkBeamSpellData.OffsetToBeam);
            owner!.SetNewAttackHitbox(DarkBeamSpellData.AttackHitbox);
            
            PlayAnimation("BeamAttack");
        }
        
        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "BeamAttack" && DarkBeamSpellData.DamageFrames.Contains(RowIndex))
        {
            (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DarkBeamSpell)!.DealDamage();
        }
    }

    protected override void AnimationDone(string animation)
    {
        if (animation == "BeamAttack")
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DarkBeamSpell;
            CurrentAnimation = "BeamAttackIdle";
            owner!.SetNewAttackHitbox(Rectangle.Empty);
            
        }
    }

    public override void Initialize()
    {
        
    }
}