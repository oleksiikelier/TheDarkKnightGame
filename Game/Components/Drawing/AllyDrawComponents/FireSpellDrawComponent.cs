using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.AllySpells;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Enemies;

namespace TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;

public class FireSpellDrawComponent: LayeredDrawComponent
{
    private Vector2 _dest;
    private Vector2 _startPos;
    
    public Vector2 AnimationStartPosition;
    public int ExplosionFrameRate = 8;
    
    [JsonInclude]
    private readonly Vector2 _flippingOffset = new Vector2(-60, 0);
    private const string AnimationCaller = "TriggerAnimation";
    
    [JsonConstructor]
    public FireSpellDrawComponent() {}
    public FireSpellDrawComponent(Dictionary<string, FileBackedTexture2D> layeredTextures, Vector2 scale): base(layeredTextures, scale)
    {
        FramesPerSecond = 8;
        const int flyingPartFrameWidth = 32;
        const int flyingPartFrameHeight = 80;
        const int explodingAnimationFrameWidth = 193;
        const int explodingAnimationFrameHeight = 108;
        
        
        AddAnimationMatrix(
            "fire_spell_flying_part_centered", 
            8, 
            1, 
            0,
            0,
            flyingPartFrameWidth, 
            flyingPartFrameHeight
            );
        
        AddAnimationMatrix(
            "fire_spell_explosion",
            5,
            1,
            0,
            0,
            explodingAnimationFrameWidth,
            explodingAnimationFrameHeight
            );
        
        AddAnimationMatrix(
            "fire_spell_end",
            1,
            1,
            0,
            0,
            explodingAnimationFrameWidth,
            explodingAnimationFrameHeight
        );


        _type = GameObjectComponentType.DrawComponent;
        CurrentAnimation = "fire_spell_end";
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        
        if (memberName == AnimationCaller)
        {
            
            var allyMidPoint = GameGlobals
                ._gameObjectManager
                .GetGameObjectById(GameGlobals._allyObjectId)
                .GetSpriteMidPoint();
        
            var allySpriteEffect = GameGlobals
                ._gameObjectManager
                .GetGameObjectById(GameGlobals._allyObjectId)
                .GetSpriteEffect();
            
            // The animation start at the middle point of the ally's attack hitbox line.
            // If we are rotating the ally (flipping his sprite) then we should also move the 
            // starting point of the animation, since otherwise it will look like the animation starts behind him.
            // We also need the UpFactor constant, in order to move the left side point of the animation sprite to
            // the appropriate position.
            var flippingOffset = (allySpriteEffect == SpriteEffects.FlipHorizontally) ? _flippingOffset : Vector2.Zero;
            
            var target = ConditionsCollection.GetFireSpellAim();
            _startPos = allyMidPoint + flippingOffset + FireSpellData.UpFactor;
            
            _dest = target - _startPos;
            _dest.Normalize();
            
            owner.SetGameObjectInitialPosition(_startPos);
            
            // We will need to dynamically update hitbox location, based on where our ally currently is.
            owner.SetNewAttackOffset(FireSpellData.AttackHitboxOffset);
            owner.SetNewAttackHitbox(
                new Rectangle(
                    new Point((int)_startPos.X, (int)_startPos.Y),
                    FireSpellData.AttackHitboxSize
                    )
                );
            
            //SpriteEffect = allySpriteEffect;
            PlayAnimation("fire_spell_flying_part_centered");
        }
        
        base.Update(gameTime);   
        
    }

    private void OnExplosion(FireSpell owner)
    {
        CurrentAnimation = "fire_spell_explosion";
        owner._position += new Vector2(-128, -32);
        SetSpriteRotationAngle(0f);
        RowIndex = 0;
        ColIndex = 0;
    }
    

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as FireSpell;
        if (CurrentAnimation == "fire_spell_flying_part_centered")
        {
            owner!._position += (_dest * FireSpellData.FlyingSpeed);
            
            var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
                owner._position, 
                FireSpellData.SearchRadius / 4f
                );
            
            // In order to prevent infinite flight.
            if (Vector2.Distance(owner._position, _startPos) >=FireSpellData.MaxFlyingDistance)
            {
                OnExplosion(owner);
            }
            
            // Check if there are enemies near the spell and if there are initiate explosion.
            foreach (var gameObject in gameObjects)
            {
                if (gameObject is Enemy enemy && enemy.GetSpriteHitbox().Intersects(owner.GetAttackHitbox()))
                {
                    OnExplosion(owner);
                }
            }
            
            // Loop current animation
            RowIndex %= 3;
        }
        
        if (CurrentAnimation == "fire_spell_explosion" && RowIndex == 0)
        {
            FramesPerSecond = ExplosionFrameRate;
            owner!.SetNewAttackOffset(FireSpellData.ExplosionHitboxOffset);
            owner.SetNewAttackHitbox(
                new Rectangle(
                    owner._position.ToPoint(),
                    new Point(300, 200)
                )
            );
            
            owner!.DealDamage();
        }
        
    }

    protected override void AnimationDone(string name)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        // If flying animation ended, then the next one is explosion.
        // Because explosion radius is larger then the flying animation, we will have to additionaly update
        // both hitboxes. In case of flipped animation we also need to take care of the additional distance
        // in order to make the animation look symmetrical.
        if (name == "fire_spell_flying_part_centered")
        {
            CurrentAnimation = "fire_spell_explosion";
        }
        if (name == "fire_spell_explosion")
        {   
            CurrentAnimation = "fire_spell_end";
            owner.SetNewAttackHitbox(Rectangle.Empty);
            owner.SetNewAttackOffset(Point.Zero);
        }
    }

    public override void Initialize()
    {
        
    }
    
    
    
    
}