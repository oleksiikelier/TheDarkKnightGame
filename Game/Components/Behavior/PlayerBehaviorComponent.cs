using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Behavior;

public class PlayerBehaviorComponent : GameObjectComponent
{
    [JsonConstructor]
    public PlayerBehaviorComponent()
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
 
}