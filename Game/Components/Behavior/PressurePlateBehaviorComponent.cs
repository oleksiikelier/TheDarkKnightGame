using System;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Behavior;

public class PressurePlateBehaviorComponent : GameObjectComponent
{
    [JsonInclude]
    private float _currentTime;
    private const float TriggerInterval = 3f;
    private const string AnimationTrigger = "TriggerAnimation";
    
    public PressurePlateBehaviorComponent()
    {
        _type = GameObjectComponentType.BehaviorComponent;
    }

    public override void Initialize()
    {
        
    }
    
    public override void Update(GameTime gameTime, string memberName = "")
    {
        _currentTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    public override void Draw(GameTime gameTime)
    {
        
    }
 
    public PressurePlate OwnerAsPressurePlate()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (owner is PressurePlate pressurePlate)
        {
            return pressurePlate;
        }
        throw new NullReferenceException("Null reference in OwnerAsPressurePlate.");
    }

    public bool Trigger(string memberName)
    {
        if (!(_currentTime >= TriggerInterval) || memberName != AnimationTrigger) return false;
        
        _currentTime -= TriggerInterval; 
        return true;
    }
}