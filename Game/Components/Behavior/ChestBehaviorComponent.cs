using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Items;

namespace TheDarkKnight.Game.Components.Behavior;

public class ChestBehaviorComponent : GameObjectComponent
{
    private readonly Random _turnIntoMimicChance;
    private const float SpawnThreshhold = 0.6f;
    private readonly Vector2 _offset = new(80, 160);
    
    [JsonInclude]
    private bool _isChestClosed = true;

    [JsonInclude]
    [JsonConverter(typeof(ChestItemsConverter))]
    private ChestItems _chestItems;
    
    public ChestItems ChestItems => _chestItems;
    
    public bool IsChestClosed => _isChestClosed;
    
    [JsonConstructor]
    public ChestBehaviorComponent(ChestItems chestItems)
    {
        _type = GameObjectComponentType.BehaviorComponent;
        _chestItems = chestItems;
        _turnIntoMimicChance = new Random();
    }
    
    public override void Initialize() {}
    
    public override void Update(GameTime gameTime, string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Chest;
        var playerCharacter = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId) as PlayerCharacter;
        var containsKey = playerCharacter!.State.PlayerInventory.ContainsSpecific(ItemSubType.BloddyKey);
        
        var drawComponent = owner!.GetComponentByType(GameObjectComponentType.DrawComponent) as ChestDrawComponent;

        if (!_isChestClosed || !IsPlayerNearby() || !Keyboard.GetState().IsKeyDown(Keys.E) || !containsKey) return;
        _isChestClosed = false;
        drawComponent?.TriggerChestOpenAnimation();
        GameGlobals._runStatistics.ChestsOpened();
        
        
        if (_turnIntoMimicChance.NextDouble() >= SpawnThreshhold)
        {
            
            drawComponent?.TriggerDisappearingAnimation();
            owner.SetNewBodyHitbox(Rectangle.Empty);
            owner._isActive = false;
            GameObjectsSpawnerManager.SpawnEnemy<Mimic>(1, owner._position);
        }

        
        foreach (var chestItem in playerCharacter.State.PlayerInventory.InventoryBar)
        {
            if (chestItem?.itemSubType == ItemSubType.BloddyKey)
            {
                playerCharacter.State.PlayerInventory.RemoveFromInventoryTotalByType(ItemSubType.BloddyKey);
                playerCharacter.State.bloddyKeyAmount--;
                return;
            }
        }
        foreach (var chestItem in playerCharacter.State.PlayerInventory.BackPack)
        {
            if (chestItem?.itemSubType == ItemSubType.BloddyKey)
            {
                playerCharacter.State.PlayerInventory.RemoveFromInventoryTotalByType(ItemSubType.BloddyKey);
                playerCharacter.State.bloddyKeyAmount--;
                return;
            }
        }
    }

    public override void Draw(GameTime gameTime) {}
    
    /// <summary>
    /// Return true if the player is near enough the wooden object
    /// (Attack-Hitbox of the Player and WoodenObject Sprite-Hitbox intersect)
    /// </summary>
    /// <returns>bool: true if player nearby, else false</returns>
    public bool IsPlayerNearby()
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var playerAttackHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetAttackHitbox();
        return owner.GetSpriteHitbox().Intersects(playerAttackHitbox);
    }

    /// <summary>
    /// Spawn Items that the chest drops. I spawn them in front of the chest
    /// </summary>
    public void SpawnItem()
    {
        var pos = GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._position + _offset;
        _chestItems.SpawnItem(pos);
    }
}