using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using System.Linq;
using TheDarkKnight.Game.Spells.BringerOfDeathSpells;


namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class DeathCrystalDrawComponent: LayeredDrawComponent
{
    [JsonInclude] private const string AnimationCaller = "TriggerAnimation";
    [JsonConstructor] public DeathCrystalDrawComponent(){}

    [JsonInclude] private readonly int[] _damageFrames = [2,6,10,14];

    public DeathCrystalDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling)
        : base(textures, scaling)
    {
        const int singleAnimationFrameWidth = 73;
        const int singleAnimationFrameHeight = 72;
        FramesPerSecond = 12;

        AddAnimationMatrix("death_crystal", 16, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("spell_end", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "spell_end";
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memeberName = "")
    {
        if (memeberName == AnimationCaller)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DeathCrystalSpell;
            var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position;
            var crystalPosition = GameObjectsSpawnerManager.GetSpawnPointAroundTheOrigin(playerMidPoint, DeathCrystalSpellData.SpellRadius);

            owner!.UpdatePosition(crystalPosition);

            owner!.SetNewAttackOffset(DeathCrystalSpellData.OffsetToDeathCrystal);
            owner!.SetNewAttackHitbox(DeathCrystalSpellData.AttackHitbox);

            PlayAnimation("death_crystal");
        }
        base.Update(gameTime);


    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "death_crystal" && _damageFrames.Contains(RowIndex))
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DeathCrystalSpell;
            owner!.DealDamage();
        }
    }

    protected override void AnimationDone(string animation)
    {
        if (animation == "death_crystal")
        {
            CurrentAnimation = "spell_end";
            (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DeathCrystalSpell)!.SetNewAttackHitbox(
                Rectangle.Empty
            );
        }
    }

    public override void Initialize()
    {
        
    }
    
}