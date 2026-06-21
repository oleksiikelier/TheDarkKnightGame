using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Behavior.StateMachine;

/// <summary>
/// A state does always have its string name, like "idle" and the priority this State has.
/// The priority is for the case, that many different states can be switched to at the same time.
/// The EventHandler holds all the events, which should be awake, while this state is active.
/// </summary>
/// <param name="name"></param>
/// <param name="priority"></param>
/// <param name="handler"></param>
public class State
{
    public readonly string Name;
    public int Priority;
    public Cooldown Cooldown;
    public event EventHandler<GameTime> Handler; 
    
    [JsonConstructor] public State(){}

    public State(string name, int priority, EventHandler<GameTime> handler, Cooldown cooldown = null)
    {
        Name = name;
        Priority = priority;
        Handler = handler;
        Cooldown = cooldown;
    }

    /// <summary>
    /// Triggers all the events related to this State
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="gameTime"></param>
    public bool Execute(object sender, GameTime gameTime)
    {
        Handler?.Invoke(sender, gameTime);
        if (Handler is null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    
    
    /// <summary>
    /// Shows the current state name.
    /// </summary>
    public void Print()
    {
        Console.WriteLine("State: " + Name);
    }
    
}

/// <summary>
/// Is a connection between two States.
/// It switches the State from Source to Destination, when all the conditions are true.
/// The functions in Conditions should get their Information from GameGlobals and not have parameters.
/// </summary>
/// <param name="source"></param>
/// <param name="destination"></param>
/// <param name="conditions"></param>
public class Edge(State source, State destination, List<Func<bool>> conditions)
{
    public readonly State Source = source;
    public readonly State Destination = destination;
    public List<Func<bool>> Conditions = conditions;
    
    /// <summary>
    /// Checks all the conditions and returns true, when every one is True.
    /// </summary>
    /// <returns></returns>
    public bool Update()
    {
        foreach (var condition in Conditions)
        {
            if (!condition())
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Compares Edges through destination, or directly through a string.
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public override bool Equals(object obj)
    {
        if (obj is Edge edge)
        {
            return Destination == edge.Destination;
        }

        if (obj is string str)
        {
            return Destination.Name == str;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}

public class Cooldown
{
    public double Timer;
    public int End;
    private int _maxStack = 2;

    [JsonConstructor]
    public Cooldown() {}

    public Cooldown(int end, int maxStack = 2)
    {
        Timer = 0;
        End = end;
        _maxStack = maxStack;
    }

    public void Update(GameTime gameTime)
    {
        if (Timer <= End * _maxStack)
        {
            Timer += gameTime.ElapsedGameTime.TotalSeconds;
        }
    }

    public void Exhaust()
    {
        Timer = Math.Max(0, Timer - 2 * End);
    }
    
}


public struct AnimationStructure
{
    public string AnimationName;
    public GameTime InGameTime;
}


public class StateMachineCore : GameObjectComponent
{
    public event EventHandler<GameTime> ChangePosition;
    public event EventHandler<GameTime> ChangeEntity;
    
    
    /// <summary>
    /// Primary Data structure of the StateMachine.
    /// Holds all the Information about the existing States and how they can be switched.
    /// </summary>
    [JsonIgnore]
    public Dictionary<State, List<Edge>> States { get; set; }
    
    public State CurrentState { get; set; }

    public bool _resetCooldownEmergency;
    
    protected StateMachineCore()
    {
        _type = GameObjectComponentType.BehaviorComponent;
        States = new Dictionary<State, List<Edge>>();
        CurrentState = null;
        _resetCooldownEmergency = false;
    }

    /// <summary>
    /// Goes through all the Edges the CurrentState has and switches to one of those if it´s Conditions are true.
    /// Executes the CurrentState`s event.
    /// </summary>
    /// <param name="gameTime"></param>
    /// <param name="memberName"></param>
    public override void Update(GameTime gameTime, string memberName = "")
    {
        if (!States.TryGetValue(CurrentState, out var value)) return;

        var newState = new State("new", -1, null);
        foreach (var edge in value)
        {
            if (edge != null && edge.Update())
            {

                if (edge.Destination.Priority > newState.Priority)
                {
                    newState = edge.Destination;
                }
            }
        }

        if (newState.Name != "new")
        {
            CurrentState = newState;
        }
        
        if (CurrentState.Cooldown != null)
        {
            CurrentState.Cooldown.Exhaust();
        }

        if (GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._objectType == GameObjectType.Ally)
        {
           // CurrentState.Print();
        }

        if (CurrentState.Name == "iceSpell")
        {
            _resetCooldownEmergency = true;
        }

        if (CurrentState.Execute(this, gameTime))
        {
            Console.WriteLine("StateExecution: " + CurrentState.Name);
            CurrentState = GetEntryByStateName("idle").Item1;
        }
    }

    /// <summary>
    /// Initialisation of the four basic states: idle, changePosition, perform Action and changeEntity.
    /// Determining the edges as well, conditions remain null, will be added specifically in each child initialisation. 
    /// </summary>
    public override void Initialize()
    {
        // init states
        var idleState = new State("idle", 0, null);
        var changePositionState = new State("changePosition", 50, ChangePosition);
        var performActionState = new State("performAction", 40, null);
        var changeEntityState = new State("changeEntity", 100, ChangeEntity);
        
        // init idle edges
        var idleToChangePositionEdge = new Edge(idleState, changePositionState, [() => false]);
        var idleToPerformActionEdge = new Edge(idleState, performActionState, [() => false]);
        var idleToChangeEntityEdge = new Edge(idleState, changeEntityState, [() => false]);
        
        // init changePosition edges
        var changePositionToIdleEdge = new Edge(changePositionState, idleState, new List<Func<bool>>());
        var changePositionToPerformActionEdge = new Edge(changePositionState, performActionState, new List<Func<bool>>());
        var changePositionToChangeEntityEdge = new Edge(changePositionState, changeEntityState, new List<Func<bool>>());
        
        // init performAction edges
        var performActionToIdleEdge = new Edge(performActionState, idleState, new List<Func<bool>>());
        var performActionToChangePositionEdge = new Edge(performActionState, changePositionState, new List<Func<bool>>());
        var performActionToChangeEntityEdge = new Edge(performActionState, changeEntityState, [() => false]);
        
        // init changeEntity edges
        var changeEntityToIdleEdge = new Edge(changeEntityState, idleState, [() => false]);
        
        
        // add everything to the States dictionary
        States.Add(idleState, [idleToChangePositionEdge, idleToPerformActionEdge, idleToChangeEntityEdge]);
        States.Add(changePositionState, [changePositionToIdleEdge, changePositionToPerformActionEdge, changePositionToChangeEntityEdge]);
        States.Add(performActionState, [performActionToIdleEdge, performActionToChangePositionEdge, performActionToChangeEntityEdge]);
        States.Add(changeEntityState, [changeEntityToIdleEdge]);
        
        // set CurrentState to idle
        CurrentState = idleState;
    }

    
    /// <summary>
    /// Does a debug drawing of the StateMachine.
    /// </summary>
    /// <param name="gameTime"></param>
    public override void Draw(GameTime gameTime)
    {
    }

    /// <summary>
    /// Searches in the States after a name.
    /// If you get an object and change it, then it automatically changes in the main dictionary.
    /// </summary>
    /// <param name="name"></param>
    /// <returns>Tuple with the Key(State) and the Value(ListOfEdges)</returns>
    /// <exception cref="KeyNotFoundException">Name is not a known State</exception>
    protected (State,List<Edge>) GetEntryByStateName(string name)
    {
        foreach (var state in States)
        {
            if (state.Key.Name == name)
            {
                return (state.Key, state.Value);
            }
        }
        throw new KeyNotFoundException("This state does not exist in the current state collection");
    }

    public override void OnReload()
    {
        var savedCurrentState = CurrentState;
        Console.WriteLine($"Reload StateMachine for {this.GetType().Name}");
        Initialize();
        CurrentState = GetEntryByStateName("idle").Item1;
    }
}