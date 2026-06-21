using System;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Behavior;

public class WoodenObjectBehaviorComponent : GameObjectComponent
{
    private readonly Vector2 _offset = new(60, 100);

    public bool isDestroyed = false;
    
    [JsonConstructor]
    public WoodenObjectBehaviorComponent()
    {
        _type = GameObjectComponentType.BehaviorComponent;
    }
    
    public override void Initialize() {}
    
    public override void Update(GameTime gameTime, string memberName = "")
    {
        
    }

    public override void Draw(GameTime gameTime) {}
    
    /// <summary>
    /// Return true if the player is near enough the wooden object
    /// (Attack-Hitbox of the Player and WoodenObject Sprite-Hitbox intersect)
    /// </summary>
    /// <returns>bool: true if player nearby, else false</returns>
    public bool IsPlayerNearby()
    {
        var playerAttackHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetAttackHitbox();
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        return owner.GetSpriteHitbox().Intersects(playerAttackHitbox);
    }

    /// <summary>
    /// Spawn Items at the owner position
    /// </summary>
    public void SpawnItem()
    {
        // Spawn one coin
        var pos = GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._position + _offset;
        var coin = ItemSpawner.CreateGold(pos);
        GameGlobals._gameObjectManager.AddGameObject(coin);
        
        // Check if another coin should be spawned (50% chance)
        var rand = new Random();
        if (rand.Next(0, 2) != 0) return;
        var anotherCoin = ItemSpawner.CreateGold(pos + ItemSpawner.offset1);
        GameGlobals._gameObjectManager.AddGameObject(anotherCoin);
    }
}