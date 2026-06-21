using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Behavior;

public class MimicBehaviorComponent : GameObjectComponent
{
    private readonly Vector2 _offset = new(90, 100);
    
    [JsonInclude]
    [JsonConverter(typeof(ChestItemsConverter))]
    private ChestItems _chestItems;
    
    public ChestItems ChestItems => _chestItems;
    
    [JsonConstructor]
    public MimicBehaviorComponent(ChestItems chestItems)
    {
        _type = GameObjectComponentType.BehaviorComponent;
        _chestItems = chestItems;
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
    /// Spawn Items that the mimic drops. Upon death a mimic spawns the same items as a chest would
    /// </summary>
    public void SpawnItem()
    {
        var pos = GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._position + _offset;
        _chestItems.SpawnItem(pos);
    }
}