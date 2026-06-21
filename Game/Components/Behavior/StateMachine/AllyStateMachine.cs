using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Items;

namespace TheDarkKnight.Game.Components.Behavior.StateMachine;

public class AllyStateMachine : StateMachineCore
{
    public event EventHandler<GameTime> HealSpell;
    public event EventHandler<GameTime> SwordSpell;
    public event EventHandler<GameTime> IceSpell;
    public event EventHandler<GameTime> FireSpell;
    
    private const int Radius = 100;
    
    private Cooldown _actionCooldown;
    
    private Cooldown _walkCooldown;
    
    private List<Cooldown> _cooldowns;
    public AllyStateMachine() : base()
    {
    }

    public override void Update(GameTime gameTime, string memberName = "")
    {
        foreach (var cooldown in _cooldowns)
        {
            cooldown.Update(gameTime);
        }

        if (CurrentState.Name != "idle")
        {
            // CurrentState.Print();
        }
        
        if (ConditionsCollection.ContainsHealthPotion() && ConditionsCollection.IsAllyHealthLow() &&
            ConditionsCollection.AllyIsAlive())
        {
            var item = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById
                (GameGlobals._allyObjectId)).AllyInventory.GetItemBySubType
                ((ItemSubType.HealingPotion1, ItemSubType.HealingPotion2)) as Potion;
            if (item.used == item.Usage)
            {
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                    .PlayerInventory.AddItem(item);
                ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory.RemoveItem(item);
            }
            else
            {
                item!.Healing();
            }
        }

        if (ConditionsCollection.ContainsHealthPotion() && ConditionsCollection.IsPlayerLowerThenAlly())
        {
            var item = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById
                (GameGlobals._allyObjectId)).AllyInventory.GetItemBySubType
                ((ItemSubType.HealingPotion1, ItemSubType.HealingPotion2)) as Potion;
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                .PlayerInventory.AddItem(item);
            ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory.RemoveItem(item);
            
        }

        if (ConditionsCollection.ContainsManaPotion() && ConditionsCollection.IsManaMid() && ConditionsCollection.AllyIsAlive())
        {
            var item = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById
                (GameGlobals._allyObjectId)).AllyInventory.GetItemBySubType
                ((ItemSubType.ManaPotion1, ItemSubType.ManaPotion2));
            ((Potion)item).ManaIncrease();
        }

        if (ConditionsCollection.ContainsMysticalFlower() && ConditionsCollection.ContainsManaPotion()
                                                          && ConditionsCollection.ManaPotionIsEmpty() 
                                                          && ConditionsCollection.AllyIsAlive())
        {
            var item = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById
                (GameGlobals._allyObjectId)).AllyInventory.GetItemBySubType
                ((ItemSubType.MysticalFlower, ItemSubType.MysticalFlower)) as MysticalFlower;
            item!.Use();
            Console.WriteLine("used mystical flower");
        }
        
        base.Update(gameTime, memberName);

        if (_resetCooldownEmergency)
        {
            _actionCooldown.Exhaust();
            _actionCooldown.Exhaust();
            _resetCooldownEmergency = false;
        }
    }

    public override void Draw(GameTime gameTime)
    {
    }
    

    public override void Initialize()
    {
        // init cooldowns, to get saved
        _actionCooldown = new Cooldown(5);
        _walkCooldown = new Cooldown(2);
        _cooldowns = [_actionCooldown, _walkCooldown];
        
        base.Initialize();
        var performAction = GetEntryByStateName("performAction");
        performAction.Item1.Cooldown = _actionCooldown;
        foreach (var edge in performAction.Item2)
        {
            if (edge.Equals("idle"))
            {
                edge.Conditions = ConditionsPerformActionIdle();
            }
            else if (edge.Equals("changePosition"))
            {
                edge.Conditions = [() => false];
            }
            else if (edge.Equals("changeEntity"))
            {
                edge.Conditions = [() => false];
            }
        }
        
        var changePosition = GetEntryByStateName("changePosition");
        changePosition.Item1.Cooldown = _walkCooldown;
        changePosition.Item1.Priority = 20;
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
        
        var idle = GetEntryByStateName("idle");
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
            else if (edge.Equals("performAction"))
            {
                edge.Conditions = ConditionsIdlePerformAction();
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

        var owner = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(owner_id));

        HealSpell += owner!.TriggerAllyHealingSpellCasting;
        var healSpell = new State("healSpell", 70, HealSpell);
        States.Add(healSpell, null);
        
        IceSpell += owner!.TriggerAllyIceSpellCasting;
        var iceSpell = new State("iceSpell", 60, IceSpell);
        States.Add(iceSpell, null);
        
        idle.Item2.Add(new Edge(idle.Item1, iceSpell, ConditionsIdleIceSpell()));
        
        FireSpell += owner!.TriggerAllyFireSpellCasting;
        var fireSpell = new State("fireSpell", 50, FireSpell);
        States.Add(fireSpell, null);

        SwordSpell += owner!.TriggerAllyHolySwordsSpellCasting;
        var swordSpell = new State("swordSpell", 60, SwordSpell);
        States.Add(swordSpell, null);

        List<Edge> perform =
        [
            new(performAction.Item1, healSpell, ConditionsPerformActionHealSpell()),
            new(performAction.Item1, iceSpell, ConditionsPerformActionIceSpell()),
            new(performAction.Item1, fireSpell, ConditionsPerformActionFireSpell()),
            new(performAction.Item1, swordSpell, ConditionsPerformActionSwordSpell())
        ];
        
        performAction.Item2.AddRange(perform);
    }

    private List<Func<bool>> ConditionsIdlePerformAction()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _actionCooldown.Timer >= _actionCooldown.End);
        result.Add(() => ConditionsCollection.IsManaHigh());
        result.Add(() => ConditionsCollection.AmountOfEnemies() > 1);
        return result;
    }

    private List<Func<bool>> ConditionsIdleIceSpell()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.ContainsSpell(ItemSubType.IceSpikes));
        result.Add(() => ConditionsCollection.EnemyIsSuperClose());
        result.Add(() => _actionCooldown.Timer >= _actionCooldown.End);
        result.Add(() => ConditionsCollection.CurrentMana() >= Spells.AllySpells.IceSpikesSpell.SpellManaCost);
        return result;
    }

    private List<Func<bool>> ConditionsChangePositionPerformAction()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _actionCooldown.Timer >= _actionCooldown.End);
        result.Add(() => ConditionsCollection.IsAllyHealthLow() || 
                         ConditionsCollection.IsPetHealthLow() || 
                         ConditionsCollection.IsPlayerHealthLow() ||
                         ConditionsCollection.IsManaHigh() && ConditionsCollection.AmountOfEnemies() > 1
                         );
        result.Add(() => !ConditionsCollection.IsManaEmpty());
        return result;
    }

    private List<Func<bool>> ConditionsChangePositionChangeEntity()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.AllyIsDead());
        return result;
    }

    private List<Func<bool>> ConditionsIdleChangeEntity()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.AllyIsDead());
        return result;
    }

    private List<Func<bool>> ConditionsChangeEntityIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.AllyIsAlive());
        return result;
    }

    private List<Func<bool>> ConditionsIdleChangePosition()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _walkCooldown.Timer >= _walkCooldown.End);
        result.Add(() => ConditionsCollection.DistanceAllyPlayer() > Radius * Radius * 4);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => _actionCooldown.Timer < _actionCooldown.End);
        return result;
        
    }

    private List<Func<bool>> ConditionsChangePositionIdle()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.DistanceAllyPlayer() <= Radius * Radius * 4);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionFireSpell()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.EnemyIsMid());
        result.Add(() => ConditionsCollection.ContainsSpell(ItemSubType.Firebird));
        result.Add(() => ConditionsCollection.CurrentMana() >= Spells.AllySpells.FireSpell.SpellManaCost);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionSwordSpell()
    {
        var result = new List<Func<bool>>();
        result.Add(() => !ConditionsCollection.EnemyIsMid());
        result.Add(() => ConditionsCollection.IsEnemyInRange());
        result.Add(() => ConditionsCollection.ContainsSpell(ItemSubType.HolySwords));
        result.Add(() => ConditionsCollection.CurrentMana() >= Spells.AllySpells.HolySwordsSpell.SpellManaCost);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionIceSpell()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.EnemyIsClose());
        result.Add(() => ConditionsCollection.ContainsSpell(ItemSubType.IceSpikes));
        result.Add(() => ConditionsCollection.CurrentMana() >= Spells.AllySpells.IceSpikesSpell.SpellManaCost);
        return result;
    }

    private List<Func<bool>> ConditionsPerformActionHealSpell()
    {
        var result = new List<Func<bool>>();
        result.Add(() => ConditionsCollection.IsAllyHealthLow() ||
                         ConditionsCollection.IsPlayerHealthLow());
        result.Add(() => ConditionsCollection.ContainsSpell(ItemSubType.Healing));
        result.Add(() => ConditionsCollection.CurrentMana() >= Spells.AllySpells.HealingSpell.SpellManaCost);
        return result;
    }
    
}