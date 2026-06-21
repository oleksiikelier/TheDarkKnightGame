using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.PetSpells;
using TheDarkKnight.Objects;


namespace TheDarkKnight.Game.Components.Drawing.PetDrawComponent;

public class EarthSpikesDrawComponent: LayeredDrawComponent
{
    [JsonConstructor]
    public EarthSpikesDrawComponent() {}
    
    [JsonInclude]
    private const string AnimationCaller = "TriggerAnimation";
    [JsonInclude] private readonly int[] _damageFrames = [2, 4, 6];


    public EarthSpikesDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling) 
        : base(textures, scaling)
    {
        const int singleAnimationFrameWidth = 64;
        const int singleAnimationFrameHeight = 64;
        FramesPerSecond = 9;
        
        AddAnimationMatrix("attack", 9, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("attack_end", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "attack_end";
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        
        if (memberName == AnimationCaller)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as EarthSpikesSpell;
            var petMidPoint =
                GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId).GetSpriteHitbox().Center
                    .ToVector2();

            var spawnPoint = (SpriteEffect == SpriteEffects.FlipHorizontally) 
                ? EarthSpikesSpellData.RightOffset 
                : EarthSpikesSpellData.LeftOffset;

            spawnPoint += petMidPoint;

            owner!.UpdatePosition(spawnPoint);
            owner!.SetNewAttackOffset(EarthSpikesSpellData.AttackOffset);
            owner!.SetNewAttackHitbox(EarthSpikesSpellData.AttackHitbox);
            
            PlayAnimation("attack");
        }
        
        base.Update(gameTime);
    }
    
    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "attack" && _damageFrames.Contains(RowIndex))
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as EarthSpikesSpell;
            owner!.DealDamage();
        }
    }

    protected override void AnimationDone(string animation)
    {
        if (CurrentAnimation == "attack")
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as EarthSpikesSpell;
            owner!.SetNewAttackHitbox(Rectangle.Empty);
            CurrentAnimation = "attack_end";
            
        }
    }

    public override void Initialize()
    {
        
    }
}