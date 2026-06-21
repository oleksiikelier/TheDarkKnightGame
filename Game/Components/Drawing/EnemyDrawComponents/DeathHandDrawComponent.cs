using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.BringerOfDeathSpells;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class DeathHandDrawComponent: LayeredDrawComponent
{
    [JsonInclude] private readonly int[] _damageFrames = [2,6,10,14];
    
    [JsonInclude] private const string AnimationCaller = "TriggerAnimation";
    
    [JsonConstructor]
    public DeathHandDrawComponent()
    {
        
    }

    public DeathHandDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling) 
        : base(textures, scaling)
    {
        SpriteEffect = SpriteEffects.FlipVertically;
        const int singleAnimationFrameWidth = 141;
        const int singleAnimationFrameHeight = 93;
        FramesPerSecond = 12;
        
        AddAnimationMatrix("death_hand", 16, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("spell_end", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "spell_end";
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memeberName = "")
    {
        if (memeberName == AnimationCaller)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DeathHandSpell;
            var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position;
            var handPosition = GameObjectsSpawnerManager.GetSpawnPointAroundTheOrigin(playerMidPoint, DeathHandSpellData.SpellRadius);
            
            owner!.UpdatePosition(handPosition);
            owner!.SetNewAttackOffset(DeathHandSpellData.OffsetToDeathHand);
            owner!.SetNewAttackHitbox(DeathHandSpellData.AttackHitbox);

            PlayAnimation("death_hand");
        }
        base.Update(gameTime);

    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "death_hand" && _damageFrames.Contains(RowIndex))
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DeathHandSpell;
            owner!.DealDamage();
        }
    }

    protected override void AnimationDone(string animation)
    {
        if (animation == "death_hand")
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DeathHandSpell;
            owner!.SetNewAttackHitbox(Rectangle.Empty);
            CurrentAnimation = "spell_end";
        }
    }

    public override void Initialize()
    {
        
    }

}