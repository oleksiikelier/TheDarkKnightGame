using System;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Objects;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace TheDarkKnight.Game.Components.Collision;


/// <summary>
/// Handles the Collisions for the Item, still needs a Proper CollisionComponent on the Item Object to function.
/// </summary>
public class ItemHandleCollisionComponent : GameObjectComponent
{
    [JsonInclude]
    private ItemData _itemData;
    [JsonConstructor]
    public ItemHandleCollisionComponent() {}
    public ItemHandleCollisionComponent(ItemData itemData) {
        _type = GameObjectComponentType.InteractionComponent;
        _itemData = itemData;
    }
    public override void Draw(GameTime gameTime)
    {

    }

    public override void Initialize()
    {

    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        // Auto Pickup Currencies and Keys
        if (_itemData.itemType is ItemType.Gold or ItemType.Rune or ItemType.Permanent) 
        {
            var playerHitbox = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteHitbox();
            if (!owner.GetSpriteHitbox().Intersects(playerHitbox)) return;
            var itemObject = (Item)owner;
            Console.WriteLine("Item Automatic Pickup: '{0}'", itemObject._itemData.displayName);
            owner._isActive = false;
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.PlayerInventory.AddItem(_itemData);
            switch (_itemData.itemType)
            {
                case ItemType.Gold:
                    GameGlobals._runStatistics.GoldCollected();
                    break;
                case ItemType.Rune:
                    GameGlobals._runStatistics.RunesCollected();
                    break;
            }
        } else {
            if (((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                .PlayerInventory.IsInventoryFull)
            {
                return;
            }
            // Sword/Other Items, need Manual Pick Up
            // If we are Near and press the Pickup button, we pick up the Item
            var playerPosition = GameGlobals._gameObjectManager.GetGameObjectById(
                GameGlobals._playerObjectId).GetSpriteMidPoint();
            var action = GameGlobals._inputManager.GetAction();
            if (action != Managers.Action.PickUpItem) return;
            
            if ( _itemData.itemType != ItemType.Bomb && (playerPosition - owner._position).Length() < 100.0f)
            {
                var itemObject = (Item)owner;
                Console.WriteLine("Item Manual Pickup: '{0}'", itemObject._itemData.displayName);
                owner._isActive = false;
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(
                    GameGlobals._playerObjectId)).State.PlayerInventory.AddItem(_itemData);
            }
            
            else if (_itemData.itemType == ItemType.Bomb && 
                     (playerPosition - owner._position - ItemSpawner.bombOffset).Length() < 100.0f)
            {
                var itemObject = (Item)owner;
                Console.WriteLine("Item Manual Pickup: '{0}'", itemObject._itemData.displayName);
                owner._isActive = false;
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(
                    GameGlobals._playerObjectId)).State.PlayerInventory.AddItem(_itemData);
            }
        }
    }
}