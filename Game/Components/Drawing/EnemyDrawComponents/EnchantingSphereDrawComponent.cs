using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;

public class EnchantingSphereDrawComponent : LayeredDrawComponent
{
    [JsonConstructor]
    public EnchantingSphereDrawComponent() { }

    [JsonInclude] 
    private const string AnimationCaller = "TriggerAnimation";
    
     [JsonInclude] 
    private float _spawnTime;
    
    public EnchantingSphereDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling)
        : base(textures, scaling)
    {
        const int singleAnimationFrameWidth = 48;
        const int singleAnimationFrameHeight = 48;
        FramesPerSecond = 12;
        
        AddAnimationMatrix("SphereIdle", 12, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("SphereDeath", 17, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("SphereEnd", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        CurrentAnimation = "SphereEnd";
    }
    
    private EnchantingSphereSpell OwnerAsEnchantingSphereSpell()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (owner is EnchantingSphereSpell enchantingSphereSpell)
        {
            return enchantingSphereSpell;
        }
        throw new NullReferenceException("Null reference in EnchantingSphereSpell typecast in EnchantingSphereDrawComponent.");
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {

        if (memberName == AnimationCaller)
        {
            _spawnTime = (float)gameTime.TotalGameTime.TotalSeconds;
            var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
            var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId).GetSpriteMidPoint();
            var charactersMidPoint = (playerMidPoint + allyMidPoint) / 2;
            var spherePosition = GameObjectsSpawnerManager.GetSpawnPointAroundTheOrigin(charactersMidPoint, EnchantingSphereSpellData.SpellRadius);
        
            OwnerAsEnchantingSphereSpell().SetNewBodyHitbox(EnchantingSphereSpellData.Hitbox);
            OwnerAsEnchantingSphereSpell().UpdatePosition(spherePosition);
            PlayAnimation("SphereIdle");   
        }
        else if (CurrentAnimation == "SphereEnd")
        {
        }
        else if ((float)gameTime.TotalGameTime.TotalSeconds - _spawnTime > EnchantingSphereSpellData.TimeToLive)
        {
            PlayAnimation("SphereDeath");
        }
        
        
        base.Update(gameTime);   
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "SphereIdle" && RowIndex % 2 == 0)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as EnchantingSphereSpell;
            owner!.BuffEnemies();
        }
        
    }

    protected override void AnimationDone(string animation)
    {
        if (CurrentAnimation == "SphereDeath")
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as EnchantingSphereSpell;
            owner!.OnBuffEnd();
            OwnerAsEnchantingSphereSpell().SetNewBodyHitbox(Rectangle.Empty);
            CurrentAnimation = "SphereEnd";
        }
    }

    public override void Initialize()
    {
        
    }
    
}