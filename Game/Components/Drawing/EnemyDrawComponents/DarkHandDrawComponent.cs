using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class DarkHandDrawComponent: LayeredDrawComponent
{
    [JsonConstructor]
    public DarkHandDrawComponent(){}

    [JsonInclude]
    private const string AnimationCaller = "TriggerAnimation";

    
    public DarkHandDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling) 
        : base(textures, scaling)
    {
        const int singleAnimationFrameWidth = 65;
        const int singleAnimationFrameHeight = 48;
        FramesPerSecond = 12;
        
        AddAnimationMatrix("DarkHand", 16, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("DarkHandEnd", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);

        CurrentAnimation = "DarkHandEnd";
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DarkHandSpell;
        
        if (memberName == AnimationCaller)
        {
            var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();

            var spawnPoint = (SpriteEffect == SpriteEffects.FlipHorizontally)
                ? DarkHandSpellData.RightOffset
                : DarkHandSpellData.LeftOffset;
            
            spawnPoint += playerMidPoint;
            
            owner!.UpdatePosition(spawnPoint);
            owner!.SetNewAttackOffset(DarkHandSpellData.OffsetToHand);
            owner!.SetNewAttackHitbox(DarkHandSpellData.AttackHitbox);

            PlayAnimation("DarkHand");
        }
        
        base.Update(gameTime);
        
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "DarkHand" && DarkHandSpellData.DamageFrames.Contains(RowIndex))
        {
            (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DarkHandSpell)!.DealDamage();
        }
    }

    protected override void AnimationDone(string animation)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DarkHandSpell;

        if (CurrentAnimation == "DarkHand")
        {
            CurrentAnimation = "DarkHandEnd";
            owner!.SetNewAttackHitbox(Rectangle.Empty);

        }
    }

    public override void Initialize()
    {
        
    }
}