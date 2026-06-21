using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Game.Character;

public class 
    AllyInventory
{
    private const int Slots = 4;
    public List<ItemData> Inventory;
    public List<ItemData> Spells;
    
    public List<ItemData> PermanentItems;

    [JsonInclude] private int _spellIndex;
    public bool InventoryFull;
    
    [JsonInclude]
    private int _firstFreeSlot;
    public AllyInventory()
    {
        // initializing inventory
        Inventory = new List<ItemData>(Slots);
        
        // initializing spells
        Spells = new List<ItemData>(Slots);
        
        // initializing permanent items
        PermanentItems = new List<ItemData>(2);
        PermanentItems = [null, null];
        
        // filling up with null for initialisation
        for (int i = 0; i < Slots; i++)
        {
            Inventory.Add(null);
            Spells.Add(null);
        }

        _firstFreeSlot = 0;
        _spellIndex = 0;

        InventoryFull = false;

    }

    public void AddToInventory(ItemData item)
    {
        if (item.itemType == ItemType.Scroll)
        {
            if (_spellIndex == Slots)
            {
                return;
            }
            Spells[_spellIndex] = item;
            _spellIndex++;
        }
        else
        {
            if (!InventoryFull)
            {
                Inventory[_firstFreeSlot] = item;
                _firstFreeSlot++;
                SlotPointerReCalibrate();
            }
            
        }
    }

    public void RemoveItem(ItemData item)
    {
        for (int i = 0; i < Slots; i++)
        {
            if (Inventory[i] == item)
            {
                Inventory[i] = null;
                SlotPointerReCalibrate();
                return;
            }
        }
    }
    
    public void RemoveSpecificItem(ItemSubType item)
    {
        for (int i = 0; i < Slots; i++)
        {
            if (Inventory[i]?.itemSubType == item)
            {
                Inventory[i] = null;
                SlotPointerReCalibrate();
                return;
            }
        }
    }

    private void SlotPointerReCalibrate()
    {
        for (int i = 0; i < Slots; i++)
        {
            if (Inventory[i] == null)
            {
                InventoryFull = false;
                _firstFreeSlot = i;
                return;
            }
        }
        InventoryFull = true;
    }
    
    

    public bool ContainsItem(ItemSubType item)
    {
        foreach (ItemData element in Inventory)
        {
            if (element?.itemSubType == item)
            {
                return true;
            }
        }
        return false;
    }

    public bool ContainsSpell(ItemSubType item)
    {
        foreach (var spell in Spells)
        {
            if (spell?.itemSubType == item)
            {
                return true;
            }
        }
        return false;
    }

    public ItemData GetItemBySubType((ItemSubType,ItemSubType) item)
    {
        foreach (ItemData element in Inventory)
        {
            if (element?.itemSubType == item.Item1 || element?.itemSubType == item.Item2)
            {
                return element;
            }
        }
        throw new KeyNotFoundException($"the item {item} is not in the Inventory");
    }

    public void AddToPermanentInventory(ItemData item)
    {
        if (PermanentItems[0] == null)
        {
            PermanentItems[0] = item;
        }
        else
        {
            PermanentItems[1] = item;
        }
    }

    public bool CheckPermament(ItemSubType type)
    {
        if (PermanentItems[0] != null && PermanentItems[0].itemSubType == type)
        {
            return true;
        }
        if (PermanentItems[1] != null && PermanentItems[1].itemSubType == type)
        {
            return true;
        }
        return false;
    }
    
    public ItemData GetPermament(ItemSubType type)
    {
        if (PermanentItems[0] != null && PermanentItems[0].itemSubType == type)
        {
            return PermanentItems[0];
        }
        if (PermanentItems[1] != null && PermanentItems[1].itemSubType == type)
        {
            return PermanentItems[1];
        }
        return null;
    }
    
    
    /// <summary>
    /// Draws the inventory of the ally into his BackPack. Spells and Items (except permanent Items)
    /// </summary>
    /// <param name="spriteBatch"></param>
    /// <param name="inventoryBar"></param>
    /// <param name="spellSlotTexture"></param>
    /// <param name="inventorySlotTexture"></param>
    public void DrawInventory(SpriteBatch spriteBatch,Rectangle inventoryBar, Texture2D spellSlotTexture
    , Texture2D inventorySlotTexture)
    {
        // initialize one slot
        // starting with the spells
        var inventorySlot = new Rectangle(inventoryBar.X, inventoryBar.Y, inventoryBar.Width / Slots, inventoryBar.Height);
        
        // Drawing all the spell slots and a spell inside if there is one in the spells collection
        for (int i = 0; i < Slots; i++)
        {
            spriteBatch.Draw(spellSlotTexture, inventorySlot, Color.White);
            if (Spells[i] != null)
            {
                Hud.DrawInBackground(spriteBatch, inventorySlot, 0.5f, Spells[i].texture.GetTexture(), 0.5f);
            }
            inventorySlot.X += inventorySlot.Width;
        }
        
        // resetting the inventory slot, for drawing underneith
        inventorySlot.Y += inventorySlot.Height;
        inventorySlot.X = inventoryBar.X;
        
        // drawing the inventory slots and the item, if needed
        for (int slot = 0; slot < Slots; slot++)
        {
            spriteBatch.Draw(inventorySlotTexture, inventorySlot, Color.White);
            if (Inventory[slot] != null)
            {
                Hud.DrawInBackground(spriteBatch, inventorySlot, 0.5f, Inventory[slot].texture.GetTexture(), 0.5f);
            }
            inventorySlot.X += inventorySlot.Width;
        }
        
    }

    /// <summary>
    /// Draws the permanent items around the ally Icon
    /// </summary>
    /// <param name="spriteBatch"></param>
    /// <param name="icon"></param>
    /// <param name="backpackSize"></param>
    /// <param name="permanentTexture"></param>
    public void DrawImportant(SpriteBatch spriteBatch, Rectangle icon,Rectangle backpackSize, Texture2D permanentTexture)
    {
        // the size of the permanent Objects
        var size = new Rectangle(icon.X, icon.Y, backpackSize.Width / Slots, backpackSize.Height / (Slots / 2) );
        
        // positioning on each side of the icon
        var permanentBracelet = Hud.Positioning(size, HudPosition.LeftOf, icon, 76,
            GameGlobals._graphics);
        var permanentShard = Hud.Positioning(size, HudPosition.RightOf, icon, 76,
            GameGlobals._graphics);
        
        // drawing the background
        spriteBatch.Draw(permanentTexture, permanentBracelet, Color.White);
        spriteBatch.Draw(permanentTexture, permanentShard, Color.White);
        
        // drawing the permanent items
        if (PermanentItems[0] != null)
        {
            Hud.DrawInBackground(spriteBatch, permanentBracelet, 0.5f, PermanentItems[0].texture.GetTexture(), 0.5f);
        }

        if (PermanentItems[1] != null)
        {
            Hud.DrawInBackground(spriteBatch, permanentShard, 0.5f, PermanentItems[1].texture.GetTexture(), 0.5f);
        }
    }
}