using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Behavior;

public class BringerOfDeathBehaviorComponent : GameObjectComponent
{
    private readonly Vector2 _offset = new(120, 140);
    
    [JsonConstructor]
    public BringerOfDeathBehaviorComponent()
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
    /// Spawn Items at the owner position
    /// </summary>
    public void SpawnItem()
    {
        var pos = GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._position + _offset;
        EnemyItemSpawner.SpawnItem(pos, true);
    }
}