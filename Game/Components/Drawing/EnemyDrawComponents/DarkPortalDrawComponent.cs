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

public class DarkPortalDrawComponent: LayeredDrawComponent
{
    [JsonInclude] 
    private const string AnimationCaller = "TriggerAnimation";
    
    [JsonInclude] 
    private const int EnemySpawnFrame = 6;
    
    [JsonConstructor]
    public DarkPortalDrawComponent(){}

    public DarkPortalDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling): base(textures, scaling)
    {
        const int singleAnimationFrameWidth = 65;
        const int singleAnimationFrameHeight = 64;
        FramesPerSecond = 8;
        
        AddAnimationMatrix("DarkPortal", 10, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        AddAnimationMatrix("DarkPortalEnd", 1, 1, 0, 0, singleAnimationFrameWidth, singleAnimationFrameHeight);
        CurrentAnimation = "DarkPortalEnd";
    }

    public DarkPortalSpell OwnerAsDarkPortalSpell()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (owner is DarkPortalSpell darkPortalSpell)
        {
            return darkPortalSpell;
        }

        throw new NullReferenceException("Null reference in OwnerAsDarkPortalSpell typecast in DarkPortalSpellDrawComponent");
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        if (memberName == AnimationCaller)
        {
            var portalPosition = GameGlobals._enemyWave.GetSpawnPosition();
            OwnerAsDarkPortalSpell().UpdatePosition(portalPosition);
            PlayAnimation("DarkPortal");
        }
        
        base.Update(gameTime);
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        var spawnPoint = GameGlobals._gameObjectManager.GetGameObjectById(owner_id).GetSpriteMidPoint();
        
        if (CurrentAnimation == "DarkPortal" && RowIndex == EnemySpawnFrame)
        {
            for (var i = 0; i < GameGlobals._enemyWave.NumberOfEnemiesPerPortal; i++)
            {
                var noise = new Vector2(
                    DarkPortalSpellData.RandonNoise.Next(-50, 50),
                    DarkPortalSpellData.RandonNoise.Next(-50, 50)
                );
                
                var enemyId = GameObjectsSpawnerManager.SpawnRandomEnemy(
                    spawnPoint + DarkPortalSpellData.SpawnOffset + noise
                    );
                
                GameGlobals._enemyWave.AddEnemyToTheWave(enemyId);   
            }
        }
    }

    protected override void AnimationDone(string animation)
    {
        if (CurrentAnimation == "DarkPortal")
        {
            CurrentAnimation = "DarkPortalEnd";
        }
    }

    public override void Initialize()
    {
        
    }
    
}