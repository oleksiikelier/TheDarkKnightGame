using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Items;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Screens;

public enum ShopButtonClick
{
    ResumeGame,
    StayAtShop,
    PreviousPage,
    NextPage,
}

public class Shop
{
    //Organisation
    private readonly Texture2D _shopBackground;
    private readonly Button _resumeButton;
    private readonly Button _nextButton;
    private readonly Button _previousButton;
    
    //Items
    private readonly Button _knightSwordButton;
    private readonly Button _battleAxeButton;
    private readonly Button _wyvernSlayerButton;
    private readonly Button _flailButton;
    private readonly Button _daggerButton;
    
    //Buy Buttons (will switch out textures on runtime whenever needed)
    private readonly Button _knightSwordBuyButton;
    private readonly Button _battleAxeBuyButton;
    private readonly Button _wyvernSlayerBuyButton;
    private readonly Button _flailBuyButton;
    private readonly Button _daggerBuyButton;
    
    private const float DefaultSizeX = 0.13f;
    private const float DefaultSizeY = 0.09f;
    
    private readonly Texture2D _knightSwordLoreTexture;
    private readonly Texture2D _battleAxeLoreTexture;
    private readonly Texture2D _flailLoreTexture;
    private readonly Texture2D _wyvernSlayerLoreTexture;
    private readonly Texture2D _daggerLoreTexture;
    private readonly Texture2D _upgradeTexture;
    private readonly Texture2D _soldTexture;
    private readonly Texture2D _buyTexture;
    private readonly Texture2D _unavailableTexture;
    
    /// <summary>
    /// Initializes the Shop, including its buttons and background texture.
    /// </summary>
    /// <param name="content">Content manager to load textures and assets.</param>
    /// <param name="screenSize">Used to resize/changes positions of UI-Elements to fit the screen.</param>
    /// <param name="graphics">graphic manager used by the button class.</param>
    public Shop(ContentManager content, Vector2 screenSize, GraphicManager graphics)
    {
        var  defaultSize = new Vector2(screenSize.X * DefaultSizeX, screenSize.Y * DefaultSizeY);
        _shopBackground = content.Load<Texture2D>(Paths.ShopBackground);
        
        //Loading Textures for OrganisationButtons
        var upgradeButtonTexture = content.Load<Texture2D>(Paths.ShopUpgradeButton);
        var buyButtonTexture = content.Load<Texture2D>(Paths.ShopBuyButton);
        var resumeButtonTexture = content.Load<Texture2D>(Paths.ShopResumeButton);
        var nextButtonTexture = content.Load<Texture2D>(Paths.ShopNextButton);
        var previousButtonTexture = content.Load<Texture2D>(Paths.ShopPreviousButton);
        _upgradeTexture = content.Load<Texture2D>(Paths.ShopUpgradeButton);
        _soldTexture = content.Load<Texture2D>(Paths.ShopSoldButton);
        _buyTexture = content.Load<Texture2D>(Paths.ShopBuyButton);
        _unavailableTexture = content.Load<Texture2D>(Paths.ShopUnavailableButton);

        //Loading Textures for Items
        Texture2D knightTexture = content.Load<Texture2D>(Paths.KnightSwordsTexture);
        Texture2D battleAxeTexture = content.Load<Texture2D>(Paths.BattleAxeTexture);
        Texture2D wyvernSlayerTexture = content.Load<Texture2D>(Paths.WyvernSlayerTexture);
        Texture2D flailTexture = content.Load<Texture2D>(Paths.FlailTexture);
        Texture2D daggerTexture = content.Load<Texture2D>(Paths.DaggerTexture);
        _knightSwordLoreTexture = content.Load<Texture2D>(Paths.KnightSwordLore);
        _battleAxeLoreTexture = content.Load<Texture2D>(Paths.BattleAxeLore);
        _wyvernSlayerLoreTexture = content.Load<Texture2D>(Paths.WyvernSlayerLore);
        _flailLoreTexture = content.Load<Texture2D>(Paths.FlailLore);
        _daggerLoreTexture = content.Load<Texture2D>(Paths.DaggerLore);
        
        var position = new Vector2(0, 0); // is irrelevant, the actual position is set in the draw calls
        
        //Initializing Buttons for Organisation
        _resumeButton = new Button(resumeButtonTexture, "resume", position, defaultSize, graphics);
        _nextButton = new Button(nextButtonTexture, "next", position, defaultSize, graphics);
        _previousButton = new Button(previousButtonTexture, "previous", position, defaultSize, graphics);
        
        //Initializing Items Buttons
        _knightSwordButton = new Button(knightTexture, "KnightSword", position, defaultSize, graphics);
        _battleAxeButton = new Button(battleAxeTexture, "Battleaxe", position, defaultSize, graphics);
        _wyvernSlayerButton = new Button(wyvernSlayerTexture, "Wyvernslayer", position, defaultSize, graphics);
        _flailButton = new Button(flailTexture, "Flail", position, defaultSize, graphics);
        _daggerButton = new Button(daggerTexture, "Dagger", position, defaultSize, graphics);   
        
        // Initializing buy buttons
        _knightSwordBuyButton = new Button(upgradeButtonTexture, "upgrade", position, defaultSize, graphics);
        _battleAxeBuyButton = new Button(upgradeButtonTexture, "upgrade", position, defaultSize, graphics);
        _wyvernSlayerBuyButton = new Button(buyButtonTexture, "buy", position, defaultSize, graphics);
        _flailBuyButton = new Button(upgradeButtonTexture, "upgrade", position, defaultSize, graphics);
        _daggerBuyButton = new Button(upgradeButtonTexture, "upgrade", position, defaultSize, graphics);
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
        var discriptionPosition = new Vector2(screenSize.X * 0.4f, screenSize.Y * 0.22f);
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
            _knightSwordButton, _battleAxeButton, _wyvernSlayerButton, _flailButton, _daggerButton
        ];

        foreach (var itemButton in itemButtons)
        {
            itemButton.Draw(spriteBatch, itemPosition,
                new Vector2(screenSize.X * 0.1f, screenSize.Y *  0.1f));
            itemPosition.Y += nextLine;
        }
        
        // Drawing Strings
        
        Vector2 priceSize = font.MeasureString("X Gold"); 
        float priceScale = screenSize.X / (priceSize.X * 11f);
        
        Vector2 discription1Size = font.MeasureString("Damage X");
        float discriptionScale = screenSize.X / (discription1Size.X * 11f);
        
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
        
        // Draw Prices and buy/upgrade buttons
        Dictionary<ItemSubType, Button> itemButtonMap = new()
        {
            { ItemSubType.KnightSword, _knightSwordBuyButton },
            { ItemSubType.BattleAxe, _battleAxeBuyButton },
            { ItemSubType.WyvernSlayer, _wyvernSlayerBuyButton },
            { ItemSubType.Flail, _flailBuyButton },
            { ItemSubType.Dagger, _daggerBuyButton },
        };
        
        var saleState = 
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).saleState;
        
        foreach (var itemType in itemButtonMap.Keys)
        {
            var price = "Sold out!";
            var texture = _soldTexture;
            var data = GameGlobals._itemManager._items[itemType] as Swords;
            // item was not bought and is buyable
            if (saleState[itemType] == Sale.buyable)
            {
                price = $"{data!.BuyPrize} Gold";
                texture = _buyTexture;
            }
            // item was bought, and there is at least one upgrade left
            else if (saleState[itemType] == Sale.upgradable)
            {
                price = $"{data!.UpgradePrizes[player.levelState[itemType]]} Gold";
                
                // Only upgradeable if in inventory
                if (player.State.PlayerInventory.ContainsSpecific(itemType) ||
                    player.State.PlayerInventory.currentSword.itemSubType == itemType)
                {
                    texture = _upgradeTexture;
                }
                else
                {
                    texture = _unavailableTexture;
                }
            }
            spriteBatch.DrawString(font, $"{price}", pricePosition, Color.White, 0f, Vector2.Zero, priceScale, SpriteEffects.None, 0f);
            pricePosition.Y += nextLine;
            
            var buyButton = itemButtonMap[itemType];
            
            buyButton.Texture = texture;
            if (buyButton.Texture == _soldTexture || buyButton.Texture == _unavailableTexture) buyButton.SetInactive();
            else buyButton.SetActive(); 
            buyButton.Draw(spriteBatch, updatePosition,
                new Vector2(screenSize.X * 0.15f, screenSize.Y * 0.1f));
            updatePosition.Y += nextLine;
        }
        
        // Draw descriptions
        spriteBatch.DrawString(font, "Damage: Low\nAttackspeed: Medium", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Damage: Medium \nAttackspeed: Slow", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Damage: High\nAttackspeed: Slow", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Damage: Medium\nAttackspeed: Medium", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        spriteBatch.DrawString(font, "Damage: Low\nAttackspeed: High", discriptionPosition, Color.White, 0f, Vector2.Zero, discriptionScale, SpriteEffects.None, 0f);
        discriptionPosition.Y += nextLine;
        
        // Drawing Hovering Windows
        
        if (_knightSwordButton.IsHovering)
        {
            spriteBatch.Draw(
                _knightSwordLoreTexture,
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
        if (_battleAxeButton.IsHovering)
        {
            spriteBatch.Draw(
                _battleAxeLoreTexture,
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
        
        if (_wyvernSlayerButton.IsHovering)
        {
            spriteBatch.Draw(
                _wyvernSlayerLoreTexture,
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
        
        if (_flailButton.IsHovering)
        {
            spriteBatch.Draw(
                _flailLoreTexture,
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
        
        if (_daggerButton.IsHovering)
        {
            spriteBatch.Draw(
                _daggerLoreTexture,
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

    public ShopButtonClick Update()
    {
        _resumeButton.Update();
        _nextButton.Update();
        _previousButton.Update();

        if (_nextButton.IsClicked) return ShopButtonClick.NextPage;
        if (_previousButton.IsClicked) return ShopButtonClick.PreviousPage;
        if (_resumeButton.IsClicked) return ShopButtonClick.ResumeGame;
        
        var player =
            (PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId);
        var saleState = player.saleState;
        
        // Update only to allow hovering, sale logic is no longer applied to them
        _knightSwordButton.Update();
        _battleAxeButton.Update();
        _wyvernSlayerButton.Update();
        _flailButton.Update();
        _daggerButton.Update();
        
        // I no longer accept the item buttons, accepting them would need additional logic to avoid bugs
        // Logic is already complex enough.
        Dictionary<Button, ItemSubType> buttonItemMap = new()
        {
            { _knightSwordBuyButton, ItemSubType.KnightSword },
            { _battleAxeBuyButton, ItemSubType.BattleAxe },
            { _wyvernSlayerBuyButton, ItemSubType.WyvernSlayer },
            { _flailBuyButton, ItemSubType.Flail },
            { _daggerBuyButton, ItemSubType.Dagger }
        };
        
        foreach (var button in buttonItemMap.Keys)
        {
            var itemType = buttonItemMap[button];
            
            if (saleState[itemType] == Sale.sold || button.Texture == _unavailableTexture) continue; // button inactive
            
            button.Update();
            if (!button.IsClicked) continue; // Jump to the next button
            
            var data = GameGlobals._itemManager._items[itemType] as Swords;

            // item was not bought and is buyable
            if (saleState[itemType] == Sale.buyable)
            {
                var sold = ShopItemSpawnHelper.ExecuteSale(player, data!.BuyPrize!.Value, itemType);
                if (!sold) continue; // Jump to the next button
                saleState[itemType] = Sale.upgradable;
            }
            // item was bought, and there is at least one upgrade left and the player has the item in his inventory
            else if (saleState[itemType] == Sale.upgradable &&
                     (player.State.PlayerInventory.ContainsSpecific(itemType) || player.State.PlayerInventory.currentSword.itemSubType == itemType))
            {
                // Grab the specific item data to upgrade
                data = player.State.PlayerInventory.getItemData(itemType) as Swords;
                data!.Upgrade();
                player.levelState[itemType] = data.Level;
                if (data.Level >= data.UpgradePrizes.Count)
                {
                    saleState[itemType] = Sale.sold;
                }
            }
        }
        
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).saleState = saleState;
        return ShopButtonClick.StayAtShop;
    }
}
