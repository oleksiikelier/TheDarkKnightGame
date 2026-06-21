using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;

namespace TheDarkKnight.Game.Components.Behavior.StateMachine;

public class PetStateMachine : StateMachineCore
{
    public event EventHandler<GameTime> Armor;
    
    public event EventHandler<GameTime> ArmorBreak;
    
    public event EventHandler<GameTime> AttackSpell;
    public event EventHandler<GameTime> BasicAttack;
    
    private Cooldown _actionCooldown;
    private Cooldown _walkCooldown;
    private Cooldown _basicAttackCooldown;
    private Cooldown _armorCooldwon;

    private List<Cooldown> _cooldowns;

    private const float DistanceVeryClose = 150f;
    
    public PetStateMachine() : base()
    {
    }

    public override void Update(GameTime gameTime, string memberName = "")
    {
        
        var owner = (Pet)GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        foreach (var cooldown in _cooldowns)
        {
            cooldown.Update(gameTime);
        }

        if (owner.IsArmored)
        {
            _armorCooldwon.Update(gameTime);
        }

        if (owner.IsArmored &&
            _armorCooldwon.Timer >= _armorCooldwon.End)
        {
            _armorCooldwon.Exhaust();
            owner.IsArmored = false;
            ArmorBreak?.Invoke(this, gameTime);
        }
        base.Update(gameTime, memberName);
    }

    public override void Initialize()
    {
        // init cooldowns to be saved
        _actionCooldown = new Cooldown(10);
        _walkCooldown = new Cooldown(4);
        _basicAttackCooldown = new Cooldown(2);
        _armorCooldwon = new Cooldown(5);
        _cooldowns = [
            _actionCooldown,
            _walkCooldown,
            _basicAttackCooldown,];
        
        base.Initialize();
        var owner = (Pet)GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        
        var idle = GetEntryByStateName("idle");
        foreach (var edge in idle.Item2)
        {
            if (edge.Equals("changePosition"))
            {
                edge.Conditions = ConditionsIdleChangePosition();
            }
            else if (edge.Equals("performAction"))
            {
                edge.Conditions = ConditionsIdlePerformAction();
            }
            else if (edge.Equals("changeEntity"))
            {
                edge.Conditions = ConditionsIdleChangeEntity();
            }
        }
        
        var changePosition = GetEntryByStateName("changePosition");
        changePosition.Item1.Cooldown = _walkCooldown;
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
            else if (edge.Equals("changeEntity"))
            {
                edge.Conditions = ConditionsChangePositionChangeEntity();
            }
        }
        
        var performAction = GetEntryByStateName("performAction");
        performAction.Item1.Cooldown = _actionCooldown;
        foreach (var edge in idle.Item2)
        {
            if (edge.Equals("idle"))
            {
                edge.Conditions = ConditionsPerformActionIdle();
            }
        }
        
        var changeEntity = GetEntryByStateName("changeEntity");
        foreach (var edge in changeEntity.Item2)
        {
            if (edge.Equals("idle"))
            {
                edge.Conditions = ConditionsChangeEntityIdle();
            }
        }
        
        
        // NEW STATES
        BasicAttack += owner!.TriggerPetAttackAnimation;
        var basicAttack = new State("basicAttack", 50, BasicAttack, _basicAttackCooldown);
        States.Add(basicAttack, new List<Edge>());

        Armor += owner!.TriggerPetArmorEquipAnimation;
        var armor = new State("armor", 70, Armor);
        States.Add(armor, new List<Edge>());

        AttackSpell += owner!.TriggerPetSpellCastingAnimation;
        var attackSpell = new State("attackSpell", 60, AttackSpell);
        States.Add(attackSpell, new List<Edge>());
        
        ArmorBreak += owner!.TriggerPetArmorBreakAnimation;
        
        
        // LINK TO BASE STATES
        idle.Item2.Add(new Edge(idle.Item1, basicAttack, ConditionsIdleBasicAttack()));
        
        changePosition.Item2.Add(new Edge(changePosition.Item1,
            basicAttack, ConditionsChangePositionBasicAttack()));
        
        performAction.Item2.AddRange([
        new Edge(performAction.Item1, armor, ConditionsPerformActionArmor()),
        new Edge(performAction.Item1, attackSpell, ConditionsPerformActionSpell())
        ]);
    }

    // -----------------------------------------------------------------------
    // CONDITIONS FOR STATE TRANSITION
    // BASIC STATES
    // IDLE TO ...
    private List<Func<bool>> ConditionsIdleChangeEntity()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.PetIsDead());
        return result;
    }
    
    private List<Func<bool>> ConditionsIdlePerformAction()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _actionCooldown.Timer >= _actionCooldown.End);
        return result;
    }

    private List<Func<bool>> ConditionsIdleChangePosition()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _walkCooldown.Timer >= _walkCooldown.End);
        result.Add(() => ConditionsCollection.DistancePetPlayer() >= DistanceVeryClose * DistanceVeryClose);
        return result;
    }

    private List<Func<bool>> ConditionsIdleBasicAttack()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _basicAttackCooldown.Timer >= _basicAttackCooldown.End);
        result.Add(() => ConditionsCollection.IsEnemyInPetRange());
        return result;
    }
    
    // -----------------------------------------------------------------------
    // CHANGE ENTITY TO ...
    private List<Func<bool>> ConditionsChangeEntityIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.PetIsAlive());
        return result;
    }
    
    
    // -----------------------------------------------------------------------
    // PERFORM ACTION TO ...
    private List<Func<bool>> ConditionsPerformActionIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _actionCooldown.Timer < _actionCooldown.End);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionArmor()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.IsPetHealthLow());
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionSpell()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.IsEnemyInPetRange());
        return result;
    }
    
    

    // -----------------------------------------------------------------------
    // CHANGE POSITION TO ...
    private List<Func<bool>> ConditionsChangePositionPerformAction()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _actionCooldown.Timer >= _actionCooldown.End);
        return result;
    }

    private List<Func<bool>> ConditionsChangePositionChangeEntity()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.PetIsDead());
        return result;
    }

    private List<Func<bool>> ConditionsChangePositionIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.DistancePetPlayer() < DistanceVeryClose * DistanceVeryClose);
        return result;
    }

    private List<Func<bool>> ConditionsChangePositionBasicAttack()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _basicAttackCooldown.Timer >= _basicAttackCooldown.End);
        result.Add(() => ConditionsCollection.IsEnemyInPetRange());
        return result;
    }
}