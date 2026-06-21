using System;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Behavior;

public class FlameTrapBehaviorComponent : GameObjectComponent
{
    public FlameTrapBehaviorComponent()
    {
        _type = GameObjectComponentType.BehaviorComponent;
    }
    
    public override void Initialize()
    {
        
    }
    
    public override void Update(GameTime gameTime, string memberName = "")
    {
        
    }

    public override void Draw(GameTime gameTime)
    {
        
    }
 
    /// <summary>
    /// If active we want the FlameTrap to have an attack hitbox to be able to deal damage
    /// If not active we want the Flame Trap to have no attack hitbox and to not deal damage
    /// </summary>
    /// <param name="active">If true the flame trap gets an attack hitbox, else flame trap gets an empty attack hitbox</param>
    public void SetAttack(bool active)
    {
        var flameTrap = OwnerAsFlameTrap();
        if (active)
        {
            flameTrap.SetNewAttackOffset(FlameTrapData.IdleOffset + new Point(0, -60));
            flameTrap.SetNewAttackHitbox(FlameTrapData.FlameHitbox);
        }
        else
        {
            flameTrap.SetNewAttackOffset(FlameTrapData.IdleOffset);
            flameTrap.SetNewAttackHitbox(Rectangle.Empty);
        }
    }
    
    /// <summary>
    /// Helper function to get the FlameTrap Object, that is the owner
    /// </summary>
    /// <returns>Flame Trap</returns>
    /// <exception cref="NullReferenceException">Raised if object is not a FlameTrap</exception>
    private FlameTrap OwnerAsFlameTrap()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (owner is FlameTrap flameTrap)
        {
            return flameTrap;
        }
        throw new NullReferenceException("Null reference in OwnerAsFlameTrap.");
    }
}