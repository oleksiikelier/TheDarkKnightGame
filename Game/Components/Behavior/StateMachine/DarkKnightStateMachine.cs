using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Game.Components.Behavior.StateMachine;

public class DarkKnightStateMachine : StateMachineCore
{
    public event EventHandler<GameTime> BeamHandler;
    public event EventHandler<GameTime> HandsHandler;
    public event EventHandler<GameTime> EyesHandler;
    public event EventHandler<GameTime> SpawnHandler;
    public event EventHandler<GameTime> BuffHandler;
    
    private const int DistanceFar = 500;
    private const int DistanceMid = 400;
    private const int DistanceClose = 350;

    private bool _inNewRoom;
    
    public Cooldown ActionCooldown;
    public Cooldown ChangePositionCooldown;

    [JsonInclude] private EnemyWave _enemyWave;
    
    private List<Cooldown> _cooldowns;
    public DarkKnightStateMachine() : base()
    {
        _enemyWave = new EnemyWave();
        GameGlobals._enemyWave = _enemyWave;
        GameGlobals.IsGameOver = false;
        _inNewRoom = false;
    }
    
    /// <summary>
    /// Adding all the Conditions to the Edges.
    /// </summary>
    public override void Initialize()
    {
        ChangePositionCooldown = new Cooldown(5);
        ActionCooldown = new Cooldown(10, 1);
        _cooldowns = [ChangePositionCooldown, ActionCooldown];
        ActionCooldown.Timer = ActionCooldown.End;
        Console.WriteLine("DarkKnightStateMachine Initialize");
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as DarkKnightEnemy;
        GameGlobals._enemyWave = _enemyWave;
        base.Initialize();

        // IDLE
        var idle = GetEntryByStateName("idle");
        // idle.Item1.Handler += owner!.TriggerDarkKnightIdle;
        
        foreach (var edge in idle.Item2)
        {
            if (edge.Equals("changePosition"))
            {
                edge.Conditions = ConditionsIdleChangePosition();
            }

            else if (edge.Equals("changeEntity"))
            {
                edge.Conditions = ConditionsIdleChangeEntity();
            }
            else
            {
                edge.Conditions = ConditionsIdlePerformAction();
            }
            
        }
        
        // CHANGE ENTITY
        var changeEntity = GetEntryByStateName("changeEntity");
        foreach (var edge in changeEntity.Item2)
        {
            if (edge.Equals("idle"))
            {
                edge.Conditions = ConditionsChangeEntityIdle();
            }
        }
        
        // CHANGE POSITION
        var changePosition = GetEntryByStateName("changePosition");
        changePosition.Item1.Cooldown = ChangePositionCooldown;
        changePosition.Item1.Handler += owner!.TriggerDarkKnightTpOut;
        foreach (var edge in changePosition.Item2)
        {
            if (edge.Equals("idle"))
            {
                edge.Conditions = ConditionsChangePositionIdle();
            }
            else if (edge.Equals("performAction"))
            {
                edge.Conditions = ConditionsChangePositionPerformAction();
            }
            else
            {
                edge.Conditions = ConditionsChangePositionChangeEntity();
            }
        }
        
        // PERFORM ACTION
        var performAction = GetEntryByStateName("performAction");
        performAction.Item1.Cooldown = ActionCooldown;
        foreach (var edge in performAction.Item2)
        {  
            if (edge.Equals("idle"))
            {
                edge.Conditions = ConditionsPerformActionIdle();
            }
            else if (edge.Equals("changeEntity"))
            {
                edge.Conditions = ConditionsPerformActionChangeEntity();
            }
            else
            {
                edge.Conditions = ConditionsPerformActionChangePosition();
            }
            
        }

        // ATTACK
        var attack = new State("attack", 20, null);
        States.Add(attack ,
            [new Edge(attack, performAction.Item1, ConditionsAttackPerformAction())]);
        performAction.Item2.Add(new Edge(performAction.Item1, attack, ConditionsPerformActionAttack()));
        
        // BEAM
        BeamHandler += owner!.TriggerDarkKnightDarkBeamCasting;
        var beam = new State("beam", 60, BeamHandler);
        States.Add(beam, [new Edge(beam, attack, ConditionsBeamAttack())]);
        
        // HANDS
        HandsHandler += owner!.TriggerDarkKnightDarkHandCasting;
        var hands = new State("hands", 80, HandsHandler);
        States.Add(hands, [new Edge(hands, attack, ConditionsHandsAttack())]);
        
        // EYES
        EyesHandler += owner!.TriggerDarkKnightExplodingEyeCasting;
        var eyes = new State("eyes", 60, EyesHandler);
        States.Add(eyes, [new Edge(eyes, attack, ConditionsEyesAttack())]);
        
        List<Edge> attacks = [new Edge(attack, beam, ConditionsAttackBeam()),
            new Edge(attack, hands, ConditionsAttackHands())
        , new Edge(attack, eyes, ConditionsAttackEyes())];
        var tmp = GetEntryByStateName("attack");
        tmp.Item2.AddRange(attacks);
        
        // ENHANCE
        var enhance = new State("enhance", 25, null);
        States.Add(enhance,
            [new Edge(enhance, performAction.Item1, ConditionsEnhancePerformAction())]);
        performAction.Item2.Add(new Edge(performAction.Item1, enhance, ConditionsPerformActionEnhance()));
        
        // SPAWN
        SpawnHandler += owner!.TriggerDarkKnightDarkPortalCasting;
        var spawn = new State("spawn", 75, SpawnHandler);
        States.Add(spawn, [new Edge(spawn, spawn, ConditionsSpawnEnhance())]);
        
        // BUFF
        BuffHandler += owner!.TriggerDarkKnightEnhancingSphereCasting;
        var buff = new State("buff", 65, BuffHandler);
        States.Add(buff, [new Edge(buff, enhance, ConditionsBuffAttack())]);

        List<Edge> enhances =
        [
            new Edge(enhance, spawn, [() => true]),
        ];
        var tmp2 = GetEntryByStateName("enhance");
        tmp2.Item2.AddRange(enhances);
        
        tmp.Item2.Add(new Edge(attack, buff, ConditionsAttackBuff()));

        CurrentState = spawn;
        Console.WriteLine("DarkKnightStates: " + States.Count);
        Console.WriteLine("DarkKnightCurrentState: " + CurrentState.Name);
    }

    public override void Update(GameTime gameTime, string memberName = "")
    {
        if (GameGlobals.roomManager.location == Location.Corridor)
        {
            _inNewRoom = true;
        }

        foreach (var cooldown in _cooldowns)
        {
            cooldown.Update(gameTime);
            // Console.WriteLine(cooldown.Timer);
        }
        
        // Console.WriteLine(GetEntryByStateName("attack").Item2[0].Conditions.Count);
        
        base.Update(gameTime, memberName);
        
        // CurrentState.Print();
        
        if (GameGlobals.roomManager.GetCurrentLocation() == Location.Room)
        {
            _inNewRoom = false;
        }
    
        
        if (GameGlobals.roomManager.AreWeInFinalRoom() && CurrentState.Name == "changeEntity" && !GameGlobals.IsGameOver)
        {
            GameGlobals.IsGameOver = true;
            GameGlobals._cameraManager.CameraShake(gameTime, 5);
            ((DarkKnightEnemy)GameGlobals._gameObjectManager.GetGameObjectById(owner_id)).TriggerDarkKnightDeath(this, gameTime);
        }
        else if (CurrentState.Name == "changeEntity" && !GameGlobals.IsGameOver)
        {
            ((DarkKnightEnemy)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._darkKnightObjectId)).TriggerDarkKnightTpOut(this, gameTime);   
            GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._isActive = false;
            CurrentState = GetEntryByStateName("idle").Item1;
            GameGlobals._enemyWave.OnAllWavesCleared();
        }
    }

    /// <summary>
    /// Every Edge has it´s own initialisation function, which collects all the needed conditions.
    /// Can always be extended manually
    /// </summary>
    /// <returns></returns>
    private List<Func<bool>> ConditionsIdleChangePosition()
    {
        // still to add, if spell comes flying in his area.
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.DistanceDarkKnightPlayer() <= DistanceMid * DistanceMid); 
        result.Add((() => ChangePositionCooldown.Timer >= ChangePositionCooldown.End));
        return result;
    }

    private List<Func<bool>> ConditionsIdleChangeEntity()
    {
        var result = new List<Func<bool>>();
        result.Add(() => GameGlobals._enemyWave.AreAllWavesCleared());
        return result;
    }

    private List<Func<bool>> ConditionsIdlePerformAction()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ActionCooldown.Timer >= ActionCooldown.End);
        result.Add((() => ConditionsCollection.DistanceDarkKnightPlayer() > DistanceMid * DistanceMid));
        return result;
    }

    private List<Func<bool>> ConditionsChangeEntityIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _inNewRoom && GameGlobals.roomManager.GetCurrentLocation() == Location.Room);
        return result;
    }

    private List<Func<bool>> ConditionsChangePositionIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ChangePositionCooldown.Timer <= ChangePositionCooldown.End);
        return result;
    }

    private List<Func<bool>> ConditionsChangePositionChangeEntity()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.DistanceDarkKnightPlayer() < DistanceClose * DistanceClose);
        return result;
    }

    private List<Func<bool>> ConditionsChangePositionPerformAction()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ActionCooldown.Timer >= ActionCooldown.End);
        result.Add(() => ConditionsCollection.AmountOfEnemies() > 5);
        result.Add(() => ConditionsCollection.DistanceDarkKnightPlayer() > DistanceMid * DistanceMid);
        return result;
        
    }

    private List<Func<bool>> ConditionsPerformActionIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ActionCooldown.Timer <= ActionCooldown.End);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionChangePosition()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.DistanceDarkKnightPlayer() < DistanceMid * DistanceMid);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionChangeEntity()
    {
        var result = new List<Func<bool>>();
        result.Add(() => false);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionAttack()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.DistanceDarkKnightPlayer() > DistanceFar * DistanceFar);
        result.Add(() => ConditionsCollection.AmountOfEnemies() > 1);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionEnhance()
    {
        var result = new List<Func<bool>>();
        result.Add((() => GameGlobals._enemyWave.IsWaveCleared()));
        return result;
    }

    private List<Func<bool>> ConditionsAttackPerformAction()
    {
        var result = new List<Func<bool>>();
        result.Add(() => true);
        return result;
    }

    private List<Func<bool>> ConditionsEnhancePerformAction()
    {
        var result = new List<Func<bool>>();
        result.Add(() => true);
        return result;
    }

    private List<Func<bool>> ConditionsAttackBeam()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.DistancePetPlayer() < DistanceClose * DistanceClose);
        result.Add(() => ConditionsCollection.DistanceAllyPlayer() < DistanceClose * DistanceClose);
        return result;
    }

    private List<Func<bool>> ConditionsBeamAttack()
    {
        var result = new List<Func<bool>>();
        return result;
    }

    private List<Func<bool>> ConditionsAttackHands()
    {
        var result = new List<Func<bool>>();
        result.Add((() => ConditionsCollection.DistancePetPlayer() > DistanceMid * DistanceMid));
        result.Add(() => ConditionsCollection.DistanceAllyPlayer() > DistanceMid * DistanceMid);
        result.Add(() => ConditionsCollection.PlayerHealthHalf());
        return result;
    }

    private List<Func<bool>> ConditionsHandsAttack()
    {
        var result = new List<Func<bool>>();
        return result;
    }

    private List<Func<bool>> ConditionsAttackEyes()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.DistancePetPlayer() > DistanceClose * DistanceClose);
        result.Add(() => ConditionsCollection.DistanceAllyPlayer() > DistanceClose * DistanceClose);
        return result;
    }

    private List<Func<bool>> ConditionsEyesAttack()
    {
        var result = new List<Func<bool>>();
        return result;
    }

    private List<Func<bool>> ConditionsEnhanceSpawn()
    {
        var result = new List<Func<bool>>();
        result.Add(() => GameGlobals._enemyWave.IsWaveCleared());
        return result;
    }

    private List<Func<bool>> ConditionsSpawnEnhance()
    {
        var result = new List<Func<bool>>();
        result.Add(() => false);
        return result;
    }

    private List<Func<bool>> ConditionsAttackBuff()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.IsManaLow());
        result.Add(() => ConditionsCollection.AmountOfEnemies() >= DarkPortalSpellData.NumberOfPortals / 2);
        return result;
    }

    private List<Func<bool>> ConditionsBuffAttack()
    {
        var result = new List<Func<bool>>();
        result.Add(() => false);
        return result;
    }
}