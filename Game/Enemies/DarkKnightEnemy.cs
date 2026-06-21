using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Enemies;



internal static class DarkKnightEnemyData
{
    public const float InitialSpeed = 0;
    public const int InitialHealth = 60;

    public static readonly Vector2 ScalingVector = new Vector2(0.7f, 0.7f);
    public static readonly Rectangle Hitbox = Rectangle.Empty;
    public static readonly Rectangle AttackHitbox = Rectangle.Empty;
    public static readonly Point Offset = Point.Zero;
    
    public static  readonly Dictionary<string, FileBackedTexture2D> DarkKnightEnemyLayeredTextures =
        FileManager.LoadLayeredTextures(GameGlobals._contentManager,Paths.DarkKnightLayeredTextures);

    public static Random rndValue = new Random();
}


public class DarkKnightEnemy : Enemy
{
    public event EventHandler<GameTime> DarkBeamSpellAnimation;
    public event EventHandler<GameTime> ExplodingEyeSpellAnimation;
    public event EventHandler<GameTime> EnchantingSphereAnimation;
    public event EventHandler<GameTime> DarkPortalAnimation;
    public event EventHandler<GameTime> DarkHandSpellAnimation;
    
    
    public Dictionary<string, int> Spells;
    
    [System.Text.Json.Serialization.JsonConstructor]
    public DarkKnightEnemy() {}

    // Hacky: We need a non-empty Constructor so we can have a empty defaultConstructor for serializiation to work
    public DarkKnightEnemy(Vector2 spawnPosition) : base(spawnPosition)
    {
        Spells = new Dictionary<string, int>();
        
        AddSpells();
        
        SetInitialHealth(DarkKnightEnemyData.InitialHealth);

       //  AddComponent(new MoveTowardsPlayerPathfindingComponent());

        AddComponent(
            new MoveByVelocityComponent(DarkKnightEnemyData.InitialSpeed)
        );

        AddComponent(
            new DarkKnightEnemyDrawComponent(
                DarkKnightEnemyData.DarkKnightEnemyLayeredTextures,
                DarkKnightEnemyData.ScalingVector
            )
        );

        AddComponent(
            new CollisionComponent(
                DarkKnightEnemyData.Hitbox,
                DarkKnightEnemyData.AttackHitbox,
                DarkKnightEnemyData.Offset
            )
        );
        
        AddComponent(new DarkKnightEnemyBehaviorComponent());
        AddComponent(new DarkKnightStateMachine());
    }
    
    private void AddSpells()
    {
        for (var i = 0; i < DarkBeamSpellData.NumberOfBeams; i++)
        {
            var darkBeamSpell = new DarkBeamSpell();
            GameGlobals._gameObjectManager.AddGameObject(darkBeamSpell);
            EquipSpell("dark_beam_" + i, darkBeamSpell);
            DarkBeamSpellAnimation += darkBeamSpell.TriggerAnimation;
        }

        for (var i = 0; i < ExplodingEyeSpellData.NumberOfEyes; i++)
        {
            var explodingEyeSpell = new ExplodingEyeSpell();
            GameGlobals._gameObjectManager.AddGameObject(explodingEyeSpell);
            EquipSpell("exploding_eye_" + i, explodingEyeSpell);
            ExplodingEyeSpellAnimation += explodingEyeSpell.TriggerAnimation;
        }

        for (var i = 0; i < EnchantingSphereSpellData.NumberOfSpheres; i++)
        {
            var enchantingSphereSpell = new EnchantingSphereSpell();
            GameGlobals._gameObjectManager.AddGameObject(enchantingSphereSpell);
            EquipSpell("enchanting_sphere_" + i, enchantingSphereSpell);
            EnchantingSphereAnimation += enchantingSphereSpell.TriggerAnimation;
        }

        for (var i = 0; i < DarkPortalSpellData.NumberOfPortals; i++)
        {
            var darkPortalSpell = new DarkPortalSpell();
            GameGlobals._gameObjectManager.AddGameObject(darkPortalSpell);
            EquipSpell("dark_portal_" + i, darkPortalSpell);
            DarkPortalAnimation += darkPortalSpell.TriggerAnimation;
        }

        var darkHandSpellLeft = new DarkHandSpell();
        darkHandSpellLeft.UpdateSpiteEffect(SpriteEffects.None);
        GameGlobals._gameObjectManager.AddGameObject(darkHandSpellLeft);
        EquipSpell("dark_hand_left", darkHandSpellLeft);
        DarkHandSpellAnimation += darkHandSpellLeft.TriggerAnimation;
        
        var darkHandSpellRight = new DarkHandSpell();
        darkHandSpellRight.UpdateSpiteEffect(SpriteEffects.FlipHorizontally);
        GameGlobals._gameObjectManager.AddGameObject(darkHandSpellRight);
        EquipSpell("dark_hand_right", darkHandSpellRight);
        DarkHandSpellAnimation += darkHandSpellRight.TriggerAnimation;
    }
    
    public void EquipSpell(string spellName, GameObject spell)
    {
        Spells.TryAdd(spellName, spell._id);
    }

    public void TriggerDarkKnightDarkBeamCasting(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }

    public void TriggerDarkKnightExplodingEyeCasting(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }
    
    public void TriggerDarkKnightDarkHandCasting(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }

    public void TriggerDarkKnightEnhancingSphereCasting(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }

    public void TriggerDarkKnightDarkPortalCasting(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }

    public void TriggerDarkKnightDeath(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }

    public void TriggerDarkKnightTpIn(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }

    public void TriggerDarkKnightTpOut(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }
    
    public void TriggerDarkKnightIdle(object sender, GameTime gameTime)
    {
        (GameGlobals._gameObjectManager.GetGameObjectById(_id).
            GetComponentByType(GameObjectComponentType.DrawComponent)).Update(gameTime);
    }
    
    
    
    
    
    
    
    public void TriggerDarkBeamSpellAnimation(object sender, GameTime gameTime)
    {
        DarkBeamSpellAnimation?.Invoke(sender, gameTime);       
    }

    public void TriggerExplodingEyeSpellAnimation(object sender, GameTime gameTime)
    {
        ExplodingEyeSpellAnimation?.Invoke(sender, gameTime);
    }

    public void TriggerEnchantingSphereAnimation(object sender, GameTime gameTime)
    {
        EnchantingSphereAnimation?.Invoke(sender, gameTime);
    }

    public void TriggerDarkPortalAnimation(object sender, GameTime gameTime)
    {
        DarkPortalAnimation?.Invoke(sender, gameTime);
    }

    public void TriggerDarkHandSpellAnimation(object sender, GameTime gameTime)
    {
        DarkHandSpellAnimation?.Invoke(sender, gameTime);
    }

    public void ChooseRandomSpawnPoint()
    {
        Vector2 newPosition;
        do
        {
            var index = DarkKnightEnemyData.rndValue.Next(GameGlobals.roomManager.GetCurrentRoomObject().DarkKnightPositions.Count);
            newPosition = GameGlobals.roomManager.GetCurrentRoomObject().DarkKnightPositions[index];
        } 
        while (_position == newPosition);

        SetGameObjectInitialPosition(newPosition);
    }


    public override void OnReload()
    {
        foreach ((var spellName, var spellId) in Spells){
            switch (spellName[..10]) {
                case "dark_beam_":
                    var darkBeamSpell = (DarkBeamSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    DarkBeamSpellAnimation += darkBeamSpell.TriggerAnimation;
                    break;
                case "exploding_":
                    var explodingEyeSpell = (ExplodingEyeSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    ExplodingEyeSpellAnimation += explodingEyeSpell.TriggerAnimation;
                    break;
                case "enchanting":
                    var enchantingSphereSpell = (EnchantingSphereSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    EnchantingSphereAnimation += enchantingSphereSpell.TriggerAnimation;
                    break;
                case "dark_porta":
                    var darkPortalSpell = (DarkPortalSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    DarkPortalAnimation += darkPortalSpell.TriggerAnimation;
                    break;
                case "dark_hand_":
                    var darkHandSpell = (DarkHandSpell)GameGlobals._gameObjectManager.GetGameObjectById(spellId);
                    DarkHandSpellAnimation += darkHandSpell.TriggerAnimation;
                    break;
                default:
                    Console.WriteLine($"Error SpellName is not Recognised: {spellName} with Id: {spellId}");
                    break;
            }
            
        }
    }
}