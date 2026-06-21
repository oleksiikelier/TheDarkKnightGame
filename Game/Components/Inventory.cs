using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Screens;
using Action = TheDarkKnight.Managers.Action;
using TheDarkKnight.Game.Character;
using System;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Game.Items.ItemEffects;
using TheDarkKnight.Managers;
using PlayerCharacter = TheDarkKnight.Game.Character.PlayerCharacter;


namespace TheDarkKnight.Game.Components;

public class PlayerInventory{
    public int Gold {get; set;}
    
    // [JsonConverter(typeof(DictionaryWithANonPrimitiveKeyConverter<ItemData, int>))]
    public Dictionary<ItemSubType, int> Runes {get; set;}
    public ItemManager ItemManager;


    public bool IsInventoryFull {get; set;}
    [JsonInclude] private bool _isBarFull;
    [JsonInclude]
    private int _firstFreeSlot;

    [JsonInclude] private ItemData _currentMap;
    public List<ItemData> InventoryBar {get; set;}

    public List<ItemData> _permanentObjects { get; set; }
    public ItemData currentSword {get; set;}
    public ItemData[,] BackPack {get; set;}
    
    private const int SlotsX = 5; 
    private const int SlotsY = 3;

    [JsonInclude] private int _firstFreeGridX;
    [JsonInclude] private int _firstFreeGridY;
    
    [JsonInclude]
    private int _currentInventorySlotX; // Backing field
    [JsonInclude]
    private int _currentInventorySlotY;

    [JsonInclude] private int _firstFreeRune;

    public int CurrentInventorySlotY
    {
        get{return _currentInventorySlotY;}
        set{_currentInventorySlotY = (value % SlotsY + SlotsY) % SlotsY;}
    }
    public int CurrentInventorySlotX
    { get { return _currentInventorySlotX; }
        set { _currentInventorySlotX = (value % SlotsX + SlotsX) % SlotsX; }
    }

    public PlayerInventory() {
        Gold = 0;
        currentSword = null;
        IsInventoryFull = false;
        _isBarFull = false;
        //_currentMap = GameGlobals._itemManager._items[ItemSubType.Map];
        CurrentInventorySlotX = 0;
        CurrentInventorySlotY = 2;
        ItemManager = new ItemManager();
        GameGlobals._itemManager = ItemManager;
        _currentMap = ItemManager._items[ItemSubType.Map];

        
        // initialize inventory bar
        InventoryBar = new List<ItemData>(SlotsX);
        for (int i = 0; i < SlotsX; i++)
        {
            InventoryBar.Add(null);
        }
        _firstFreeSlot = 0;

        // initialize grid
        BackPack = new ItemData[SlotsX, SlotsY];
        for (int i = 0; i < SlotsX; i++)
        {
            for (int j = 0; j < SlotsY; j++)
            {
                BackPack[i, j] = null;
            }
        }
        _firstFreeGridX = 0;
        _firstFreeGridY = 0;
        
        // initialize Runes
        Runes = new Dictionary<ItemSubType, int>();
        _firstFreeRune = 0;
        

        // initialize permanent list
        _permanentObjects = new List<ItemData>(2);
        _permanentObjects.Add(null);
        _permanentObjects.Add(null);
        
        // debug console call for cheating gold
        GameGlobals._debugConsole.Add(
            "AddGold", "Give a integer, how much gold you want to add.", (count) =>
            {
                ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId))
                    .State.PlayerInventory.Gold += count;
            });
    }
    
    public void AddItem(ItemData item)
    {
        if (item.itemType == ItemType.Gold) {
            Gold += 1;
        }
        else if (item.itemType == ItemType.Sword && currentSword == null)
        {
            currentSword = item;
            ((Swords)currentSword).SetAttackDamage();
            ((Swords)currentSword).SetAttackSpeed();
        }
        else if (item.itemType == ItemType.Permanent)
        {
            //AddToInventory(item);
            if (item.itemSubType == ItemSubType.IceShard)
            {
                ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                    .AllyInventory.AddToPermanentInventory(item);
                ((Permanent)item).Use(gameTime: GameGlobals._gameTime);

            }

            if (item.itemSubType == ItemSubType.ManaBracelet)
            {
                ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                    .AllyInventory.AddToPermanentInventory(item);
                ((Permanent)item).Use(gameTime: GameGlobals._gameTime);
            }

            if (item.itemSubType == ItemSubType.SpeedRing)
            {
                _permanentObjects[0] = item;
                ((Permanent)item).Use(gameTime: GameGlobals._gameTime);

                
            }
            
            if (item.itemSubType == ItemSubType.HealthNecklace)
            {
                _permanentObjects[1] = item;
                ((Permanent)item).Use(gameTime: GameGlobals._gameTime);

            }
        }
        else if (item.itemType == ItemType.Rune)
        { 
            if (!ContainsRune(item.itemSubType))
            {
                if (_firstFreeRune < SlotsX)
                {
                    BackPack[_firstFreeRune, 0] = item;
                    _firstFreeRune++;
                }
                Runes.Add(item.itemSubType, 1);
            }
            else
            {
                foreach (var rune in Runes.Keys)
                {
                    if (rune == item.itemSubType)
                    {
                        Runes[rune]++;
                    }
                }
            }
        }
        else
        {
            AddToInventory(item);
        }
    }
    
    public bool ContainsSpecific(ItemSubType itemSubType)
    {
        foreach (ItemData item in InventoryBar)
        {
            if (item?.itemSubType == itemSubType)
            {
                return true;
            }
        }

        for (int i = 0; i < SlotsX; i++)
        {
            for (int j = 0; j < SlotsY; j++)
            {
                if (BackPack[i, j]?.itemSubType == itemSubType)
                {
                    return true;
                }
            }
        }
        
        if (_permanentObjects[0] != null && _permanentObjects[0].itemSubType == itemSubType)
        {
            return true;
        }
        
        if (_permanentObjects[1] != null && _permanentObjects[1].itemSubType == itemSubType)
        {
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// Get the ItemData out of the inventory, if it exists, else returns null (Also checks in the current sword and permament item list)
    /// </summary>
    /// <param name="itemSubType">ItemSubType of the item to be returned</param>
    /// <returns></returns>
    public ItemData getItemData(ItemSubType itemSubType)
    {
        foreach (ItemData item in InventoryBar)
        {
            if (item?.itemSubType == itemSubType)
            {
                return item;
            }
        }

        for (int i = 0; i < SlotsX; i++)
        {
            for (int j = 0; j < SlotsY; j++)
            {
                if (BackPack[i, j]?.itemSubType == itemSubType)
                {
                    return BackPack[i, j];
                }
            }
        }

        if (_permanentObjects[0] != null && _permanentObjects[0].itemSubType == itemSubType)
        {
            return _permanentObjects[0];
        }
        
        if (_permanentObjects[1] != null && _permanentObjects[1].itemSubType == itemSubType)
        {
            return _permanentObjects[1];
        }

        if (currentSword != null && currentSword.itemSubType == itemSubType)
        {
            return currentSword;
        }
        
        return null;
    }

    /// <summary>
    /// Checks efficiently if a rune is there.
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public bool ContainsRune(ItemSubType item)
    {
        foreach (var rune in Runes)
        {
            if (rune.Key == item && rune.Value > 0)
            {
                return true;
            }
        }
        return false;
    }
    
    /// <summary>
    /// Returns the amount of runes of the given ItemSubType
    /// </summary>
    /// <param name="item">Rune that should be checked for</param>
    /// <returns></returns>
    public int AmountRune(ItemSubType item)
    {
        foreach (var rune in Runes)
        {
            if (rune.Key == item) return rune.Value;
        }
        return 0;
    }
    
    /// <summary>
    /// Used to remove runes. Special logic, so separate function.
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public void RemoveRune(ItemSubType item)
    {
        foreach (var rune in Runes)
        {
            if (rune.Key == item && rune.Value > 1)
            {
                Runes[rune.Key]--;
            }
            else if (rune.Key == item && rune.Value == 1)
            {
                Runes.Remove(rune.Key);
                for (int i = 0; i < SlotsX; i++)
                {
                    if (BackPack[i, 0]?.itemSubType == item)
                    {
                        BackPack[i, 0] = null;
                        RunePointerReCalibrate();
                    }
                }
            }
        }
    }

    private void RunePointerReCalibrate()
    {
        for (int i = 0; i < SlotsX; i++)
        {
            if (BackPack[i, 0] == null)
            {
                _firstFreeRune = i;
                return;
            }
        }

    }

    private void AddToInventory(ItemData item)
    {
        if (_firstFreeSlot < SlotsX && !_isBarFull)
        {
            InventoryBar[_firstFreeSlot] = item;
            SlotPointerReCalibrate();
        }
        else
        {
            AddToGrid(item);
        }
    }

    private void AddToGrid(ItemData item)
    {
        if (!IsInventoryFull)
        {
            BackPack[_firstFreeGridX, _firstFreeGridY + 1] = item;
            if (_firstFreeGridX == SlotsX - 1 && _firstFreeGridY != SlotsY - 2)
            {
                _firstFreeGridX = 0;
                _firstFreeGridY += 1;
            }
            else
            {
                _firstFreeGridX++;
            }
        }
        else
        {
            return;
        }
        if (_firstFreeGridX == SlotsX && _firstFreeGridY == SlotsY - 2)
        {
            IsInventoryFull = true;
        }
        else
        {
            GridPointerReCalibrate();
        }
    }

    public void RemoveFromInventoryTotal()
    {
        IsInventoryFull = false;
        // the item, which is dropped
        ItemData item = default;
        if (CurrentInventorySlotY == SlotsY - 1)
        {
            if (InventoryBar[CurrentInventorySlotX] == null)
            {
                return;
            }

            item = InventoryBar[CurrentInventorySlotX];
            InventoryBar[CurrentInventorySlotX] = null;
            SlotPointerReCalibrate();
        }
        else
        {
            if (BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1] == null)
            {
                return;
            }

            item = BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1];
            BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1] = null;
            GridPointerReCalibrate();
        }
    }
    
   
    /// <summary>
    /// Removes an Item of given type from the Player Inventory (Backpack or hud slots) if it exists
    /// </summary>
    /// <param name="itemSubType">Which item should be removed</param>
    /// <returns>returns true if item was removed, false otherwise (item not found in this case)</returns>
    public bool RemoveFromInventoryTotalByType(ItemSubType itemSubType)
    {
        IsInventoryFull = false;
        for (int i = 0; i < SlotsX; i++)
        {
            for (int j = 0; j < SlotsY; j++)
            {
                if (BackPack[i, j]?.itemSubType == itemSubType)
                {
                    BackPack[i, j] = null;
                    return true;
                }
            }
        }

        for (int i = 0; i < SlotsX; i++)
        {
            if (InventoryBar[i]?.itemSubType == itemSubType)
            {
                InventoryBar[i] = null;
                return true;
            }
        }
        return false;
    }
    
    public void RemoveFromInventory()
    {
        IsInventoryFull = false;
        // the item, which is dropped
        ItemData item = default;
        if (CurrentInventorySlotY == SlotsY - 1)
        {
            if (InventoryBar[CurrentInventorySlotX] == null)
            {
                return;
            }
            item = InventoryBar[CurrentInventorySlotX];
            InventoryBar[CurrentInventorySlotX] = null;
            SlotPointerReCalibrate();
        }
        else
        {
            if (BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1] == null)
            {
                return;
            }
            item = BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1];
            BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1] = null;
            GridPointerReCalibrate();
        }

        // get spawn position
        var newSpawnPosition = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
        var newItem = new Item(item, newSpawnPosition);
        
        
        if (item.itemSubType == ItemSubType.Bomb)
        {
            newItem.AddComponent(new CollisionComponent(
                new Rectangle(Point.Zero, item.size.ToPoint()),
                Rectangle.Empty, 
                new Point(11, 22)));
            newItem.AddComponent(new ItemHandleCollisionComponent(item));
            newItem.AddComponent(new BombDrawComponent(
                FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.BombLayeredTextures),  new Vector2(1f, 1f), item));
            
            var explosionEffect = new ExplosionEffect();
            explosionEffect.SetGameObjectInitialPosition(newSpawnPosition + ExplosionEffectData.OffsetToBomb);
            GameGlobals._gameObjectManager.AddGameObject(explosionEffect);
            newItem.AddEffect(explosionEffect, "explosion_effect");
        }
        
        else
        {
            // create new item
            newItem.AddComponent(new CollisionComponent(new Rectangle(Point.Zero, item.size.ToPoint()),Rectangle.Empty, (- item.size / 2).ToPoint()));
            newItem.AddComponent(new ItemHandleCollisionComponent(item));
            newItem.AddComponent(new ItemDrawComponent(item));

        }
        
        // hand it over to the game object Manager
        GameGlobals._gameObjectManager.AddGameObject(newItem);
    }

    private void SlotPointerReCalibrate()
    {
        for (int i = 0; i < SlotsX; i++)
        {
            if (InventoryBar[i] == null)
            {
                _firstFreeSlot = i;
                _isBarFull = false;
                return;
            }
        }
        _isBarFull = true;
    }

    private void GridPointerReCalibrate()
    {
        for (int i = 0; i < SlotsX; i++)
        {
            for (int j = 1; j < SlotsY; j++)
            {
                if (BackPack[i, j] == null)
                {
                    _firstFreeGridX = i;
                    _firstFreeGridY = j - 1;
                    return;
                }
            }
        }
    }
    
    public void DrawInventory(SpriteBatch spriteBatch, Rectangle inventoryBar, Texture2D slotTexture, Texture2D highlightTexture)
    {
        var inventorySlot = new Rectangle(inventoryBar.X, inventoryBar.Y,
            inventoryBar.Width / SlotsX, inventoryBar.Height);

        for (int i = 0; i < SlotsX; i++)
        {
            spriteBatch.Draw(slotTexture, inventorySlot, Color.White);
            if (InventoryBar[i] != null)
            {
                Hud.DrawInBackground(spriteBatch, inventorySlot, 0.5f, InventoryBar[i].texture.GetTexture(), 0.5f);
            }
            if (CurrentInventorySlotX == i && CurrentInventorySlotY == 2)
            {
                Hud.DrawInBackground(spriteBatch, inventorySlot,0.7f, highlightTexture, 0.7f);
            }

            inventorySlot.X += inventorySlot.Width;
            
        }
    }

    public void DrawGrid(SpriteBatch spriteBatch, Rectangle backPackGrid, Texture2D basicSlotTexture,
        Texture2D runesSlotTexture, Texture2D highlightTexture, float scale)
    {
        var gridSlot = new Rectangle(backPackGrid.X, backPackGrid.Y, backPackGrid.Width / SlotsX,
            backPackGrid.Height / SlotsY);
        for (int i = 0; i < SlotsX; i++)
        {
            gridSlot.Y = backPackGrid.Y;
            for (int j = 0; j < SlotsY; j++)
            {
                if (j == 0)
                {
                    spriteBatch.Draw(runesSlotTexture, gridSlot, Color.White);
                    if (BackPack[i, j] != null)
                    {
                        try
                        {
                            Hud.DrawInBackground(spriteBatch, gridSlot, 0.5f, BackPack[i, j].texture.GetTexture(),
                                0.5f);
                            Screens.BackPack.DrawIndex(spriteBatch, gridSlot, Runes[BackPack[i, j].itemSubType], scale);
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("BackPack: " + BackPack[i, j]);
                            foreach (var rune in Runes)
                            {
                                Console.WriteLine("Rune: "+ rune.Value);
                            }
                        }
                    }
                }
                else
                {
                    spriteBatch.Draw(basicSlotTexture, gridSlot, Color.White);
                    if (BackPack[i, j] != null)
                    {
                        Hud.DrawInBackground(spriteBatch, gridSlot, 0.5f, BackPack[i, j].texture.GetTexture(), 0.5f);
                    }

                    if (CurrentInventorySlotX == i && CurrentInventorySlotY == j - 1)
                    {
                        Hud.DrawInBackground(spriteBatch, gridSlot, 0.7f, highlightTexture, 0.7f);
                    }
                }
                gridSlot.Y += gridSlot.Height;
            }
            gridSlot.X += gridSlot.Width;
        }
    }

    public void DrawImportant(SpriteBatch spriteBatch, Rectangle icon,Rectangle backpackSize, Texture2D swordBackground
    , Texture2D permanentBackground, GraphicsDeviceManager graphics)
    {
        // draw the empty rectangles for sword and permanent objects
            var size = new Rectangle(0, 0, backpackSize.Width / SlotsX, backpackSize.Height / SlotsY);
            var sword = Hud.Positioning(size, HudPosition.RightOf, icon, 76, graphics);
            var permanentNecklace = Hud.Positioning(size, HudPosition.LeftOf, icon, 76, graphics);
            var permanentRing = Hud.Positioning(size, HudPosition.BelowOf, permanentNecklace, 76, graphics);
            var map = Hud.Positioning(size, HudPosition.BelowOf, sword, 76, graphics);
            spriteBatch.Draw(swordBackground, sword, Color.White);
            spriteBatch.Draw(permanentBackground, permanentRing, Color.White);
            spriteBatch.Draw(permanentBackground, permanentNecklace, Color.White);
            spriteBatch.Draw(swordBackground, map, Color.White);
            
            // Draw the Item textures, in case they exist
            if (_permanentObjects[0] != null)
            {
                Hud.DrawInBackground(spriteBatch, permanentNecklace, 0.5f, _permanentObjects[0].texture.GetTexture(), 0.5f);
            }

            if (_permanentObjects[1] != null)
            {
                Hud.DrawInBackground(spriteBatch, permanentRing, 0.5f, _permanentObjects[1].texture.GetTexture(), 0.5f);
            }
            
            if (currentSword != null)
            {
                Hud.DrawInBackground(spriteBatch, sword, 0.5f, currentSword.texture.GetTexture(), 0.5f, null);
            }

            if (_currentMap != null)
            {
                Hud.DrawInBackground(spriteBatch, map, 0.5f, _currentMap.texture.GetTexture(), 0.5f, null);
            }
    
    }

    private void ItemInteraction()
    {
        ItemData item = default;
        bool fromBar = false;
        if (CurrentInventorySlotY == 2)
        {
            if (InventoryBar[CurrentInventorySlotX] == null)
            {
                return;
            }
            item = InventoryBar[CurrentInventorySlotX];
            InventoryBar[CurrentInventorySlotX] = null;
            fromBar = true;
        }
        else
        {
            if (BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1] == null)
            {
                return;
            }
            item = BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1];
            BackPack[CurrentInventorySlotX, CurrentInventorySlotY + 1] = null;
        }
        var allyInventory = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
            .AllyInventory;
        switch (item.itemType)
        {
            case ItemType.Sword:
                AddToInventory(currentSword);
                currentSword = item;
                ((Swords)currentSword).SetAttackDamage();
                ((Swords)currentSword).SetAttackSpeed();
                
                break;
            case ItemType.Scroll:
                ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                    .AllyInventory.AddToInventory(item);
                break;
            case ItemType.Permanent:
                if (item.itemSubType == ItemSubType.IceShard)
                {
                    ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                        .AllyInventory.AddToInventory(item);
                    ((Permanent)item).Use(gameTime: GameGlobals._gameTime);
                }
                else
                {
                    _permanentObjects.Add(item);
                    ((Permanent)item).Use(gameTime: GameGlobals._gameTime);
                }
                break;
            case ItemType.Potion:
            case ItemType.MysticalFlower:
                if (!allyInventory.InventoryFull)
                {
                    allyInventory.AddToInventory(item);
                }
                else
                {
                    AddToGrid(item);
                }
                break;
            default:
                if (fromBar)
                {
                    AddToGrid(item);
                    SlotPointerReCalibrate();
                }
                else
                {
                    AddToInventory(item);
                    GridPointerReCalibrate();
                }
                break;
        }
        SlotPointerReCalibrate();
        GridPointerReCalibrate();
    }

    public void UseItem()
    {
        Console.WriteLine($"{InventoryBar[CurrentInventorySlotX]}");
        if (InventoryBar[CurrentInventorySlotX] == null)
        {
            return;
        }
        ItemData item;
        if (InventoryBar[CurrentInventorySlotX] != null)
        {
            item = InventoryBar[CurrentInventorySlotX];
            Console.WriteLine("Trying to use: " + item);
            switch (item.itemType)
            {
                case ItemType.Potion:
                    switch (item.itemSubType)
                    {
                        case ItemSubType.HealingPotion1:
                            ((Potion)GameGlobals._itemManager._items[ItemSubType.HealingPotion1]).Healing();
                            break;
                        case ItemSubType.HealingPotion2:
                            ((Potion)GameGlobals._itemManager._items[ItemSubType.HealingPotion2]).Healing();
                            break;
                        case ItemSubType.ManaPotion1:
                            ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion1]).ManaIncrease();
                            break;
                        case ItemSubType.ManaPotion2:
                            ((Potion)GameGlobals._itemManager._items[ItemSubType.ManaPotion2]).ManaIncrease();
                            break;
                    }
                    break;
                
                case ItemType.MysticalFlower:
                    ((MysticalFlower)GameGlobals._itemManager._items[ItemSubType.MysticalFlower]).Use();
                    break;
                case ItemType.PotionOfLife:
                    ((PotionOfLife)item).Revive();
                    break;
            }
        }
    }

    public void Update(GameTime gameTime)
    {
        if (GameGlobals._backpack.State == BackPackState.Close)
        {
            CurrentInventorySlotY = 2;
        }
        var inputAction = GameGlobals._inputManager.GetAction();
        if (inputAction == Action.InventoryRight)
        {
            CurrentInventorySlotX += 1;
        }
        else if (inputAction == Action.InventoryLeft)
        {
            CurrentInventorySlotX -= 1;
        }

        if (inputAction == Action.UseItem)
        {
            UseItem();
        }

        if (GameGlobals._backpack.State == BackPackState.Open)
        {
            if (inputAction == Action.InventoryInteract)
            {
                ItemInteraction();
            }
            if (inputAction == Action.InventoryUp)
            {
                CurrentInventorySlotY -= 1;
            }
            else if (inputAction == Action.InventoryDown)
            {
                CurrentInventorySlotY += 1;
            }
        }

        if (((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
            .AllyInventory.PermanentItems[0] != null)
        {
            if (((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                .AllyInventory.PermanentItems[0].itemSubType == ItemSubType.IceShard)
            {
                ((Permanent)((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                    .AllyInventory.PermanentItems[0]).Use(gameTime);
            }
        }

        if (((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
            .AllyInventory.PermanentItems[1] != null)
        {
            if (((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                    .AllyInventory.PermanentItems[1].itemSubType == ItemSubType.IceShard)
            {
                ((Permanent)((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                    .AllyInventory.PermanentItems[1]).Use(gameTime);
            }
        }

        //  Console.WriteLine(((Swords)currentSword).AttackDamage);
        if (inputAction == Action.DropItem)
        {
            RemoveFromInventory();
        }
    }
}