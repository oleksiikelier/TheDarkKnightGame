using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Items;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;


namespace TheDarkKnight.Screens;
 
public enum ShopButtonClick3
{
    ResumeGame = 1,
    StayAtShop = 2,
    PreviousPage = 3,
    NextPage = 4
}

public class Shop3
{
    //Organisation
    private readonly Texture2D _shopBackground;
    private readonly Button _resumeButton;
    private readonly Button _nextButton;
    private readonly Button _previousButton;
    
    //Items
    private readonly Button _potionOfLifeButton;
    private readonly Button _iceShardButton;
    private readonly Button _speedRingButton;
    private readonly Button _healthNecklaceButton;
    private readonly Button _manaBraceletButton;
    private readonly Button _petButton;
    
    //Buy/Update Items
    private readonly Button _potionOfLifeBuyButton;
    private readonly Button _iceShardBuyButton;
    private readonly Button _speedRingBuyButton;
    private readonly Button _healthNecklaceBuyButton;
    private readonly Button _manaBraceletBuyButton;
    private readonly Button _petBuyButton;
    
    private const float DefaultSizeX = 0.13f;
    private const float DefaultSizeY = 0.09f;
    
    private readonly Texture2D _potionOfLifeLoreTexture;
    private readonly Texture2D _iceShardLoreTexture;
    private readonly Texture2D _speedRingLoreTexture;
    private readonly Texture2D _healthNecklaceLoreTexture;
    private readonly Texture2D _manaBraceletLoreTexture;
    private readonly Texture2D _petLoreTexture;
    
    private readonly Texture2D _upgradeTexture;
    private readonly Texture2D _soldTexture;
    private readonly Texture2D _buyTexture;
    
    private readonly List<ItemSubType> _itemTypes = 
    [
        ItemSubType.PotionOfLife, ItemSubType.IceShard, ItemSubType.SpeedRing, ItemSubType.HealthNecklace, ItemSubType.ManaBracelet 
    ];

    private readonly Dictionary<ItemSubType, string> _runeToString = new()
    {
        { ItemSubType.ArcaneRune, "Arcane Rune" },
        { ItemSubType.FrostRune, "Frost Rune" },
        { ItemSubType.SpiritRune, "Spirit Rune" },
        { ItemSubType.VitalityRune, "Vitality Rune" },
        { ItemSubType.WindRune, "Wind Rune" },
    };

    /// <summary>
    /// Initializes the pause menu, including its buttons and background texture.
    /// </summary>
    /// <param name="content">Content manager to load textures and assets.</param>
    /// <param name="screenSize">Used to resize/changes positions of UI-Elements to fit the screen.</param>
    /// <param name="graphics">graphic manager used by the button class.</param>
    public Shop3(ContentManager content, Vector2 screenSize, GraphicManager graphics)
    {
        var defaultSize = new Vector2(screenSize.X * DefaultSizeX, screenSize.Y * DefaultSizeY);

        //Background Texture
        _shopBackground = content.Load<Texture2D>(Paths.ShopBackground6Fields);

        //Loading Textures for OrganisationButtons
        var buyButtonTexture = content.Load<Texture2D>(Paths.ShopBuyButton);
        var resumeButtonTexture = content.Load<Texture2D>(Paths.ShopResumeButton);
        var nextButtonTexture = content.Load<Texture2D>(Paths.ShopNextButton);
        var previousButtonTexture = content.Load<Texture2D>(Paths.ShopPreviousButton);
        _upgradeTexture = content.Load<Texture2D>(Paths.ShopUpgradeButton);
        _soldTexture = content.Load<Texture2D>(Paths.ShopSoldButton);
        _buyTexture = content.Load<Texture2D>(Paths.ShopBuyButton);

        //Loading Textures for Items
        Texture2D potionOfLifeTexture = content.Load<Texture2D>(Paths.PotionOfLifeTexture);
        Texture2D iceShardTexture = content.Load<Texture2D>(Paths.IceShardTexture);
        Texture2D speedRingTexture = content.Load<Texture2D>(Paths.SpeedRingTexture);
        Texture2D healthNecklaceTexture = content.Load<Texture2D>(Paths.HealthNecklaceTexture);
        Texture2D manaBraceletTexture = content.Load<Texture2D>(Paths.ManaBraceletTexture);
        Texture2D petTexture = content.Load<Texture2D>(Paths.PetIcon);
        _potionOfLifeLoreTexture = content.Load<Texture2D>(Paths.PotionOfLifeLore);
        _iceShardLoreTexture = content.Load<Texture2D>(Paths.IceShardLore);
        _speedRingLoreTexture = content.Load<Texture2D>(Paths.SpeedRingLore);
        _healthNecklaceLoreTexture = content.Load<Texture2D>(Paths.HealthNecklaceLore);
        _manaBraceletLoreTexture = content.Load<Texture2D>(Paths.ManaBraceletLore);
        _petLoreTexture= content.Load<Texture2D>(Paths.PetLore);
        
        var position = new Vector2(0, 0); // is irrelevant, the actual position is set in the draw calls

        //Initializing Buttons for Organisation
        _resumeButton = new Button(resumeButtonTexture, "resume", position, defaultSize, graphics);
        _nextButton = new Button(nextButtonTexture, "next", position, defaultSize, graphics);
        _previousButton = new Button(previousButtonTexture, "previous", position, defaultSize, graphics);

        //Initializing Items Buttons
        _potionOfLifeButton = new Button(potionOfLifeTexture, "PotionOfLife", position, defaultSize, graphics);
        _iceShardButton = new Button(iceShardTexture, "IceShard", position, defaultSize, graphics);
        _speedRingButton = new Button(speedRingTexture, "SpeedRing", position, defaultSize, graphics);
        _healthNecklaceButton = new Button(healthNecklaceTexture, "HealthNecklace", position, defaultSize, graphics);
        _manaBraceletButton = new Button(manaBraceletTexture, "ManaBracelet", position, defaultSize, graphics);
        _petButton = new Button(petTexture, "Pet", position, defaultSize, graphics);

        _potionOfLifeBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _iceShardBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _speedRingBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _healthNecklaceBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _manaBraceletBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _petBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize, SpriteFont font)
    {
        var player = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId) as PlayerCharacter;
        var goldScore = player!.State.PlayerInventory.Gold;
        var runeScore = player!.State.PlayerInventory.Runes;
        
        spriteBatch.Begin();

        // Calculate scaling factors to ensure the background fills the entire screen and draw the Background.
        float scaleX = screenSize.X / _shopBackground.Width;
        float scaleY = screenSize.Y / _shopBackground.Height;
        var pricePosition = new Vector2(screenSize.X * 0.2f, screenSize.Y * 0.18f);
        var itemPosition = new Vector2(screenSize.X * 0.11f, screenSize.Y * 0.22f);
        var updatePosition = new Vector2(screenSize.X * 0.8f, screenSize.Y * 0.222f);
        var discriptionPosition = new Vector2(screenSize.X * 0.4f, screenSize.Y * 0.18f);
        var goldPosition = new Vector2(screenSize.X * 0.58f, screenSize.Y * 0.08f);
        var runePosition = new Vector2(screenSize.X * 0.82f, screenSize.Y * 0.0175f);
        var lorePosition = new Vector2(screenSize.X * 0.2f, screenSize.Y * 0.2f);
        
        spriteBatch.Draw(
            _shopBackground,
            new Vector2(0, 0),
            null,
            Color.White,
            0f,
            Vector2.Zero,
            new Vector2(scaleX, scaleY),
            SpriteEffects.None,
            0f
        );
        
        //Drawing OrganisationButtons
        
        _resumeButton.Draw(spriteBatch, 
            new Vector2(screenSize.X * 0.5f, screenSize.Y * 0.95f),
            new Vector2(screenSize.X * 0.18f, screenSize.Y *  0.08f));
        
        _nextButton.Draw(spriteBatch,
            new Vector2(screenSize.X * 0.80f, screenSize.Y * 0.95f),
            new Vector2(screenSize.X * 0.18f, screenSize.Y *  0.08f));
        
        _previousButton.Draw(spriteBatch,
            new Vector2(screenSize.X * 0.20f, screenSize.Y * 0.95f),
            new Vector2(screenSize.X * 0.18f, screenSize.Y *  0.08f));
        
        //Drawing ItemButtons
        List<Button> itemButtons =
        [
            _potionOfLifeButton, _iceShardButton, _speedRingButton, _healthNecklaceButton, _manaBraceletButton, _petButton
        ];
        float nextLine = screenSize.Y*0.122f;
        foreach (Button itemButton in itemButtons)
        {
            itemButton.Draw(spriteBatch, itemPosition,
                new Vector2(screenSize.X * 0.1f, screenSize.Y *  0.1f));
            itemPosition.Y += nextLine;
        }
        
        //Draw Strings:
        var priceSize = font.MeasureString("XXXXXXXXXX"); 
        var priceScale = screenSize.X / (priceSize.X * 11f);
        
        var discription1Size = font.MeasureString("Damage X");
        var discriptionScale = screenSize.X / (discription1Size.X * 11f);
        
        spriteBatch.DrawString(font, 
            $"{goldScore}",
            goldPosition, Color.Gold,0f, Vector2.Zero, screenSize.X * 0.001f, SpriteEffects.None, 0f);
        
        spriteBatch.DrawString(font,
            $"Arcane Rune   {runeScore.GetValueOrDefault(ItemSubType.ArcaneRune, 0)}" +
            $"\nFrost Rune    {runeScore.GetValueOrDefault(ItemSubType.FrostRune, 0)}" +
            $"\nSpirit Rune   {runeScore.GetValueOrDefault(ItemSubType.SpiritRune, 0)}" +
            $"\nVitality Rune {runeScore.GetValueOrDefault(ItemSubType.VitalityRune, 0)}" +
            $"\nWind Rune     {runeScore.GetValueOrDefault(ItemSubType.WindRune, 0)}", 
            runePosition, Color.Gold,0f, Vector2.Zero, screenSize.X * 0.0005f, SpriteEffects.None, 0f);
        
        nextLine = screenSize.Y*0.126f;
        var buttonLine = screenSize.Y*0.123f;
        
        // Draw Prices and buy/upgrade buttons
        Dictionary<ItemSubType, Button> itemButtonMap = new()
        {
            { ItemSubType.PotionOfLife, _potionOfLifeBuyButton },
            { ItemSubType.IceShard, _iceShardBuyButton },
            { ItemSubType.SpeedRing, _speedRingBuyButton },
            { ItemSubType.HealthNecklace, _healthNecklaceBuyButton },
            { ItemSubType.ManaBracelet, _manaBraceletBuyButton },
        };
        
        var saleState = 
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).saleState;
        
        foreach (var itemType in itemButtonMap.Keys)
        {
            var price = "sold out!";
            var texture = _soldTexture;
            
            if (itemType == ItemSubType.PotionOfLife)
            {
                var data = GameGlobals._itemManager._items[ItemSubType.PotionOfLife] as PotionOfLife;
                price = $"{data!.Price} Gold";
                texture = _buyTexture;
            }
            else
            {
                var data = GameGlobals._itemManager._items[itemType] as Permanent;
                if (saleState[itemType] == Sale.buyable)
                {
                    var runes = data!.Price;
                    price = string.Join("\n", runes.Select(rune => $"{_runeToString[rune.Item1]} {rune.Item2}x"));
                    texture = _buyTexture;

                }
                // Already bought but still upgrades left
                else if (saleState[itemType] == Sale.upgradable)
                {
                    price = $"{data!.UpgradePrizes[player.levelState[itemType]]} Gold";
                    texture = _upgradeTexture;
                }
            }
            spriteBatch.DrawString(font, price, pricePosition, 
                Color.White,  0f, Vector2.Zero, priceScale, SpriteEffects.None, 0f);
            
            var buyButton = itemButtonMap[itemType];
            buyButton.Texture = texture;
            if (buyButton.Texture == _soldTexture) buyButton.SetInactive();
            else buyButton.SetActive();
            buyButton.Draw(spriteBatch, updatePosition,
                new Vector2(screenSize.X * 0.15f, screenSize.Y * 0.1f));
            
            pricePosition.Y += nextLine;
            updatePosition.Y += buttonLine;
        }
        
        var pet = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId) as Pet;
        spriteBatch.DrawString(font, pet!.Price != null ? $"{pet.Price} Gold" : "Sold out!", pricePosition,
            Color.White, 0f, Vector2.Zero, priceScale, SpriteEffects.None, 0f);
        _petBuyButton.Texture = pet!.Price != null ? _buyTexture : _soldTexture;
        if (_petBuyButton.Texture == _soldTexture) _petBuyButton.SetInactive();
        else _petBuyButton.SetActive();
        _petBuyButton.Draw(spriteBatch, updatePosition,
            new Vector2(screenSize.X * 0.15f, screenSize.Y * 0.1f));

        nextLine = screenSize.Y*0.126f;
        spriteBatch.DrawString(font, "Revive your fallen\nPet or Ally", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Effect Radius: medium\nFreeze your Enemies", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Movement boost: Medium\nGet yourself some Speed", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Maximal Health Increases\nTwo Possible Upgrade", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Maximal Mana Increases\nOne Possible Upgrade", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "A loyal companion\nmade of stone and magic", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        
        if (_potionOfLifeButton.IsHovering)
        {
            spriteBatch.Draw(
                _potionOfLifeLoreTexture,
                lorePosition,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                new Vector2(scaleX, scaleY),
                SpriteEffects.None,
                0f
            );   
        }
        if (_iceShardButton.IsHovering)
        {
            spriteBatch.Draw(
                _iceShardLoreTexture,
                lorePosition,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                new Vector2(scaleX, scaleY),
                SpriteEffects.None,
                0f
            );   
        }
        
        if (_speedRingButton.IsHovering)
        {
            spriteBatch.Draw(
                _speedRingLoreTexture,
                lorePosition,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                new Vector2(scaleX, scaleY),
                SpriteEffects.None,
                0f
            );   
        }
        
        if (_healthNecklaceButton.IsHovering)
        {
            spriteBatch.Draw(
                _healthNecklaceLoreTexture,
                lorePosition,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                new Vector2(scaleX, scaleY),
                SpriteEffects.None,
                0f
            );   
        }
        
        if (_manaBraceletButton.IsHovering)
        {
            spriteBatch.Draw(
                _manaBraceletLoreTexture,
                lorePosition,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                new Vector2(scaleX, scaleY),
                SpriteEffects.None,
                0f
            );   
        }
        
        if (_petButton.IsHovering)
        {
            spriteBatch.Draw(
                _petLoreTexture,
                lorePosition,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                new Vector2(scaleX, scaleY),
                SpriteEffects.None,
                0f
            );   
        }
        
        spriteBatch.End();
    }
    
    public ShopButtonClick3 Update(PlayerCharacter player)
    {
        _resumeButton.Update();
        _nextButton.Update();
        _previousButton.Update();
        
        if (_nextButton.IsClicked) return ShopButtonClick3.NextPage;
        if (_previousButton.IsClicked) return ShopButtonClick3.PreviousPage;
        if (_resumeButton.IsClicked) return ShopButtonClick3.ResumeGame;

        // Update only to allow hovering, sale logic is no longer applied to them
        _potionOfLifeButton.Update();
        _iceShardButton.Update();
        _speedRingButton.Update();
        _healthNecklaceButton.Update();
        _manaBraceletButton.Update();
        
        // I no longer accept the item buttons, accepting them would need additional logic to avoid bugs
        // Logic is already complex enough.
        Dictionary<Button, ItemSubType> buttonItemMap = new()
        {
            { _potionOfLifeBuyButton, ItemSubType.PotionOfLife },
            { _iceShardBuyButton, ItemSubType.IceShard },
            { _speedRingBuyButton, ItemSubType.SpeedRing },
            { _healthNecklaceBuyButton, ItemSubType.HealthNecklace },
            { _manaBraceletBuyButton, ItemSubType.ManaBracelet}
        };
        
        var saleState = player.saleState;

        var allyInventory = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
            .AllyInventory;
        
        foreach (var button in buttonItemMap.Keys)
        {
            var itemType = buttonItemMap[button];
            
            if (saleState[itemType] == Sale.sold) continue; // button inactive
            
            button.Update();

            if (!button.IsClicked) continue; // Jump to the next button
            
            if (itemType == ItemSubType.PotionOfLife)
            {
                var data = GameGlobals._itemManager._items[ItemSubType.PotionOfLife] as PotionOfLife;
                ShopItemSpawnHelper.ExecuteSale(player, data!.Price, ItemSubType.PotionOfLife);
            }
            else
            {
                var data = GameGlobals._itemManager._items[buttonItemMap[button]] as Permanent;

                // Item still for sale
                if (saleState[itemType] == Sale.buyable)
                {
                    var sold = ShopItemSpawnHelper.ExecuteRuneSale(player, data!.Price, data!.itemSubType);
                    if (!sold) continue; // Jump to the next button
                    saleState[itemType] = Sale.upgradable;
                }
                // Item already bought, but still upgrades available
                else if (saleState[itemType] == Sale.upgradable &&
                         (player.State.PlayerInventory.ContainsSpecific(itemType) || allyInventory.CheckPermament(itemType)))
                {
                    if (player.State.PlayerInventory.Gold < data!.UpgradePrizes[data.Level])
                        continue; // Not enough gold
                    player.State.PlayerInventory.Gold -= data.UpgradePrizes[data.Level];
                    
                    // Grab the specific item data to upgrade
                    if (allyInventory.CheckPermament(itemType))
                    {
                        data = allyInventory.GetPermament(itemType) as Permanent;
                    }
                    else
                    {
                        data = player.State.PlayerInventory.getItemData(itemType) as Permanent;
                    }
                    
                    data!.Level += 1;
                    player.levelState[itemType] = data.Level;
                    data.Use(GameGlobals._gameTime);
                    
                    if (itemType == ItemSubType.HealthNecklace && data.Level >= 2) saleState[itemType] = Sale.sold;
                    if (itemType is ItemSubType.SpeedRing or ItemSubType.ManaBracelet or ItemSubType.IceShard) saleState[itemType] = Sale.sold;
                }
            }
        }
        _petButton.Update();
        var pet = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId) as Pet;
        if (pet!.Price != null)
        {
            _petBuyButton.Update();
        }
        if (_petBuyButton.IsClicked && pet!.Price != null && player.State.PlayerInventory.Gold > pet.Price)
        {
            player.State.PlayerInventory.Gold -= pet.Price.Value;
            pet.Price = null;
            pet._position = player._position;
            pet._isActive = true;
            
        }
        
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).saleState = saleState;
        return ShopButtonClick3.StayAtShop;
    }
}
