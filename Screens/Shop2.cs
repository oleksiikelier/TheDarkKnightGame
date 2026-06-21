using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Items;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;


namespace TheDarkKnight.Screens;
 
public enum ShopButtonClick2
{
    ResumeGame = 1,
    StayAtShop = 2,
    PreviousPage = 3,
    NextPage = 4,
}

public class Shop2
{
    
    //Organisation
    private readonly Texture2D _shopBackground;
    private readonly Button _resumeButton;
    private readonly Button _nextButton;
    private readonly Button _previousButton;
    
    //Items
    private readonly Button _holySwordButton;
    private readonly Button _firebirdButton;
    private readonly Button _healingPotionButton;
    private readonly Button _manaPotionButton;
    private readonly Button _bombButton;
    
    //Buy Buttons (will switch out textures on runtime whenever needed)
    private readonly Button _holySwordBuyButton;
    private readonly Button _firebirdBuyButton;
    private readonly Button _healingPotionBuyButton;
    private readonly Button _manaPotionBuyButton;
    private readonly Button _bombBuyButton;
    private readonly Button _healingPotionRefillButton;
    private readonly Texture2D _upgradeTexture;
    private readonly Texture2D _soldTexture;
    private readonly Texture2D _buyTexture;
    private readonly Texture2D _unavailableTexture;
    
    private const float DefaultSizeX = 0.13f;
    private const float DefaultSizeY = 0.09f;

    private readonly Texture2D _holySwordsLoreTexture;
    private readonly Texture2D _firebirdLoreTexture;
    private readonly Texture2D _healingPotionLoreTexture;
    private readonly Texture2D _manaPotionLoreTexture;
    private readonly Texture2D _bombLoreTexture;
    
    /// <summary>
    /// Initializes the shop menu, including its buttons and background texture.
    /// </summary>
    /// <param name="content">Content manager to load textures and assets.</param>
    /// <param name="screenSize">Used to resize/changes positions of UI-Elements to fit the screen.</param>
    /// <param name="graphics">graphic manager used by the button class.</param>
    public Shop2(ContentManager content, Vector2 screenSize, GraphicManager graphics)
    {
        var defaultSize = new Vector2(screenSize.X * DefaultSizeX, screenSize.Y * DefaultSizeY);
        
        //Background Texture
        _shopBackground = content.Load<Texture2D>(Paths.ShopBackground);
        
        //Loading Textures for OrganisationButtons
        var upgradeButtonTexture = content.Load<Texture2D>(Paths.ShopUpgradeButton);
        var buyButtonTexture = content.Load<Texture2D>(Paths.ShopBuyButton);
        var resumeButtonTexture = content.Load<Texture2D>(Paths.ShopResumeButton);
        var nextButtonTexture = content.Load<Texture2D>(Paths.ShopNextButton);
        var previousButtonTexture = content.Load<Texture2D>(Paths.ShopPreviousButton);
        var refillButtonTexture = content.Load<Texture2D>(Paths.ShopRefillButton);
        _upgradeTexture = content.Load<Texture2D>(Paths.ShopUpgradeButton);
        _soldTexture = content.Load<Texture2D>(Paths.ShopSoldButton);
        _buyTexture = content.Load<Texture2D>(Paths.ShopBuyButton);
        _unavailableTexture = content.Load<Texture2D>(Paths.ShopUnavailableButton);
        
        //Loading Textures for Items
        var holySwordTexture = content.Load<Texture2D>(Paths.HolySwordsTexture);
        var firebirdTexture = content.Load<Texture2D>(Paths.FirebirdTexture);
        var healingPotionTexture = content.Load<Texture2D>(Paths.HealingPotion1Texture);
        var manaPotionTexture = content.Load<Texture2D>(Paths.ManaPotion1Texture);
        var bombTexture = content.Load<Texture2D>(Paths.BombTexture);
        _holySwordsLoreTexture = content.Load<Texture2D>(Paths.HolySwordsLore);
        _firebirdLoreTexture = content.Load<Texture2D>(Paths.FirebirdLore);
        _healingPotionLoreTexture = content.Load<Texture2D>(Paths.HealingPotionLore);
        _manaPotionLoreTexture = content.Load<Texture2D>(Paths.ManaPotionLore);
        _bombLoreTexture = content.Load<Texture2D>(Paths.BombLore);

        
        var position = new Vector2(0, 0); // is irrelevant, the actual position is set in the draw calls
        
        //Initializing Buttons for Organisation
        _resumeButton = new Button(resumeButtonTexture, "resume", position, defaultSize, graphics);
        _nextButton = new Button(nextButtonTexture, "next", position, defaultSize, graphics);
        _previousButton = new Button(previousButtonTexture, "previous", position, defaultSize, graphics);
        
        //Initializing Items Buttons
        _holySwordButton = new Button(holySwordTexture, "HolySword", position, defaultSize, graphics);
        _firebirdButton = new Button(firebirdTexture, "Firebird", position, defaultSize, graphics);
        _healingPotionButton = new Button(healingPotionTexture, "Healing Potion", position, defaultSize, graphics);
        _manaPotionButton = new Button(manaPotionTexture, "Mana Potion", position, defaultSize, graphics);
        _bombButton = new Button(bombTexture, "bomb", position, defaultSize, graphics);   
        
        _holySwordBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _firebirdBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _healingPotionBuyButton = new Button(upgradeButtonTexture, "upgrade", position, defaultSize, graphics);
        _manaPotionBuyButton = new Button(upgradeButtonTexture,"upgrade", position, defaultSize, graphics);
        _bombBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _healingPotionRefillButton = new Button(refillButtonTexture, "refill", position, defaultSize, graphics);
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize, SpriteFont font)
    {
        var player = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId) as PlayerCharacter;
        var goldScore = player!.State.PlayerInventory.Gold;
        var runeScore = player!.State.PlayerInventory.Runes;
        
        spriteBatch.Begin();
        float nextLine = screenSize.Y*0.143f;

        // Calculate scaling factors to ensure the background fills the entire screen and draw the Background.
        float scaleX = screenSize.X / _shopBackground.Width;
        float scaleY = screenSize.Y / _shopBackground.Height;
        var pricePosition = new Vector2(screenSize.X * 0.2f, screenSize.Y * 0.24f);
        var itemPosition = new Vector2(screenSize.X * 0.1f, screenSize.Y * 0.26f);
        var updatePosition = new Vector2(screenSize.X * 0.8f, screenSize.Y * 0.26f);
        var updatePositionHealthPotion = new Vector2(screenSize.X * 0.75f, screenSize.Y * 0.26f + 2 * nextLine);
        var refillPosition = new Vector2(screenSize.X * 0.90f, screenSize.Y * 0.26f + 2 * nextLine);
        var descriptionPosition = new Vector2(screenSize.X * 0.4f, screenSize.Y * 0.22f);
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
        _holySwordButton, _firebirdButton, _healingPotionButton, _manaPotionButton, _bombButton
        ];

        foreach (Button itemButton in itemButtons)
        {
            itemButton.Draw(spriteBatch, itemPosition,
                new Vector2(screenSize.X * 0.1f, screenSize.Y *  0.1f));
            itemPosition.Y += nextLine;
        }
        
        // Drawing Strings
        Vector2 priceSize = font.MeasureString("XXX XXX XX"); 
        float priceScale = screenSize.X / (priceSize.X * 11f);
        
        Vector2 discription1Size = font.MeasureString("Damage X");
        float discriptionScale = screenSize.X / (discription1Size.X * 11f);
        
        spriteBatch.DrawString(font, $"{goldScore}", goldPosition, Color.Gold,0f, Vector2.Zero, screenSize.X * 0.001f, SpriteEffects.None, 0f);
        
        spriteBatch.DrawString(font,
            $"Arcane Rune   {runeScore.GetValueOrDefault(ItemSubType.ArcaneRune, 0)}" +
            $"\nFrost Rune    {runeScore.GetValueOrDefault(ItemSubType.FrostRune, 0)}" +
            $"\nSpirit Rune   {runeScore.GetValueOrDefault(ItemSubType.SpiritRune, 0)}" +
            $"\nVitality Rune {runeScore.GetValueOrDefault(ItemSubType.VitalityRune, 0)}" +
            $"\nWind Rune     {runeScore.GetValueOrDefault(ItemSubType.WindRune, 0)}", 
            runePosition, Color.Gold,0f, Vector2.Zero, screenSize.X * 0.0005f, SpriteEffects.None, 0f);
        
        // Draw Prices and buy/upgrade buttons
        Dictionary<ItemSubType, Button> itemButtonMap = new()
        {
            { ItemSubType.HolySwords, _holySwordBuyButton },
            { ItemSubType.Firebird, _firebirdBuyButton },
            { ItemSubType.HealingPotion1, _healingPotionBuyButton },
            { ItemSubType.ManaPotion1, _manaPotionBuyButton },
            { ItemSubType.Bomb, _bombBuyButton },
        };
        
        var saleState = 
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).saleState;
        var allyInventory = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory;
        var size = new Vector2(screenSize.X * 0.14f, screenSize.Y * 0.1f);
        
        foreach (var itemType in itemButtonMap.Keys)
        {
            var price = "sold out!";
            var texture = _soldTexture;
            switch (itemType)
            {
                case ItemSubType.Firebird or ItemSubType.HolySwords:
                {
                    var data = GameGlobals._itemManager._items[itemType] as Scroll;
                    if (saleState[itemType] == Sale.buyable)
                    {
                        price = $"{data!.Prize} Gold";
                        texture = _buyTexture;
                    }
                    break;
                }
                case ItemSubType.HealingPotion1 or ItemSubType.ManaPotion1:
                {
                    var data = GameGlobals._itemManager._items[itemType] as Potion;
                    if (saleState[itemType] == Sale.upgradable)
                    {
                        price = $"{data!.Prize} Gold";

                        if (player.State.PlayerInventory.ContainsSpecific(itemType) ||
                            allyInventory.ContainsItem(itemType))
                        {
                            texture = _upgradeTexture;
                        }
                        else
                        {
                            texture = _unavailableTexture;
                        }
                    }
                    if (itemType == ItemSubType.HealingPotion1) price += $"\nRefill: 2 Gold";
                    break;
                }
                case ItemSubType.Bomb:
                {
                    var data = GameGlobals._itemManager._items[itemType] as Bomb;
                    price = $"{data!.Price} Gold";
                    texture = _buyTexture;
                    break;
                }
            }
            spriteBatch.DrawString(font, price, pricePosition, Color.White,  0f, Vector2.Zero, priceScale, SpriteEffects.None, 0f);
            pricePosition.Y += nextLine;
            
            var buyButton = itemButtonMap[itemType];
            buyButton.Texture = texture;
            if (buyButton.Texture == _soldTexture || buyButton.Texture == _unavailableTexture) buyButton.SetInactive();
            else buyButton.SetActive(); 
            if (buyButton != _healingPotionBuyButton)
            {
                buyButton.Draw(spriteBatch, updatePosition, size);
            }
            else
            {
                buyButton.Draw(spriteBatch, updatePositionHealthPotion, size);
                _healingPotionRefillButton.Draw(spriteBatch, refillPosition, size);
            }
            updatePosition.Y += nextLine;
        }
        
        spriteBatch.DrawString(font, "Damage: high\nmelee spell", descriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        descriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Damage: high\nmelee spell", descriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        descriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Heals the Player/Ally", descriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        descriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Restores mana of the Ally", descriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        descriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Highly explosive", descriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        descriptionPosition.Y += nextLine;
        
        if (_holySwordButton.IsHovering)
        {
            spriteBatch.Draw(
                _holySwordsLoreTexture,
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
        if (_firebirdButton.IsHovering)
        {
            spriteBatch.Draw(
                _firebirdLoreTexture,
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
        
        if (_healingPotionButton.IsHovering)
        {
            spriteBatch.Draw(
                _healingPotionLoreTexture,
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
        
        if (_manaPotionButton.IsHovering)
        {
            spriteBatch.Draw(
                _manaPotionLoreTexture,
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
        
        if (_bombButton.IsHovering)
        {
            spriteBatch.Draw(
                _bombLoreTexture,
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
    
    public ShopButtonClick2 Update(PlayerCharacter player)
    {
        _resumeButton.Update();
        _nextButton.Update();
        _previousButton.Update();

        if (_nextButton.IsClicked) return ShopButtonClick2.NextPage;
        if (_previousButton.IsClicked) return ShopButtonClick2.PreviousPage;
        if (_resumeButton.IsClicked) return ShopButtonClick2.ResumeGame;
        
        _healingPotionRefillButton.Update();

        var saleState = player.saleState;
        var allyInventory = 
            ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory;
        
        if (_healingPotionRefillButton.IsClicked)
        {
            // Find out if the Tier2 Healing Potion has been sold or not
            var data = GameGlobals._itemManager._items[ItemSubType.HealingPotion2] as Potion;
            // switch to the Tier1 Healing Potion if the Tier2 Healing Potion has not been sold yet
            if (saleState[ItemSubType.HealingPotion1] == Sale.upgradable)
            {
                data = GameGlobals._itemManager._items[ItemSubType.HealingPotion1] as Potion;
            }
            
            if (player.State.PlayerInventory.Gold >= 2 && data!.used > 0)
            {
                player.State.PlayerInventory.Gold -= 2;
                data.Refill();
            }
        }
        
        // Update only to allow hovering, sale logic is no longer applied to them
        _holySwordButton.Update();
        _firebirdButton.Update();
        _healingPotionButton.Update();
        _manaPotionButton.Update();
        _bombButton.Update();
        
        // I no longer accept the item buttons, accepting them would need additional logic to avoid bugs
        // Logic is already complex enough.
        Dictionary<Button, ItemSubType> buttonItemMap = new()
        {
            { _holySwordBuyButton, ItemSubType.HolySwords },
            { _firebirdBuyButton, ItemSubType.Firebird },
            { _healingPotionBuyButton, ItemSubType.HealingPotion1 },
            { _manaPotionBuyButton, ItemSubType.ManaPotion1 },
            { _bombBuyButton, ItemSubType.Bomb}
        };
        
        foreach (var buyButton in buttonItemMap.Keys)
        {
            var itemType = buttonItemMap[buyButton];
            
            if (saleState[itemType] == Sale.sold) continue; // button inactive
            
            buyButton.Update();
            if (!buyButton.IsClicked) continue; // Jump to the next button
            
            switch (itemType)
            {
                case ItemSubType.Firebird or ItemSubType.HolySwords:
                {
                    var data = GameGlobals._itemManager._items[itemType] as Scroll;

                    if (saleState[itemType] == Sale.sold) continue; // Jump to the next button
                    var sold = ShopItemSpawnHelper.ExecuteSale(player, data!.Prize!.Value, itemType);
                    if (sold)
                    {
                        saleState[itemType] = Sale.sold;
                    }
                    break;
                }
                case ItemSubType.HealingPotion1 or ItemSubType.ManaPotion1:
                {
                    var data = GameGlobals._itemManager._items[itemType] as Potion;
                    
                    // Only do upgrade if the item is upgradable and the item is either in the player or ally inventory
                    if (saleState[itemType] == Sale.upgradable && (player.State.PlayerInventory.ContainsSpecific(itemType) ||
                                                             allyInventory.ContainsItem(itemType)))
                    {
                        var sold = data!.Upgrade();
                    
                        if (sold)
                        {
                            saleState[itemType] = Sale.sold;
                        }
                        break;
                    }
                    else
                    {
                        continue;
                    }
                }
                case ItemSubType.Bomb:
                {
                    var data = GameGlobals._itemManager._items[itemType] as Bomb;
                    ShopItemSpawnHelper.ExecuteSale(player, data!.Price, itemType);
                    break;
                }
            }
        }
        
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).saleState = saleState;
        
        // If no button is clicked, remain in the shop
        return ShopButtonClick2.StayAtShop;
    }
}
