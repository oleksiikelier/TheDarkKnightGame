using System;
using System.Text.Json.Serialization;
using TheDarkKnight.Managers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using Action = TheDarkKnight.Managers.Action;

namespace TheDarkKnight.Screens;

public class Hud
{
    // Buffer to the screen edge
    private const int RowBufferDivisor = 10;
    private const int ColumnBufferDivisor = 30;
    
    // HUD ELEMENTS
    // PLAYER AND ALLY SPRITES
    [JsonInclude]
    private Rectangle _playerSprite;
    private const int PlayerSpriteXDivisor = 25;
    private const int PlayerSpriteYDivisor = 20;
    
    [JsonInclude]
    private Rectangle _allySprite;
    private const int AllySpriteXDivisor = 25;
    private const int AllySpriteYDivisor = 20;
    
    // HEALTH AND MANA
    private const int HealthXDivisor = 5;
    private const int HealthYDivisor = 25;
    
    [JsonInclude]
    private Rectangle _playerHealth;
    [JsonInclude]
    private float _playerHeartsMaximum;
    
    [JsonInclude]
    private Rectangle _allyHealth;
    [JsonInclude]
    private float _allyHeartsMaximum;
    
    [JsonInclude]
    private Rectangle _heart;
    [JsonInclude]
    private int _amountOfHeartsMaximum;
    
    [JsonInclude]
    private Rectangle _allyMana;
    private const int AllyManaXDivisor = 7;
    private const int AllyManaYDivisor = 40;
    
    
    // GOLD COUNTER
    [JsonInclude]
    private Rectangle _goldIcon;
    private const int GoldIconXDivisor = 20;
    private const int GoldIconYDivisor = 20;
    
    [JsonInclude]
    private Rectangle _goldCounter;
    private const int GoldCounterXDivisor = 30;
    
    // INVENTORY BAR
    [JsonInclude]
    private Rectangle _inventoryBar;
    private const int InventoryBarXDivisor = 5;
    private const int InventoryBarYDivisor = 15;
    
    // DARK KNIGHT FINAL ROOM
    [JsonInclude]
    private Rectangle _darkKnightHearts;
    private const int DarkKnightHeartsXDivisor = 5;
    private const int DarkKnightHeartsYDivisor = 15;

    [JsonInclude] private Rectangle _darkKnightEnergy;
    [JsonInclude] private Rectangle _darkKnightShowdown;
    
    
    // TEXTURES
    private readonly Texture2D _heartsTexture;
    private readonly Texture2D _goldTexture;
    private readonly Texture2D _allyTexture;
    private readonly Texture2D _playerTexture;
    private readonly Texture2D _manaTexture;
    private readonly Texture2D _manaBackgroundTexture;
    private readonly Texture2D _spriteBackgroundTexture;
    private readonly Texture2D _healthBackgroundTexture;
    private readonly Texture2D _inventorySlotsTexture;
    private readonly Texture2D _inventoryBarTexture;
    private readonly Texture2D _goldCounterBackground;
    private readonly Texture2D _inventoryHighlight;
    
    // HUD LOGIC
    [JsonInclude]
    private float _currentPlayerHearts;
    
    [JsonInclude]
    private float _currentAllyHearts;
    
    [JsonInclude]
    private float _currentPlayerShield;
    
    [JsonInclude]
    private float _currentAllyShield;

    [JsonInclude] private float _maxAllyMana;
    [JsonInclude] private float _currentAllyMana;

    [JsonInclude]
    private float _currentGold;

    [JsonInclude]
    private float _scale;
    
    
    /// <summary>
    /// Loads all the necessary content for the HUD and sets the graphicDeviceManager.
    /// </summary>
    /// <param name="graphicsDeviceManager"></param>
    /// <param name="content"></param>
    public Hud()
    {
        
        // loading textures
        GameGlobals._contentManager.Load<Texture2D>(Paths.TextfieldBackground);
        _heartsTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudHealthTexture);
        _playerTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudPlayerTexture);
        _allyTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudAllyTexture);
        _manaTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudManaTexture);
        _manaBackgroundTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudManaBackground);
        _spriteBackgroundTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudSpriteBackground);
        _healthBackgroundTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudHealthBackground);
        _inventorySlotsTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudInventorySlot);
        _inventoryBarTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudInventoryBar);
        _goldTexture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudGoldCoin);
        _goldCounterBackground = GameGlobals._contentManager.Load<Texture2D>(Paths.HudGoldBackground);
        _inventoryHighlight = GameGlobals._contentManager.Load<Texture2D>(Paths.HudHighlight);
    }
    
    
    /// <summary>
    /// Positions something, which is directly placed on one edge of the screen, somewhere a little away from the edge.
    /// Does make things look more similar and matched, when every distance is the same.
    /// Uses Constants form the Hud class.
    /// </summary>
    /// <param name="rect"></param>
    /// <param name="graphics"></param>
    /// <returns></returns>
    public static Rectangle Settle(Rectangle rect, GraphicsDeviceManager graphics)
    {
        // looking for Column correction
        if (rect.X == 0)
        {
            rect.X += graphics.PreferredBackBufferWidth / ColumnBufferDivisor;
        }
        else if (rect.X == graphics.PreferredBackBufferWidth - rect.Width)
        {
            rect.X -= graphics.PreferredBackBufferWidth / ColumnBufferDivisor;
        }

        // looking for Row correction
        if (rect.Y == 0)
        {
            rect.Y += graphics.PreferredBackBufferHeight / RowBufferDivisor;
        }
        else if (rect.Y == graphics.PreferredBackBufferHeight - rect.Height)
        {
            rect.Y -= graphics.PreferredBackBufferHeight / RowBufferDivisor;
        }

        return rect;
    }
    
    /// <summary>
    /// Positions self in position, you want related to another rectangle.
    /// distance creates a gap in between the two rectangles.
    /// </summary>
    /// <param name="self"></param>
    /// <param name="positioning"></param>
    /// <param name="relation"></param>
    /// <param name="distance"></param>
    /// <param name="graphics"></param>
    /// <returns></returns>
    public static Rectangle Positioning(Rectangle self,HudPosition positioning ,Rectangle relation, int distance, GraphicsDeviceManager graphics)
    {
        relation = Settle(relation, graphics);
        var distanceX = 0;
        var distanceY = 0;
        if (distance != 0)
        {
            distanceX = graphics.PreferredBackBufferWidth / distance;
            distanceY = graphics.PreferredBackBufferHeight / distance;
        }

        switch (positioning)
        {
            case HudPosition.LeftOf:
                self.Y = relation.Y;
                self.X = relation.X - self.Width - distanceX;
                break;
            case HudPosition.RightOf:
                self.Y = relation.Y;
                self.X = relation.X + relation.Width + distanceX;
                break;
            case HudPosition.AboveOf:
                self.X = relation.X;
                self.Y = relation.Y - self.Height - distanceY;
                break;
            case HudPosition.BelowOf:
                self.X = relation.X;
                self.Y = relation.Y + relation.Height + distanceY;
                break;
        }

        return self;
    }
    
    /// <summary>
    /// Initialises all the sizes of the Hud Textures and their position.
    /// Needs to be called in Update in case of resolution change.
    /// </summary>
    public void Initialize()
    {
        if (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId) is not null) {
            _playerHeartsMaximum = ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.Health._maxHealth;
            _allyHeartsMaximum = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State.Health._maxHealth;
            _maxAllyMana = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                .MaxMana();
            _currentAllyMana = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
                .CurrentMana();
        } else {
            Console.WriteLine("PlayerObject is Null! (Hud.cs Initialize)");
            _playerHeartsMaximum = 10;
            _allyHeartsMaximum = 10;
        }
        
        // position of Sprites
        // player
        _playerSprite = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / PlayerSpriteXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / PlayerSpriteYDivisor);
        _playerSprite = Settle(_playerSprite, GameGlobals._graphics);
        
        // ally
        _allySprite = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / AllySpriteXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / AllySpriteYDivisor);
        _allySprite = Positioning(_allySprite, HudPosition.BelowOf, _playerSprite, 40, GameGlobals._graphics);
        
        // position of bars
        // player
        _playerHealth = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / HealthXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / HealthYDivisor);
        _playerHealth = Positioning(_playerHealth, HudPosition.RightOf, _playerSprite, 0, GameGlobals._graphics);
        
        // ally
        _allyHealth = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / HealthXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / HealthYDivisor);
        _allyHealth = Positioning(_allyHealth, HudPosition.RightOf, _allySprite, 0, GameGlobals._graphics);
        
        _allyMana = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / AllyManaXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / AllyManaYDivisor);
        _allyMana = Positioning(_allyMana, HudPosition.BelowOf, _allyHealth, 0, GameGlobals._graphics);
        
        // position of counter
        _goldIcon = new Rectangle(GameGlobals._graphics.PreferredBackBufferWidth, 0,
            GameGlobals._graphics.PreferredBackBufferWidth / GoldIconXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / GoldIconYDivisor);
        _goldIcon.X -= _goldIcon.Width;
        _goldIcon = Settle(_goldIcon, GameGlobals._graphics);
        _goldCounter = new Rectangle(0, 0,
            GameGlobals._graphics.PreferredBackBufferWidth / GoldCounterXDivisor, GameGlobals._graphics.PreferredBackBufferHeight / GoldIconYDivisor);
        _goldCounter = Positioning(_goldCounter, HudPosition.LeftOf,_goldIcon, 0, GameGlobals._graphics);
        
        // position of inventory bar
        _inventoryBar = new Rectangle(GameGlobals._graphics.PreferredBackBufferWidth / 2, GameGlobals._graphics.PreferredBackBufferHeight,
            GameGlobals._graphics.PreferredBackBufferWidth / InventoryBarXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / InventoryBarYDivisor);
        _inventoryBar.X -= _inventoryBar.Width / 2;
        _inventoryBar.Y -= _inventoryBar.Height;
        _inventoryBar = Settle(_inventoryBar, GameGlobals._graphics);
        
        // position of dark knight hearts
        _darkKnightHearts = new Rectangle(GameGlobals._graphics.PreferredBackBufferWidth / 2,
            0,
            GameGlobals._graphics.PreferredBackBufferWidth / DarkKnightHeartsXDivisor, 
            GameGlobals._graphics.PreferredBackBufferHeight / DarkKnightHeartsYDivisor);
        _darkKnightHearts.Y += _darkKnightHearts.Height;
        _darkKnightHearts.X -= _darkKnightHearts.Width / 2;
        _darkKnightHearts = Settle(_darkKnightHearts, GameGlobals._graphics);
        
        // dark knight hearts strings
        _darkKnightEnergy = new Rectangle(0,0, _darkKnightHearts.Width, _darkKnightHearts.Height);
        _darkKnightEnergy = Positioning(_darkKnightEnergy, HudPosition.BelowOf, _darkKnightHearts, 0, GameGlobals._graphics);
        
        _darkKnightShowdown = new Rectangle(0,0, _darkKnightHearts.Width, _darkKnightHearts.Height);
        _darkKnightShowdown = Positioning(_darkKnightShowdown, HudPosition.BelowOf, _darkKnightEnergy, 0, GameGlobals._graphics);
    }
    
    /// <summary>
    /// Draws everything related to the HUD.
    /// scale is used to represent the Font the same all the time.
    /// </summary>
    /// <param name="spriteBatch"></param>
    /// <param name="scale"></param>
    public void Draw(SpriteBatch spriteBatch, float scale)
    {
        _scale = scale;
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        
        // FPS
        GameGlobals._fpsManager.DrawFps(spriteBatch, GameGlobals._spriteFont, new Vector2(64, 300), Color.Red);
        
        // SPRITES
        DrawInBackground(spriteBatch, _playerSprite, 1.5f, _spriteBackgroundTexture);
        DrawInBackground(spriteBatch, _allySprite, 1.5f, _spriteBackgroundTexture);
        spriteBatch.Draw(_playerTexture, _playerSprite, new Rectangle(32, 16, 64, 64), Color.White);
        spriteBatch.Draw(_allyTexture, _allySprite, new Rectangle(64, 32, 64, 64), Color.White);
        
        
        // HEALTH
        DrawInBackground(spriteBatch, _playerHealth, 1f, _healthBackgroundTexture);
        DrawInBackground(spriteBatch, _allyHealth, 1f, _healthBackgroundTexture);
        DrawInBackground(spriteBatch, _playerHealth, 1.1f, _manaBackgroundTexture);
        DrawInBackground(spriteBatch, _allyHealth, 1.1f, _manaBackgroundTexture);
        Hearts("Player", spriteBatch);
        Hearts("Ally", spriteBatch);
        
        // MANA
        DrawInBackground(spriteBatch, _allyMana, 1f, _healthBackgroundTexture);
        Mana(spriteBatch);
        DrawInBackground(spriteBatch, _allyMana,1.2f, _manaBackgroundTexture);
        
        // DARK KNIGHT
        if (GameGlobals.roomManager.AreWeInFinalRoom())
        {
            DarkKnightHearts(spriteBatch);
            DarkKnightStrings(spriteBatch);
        }

        // COUNTER
        Gold(spriteBatch);
        
        // INVENTORY
        if (GameGlobals._backpack.State == BackPackState.Close)
        {
            DrawInBackground(spriteBatch, _inventoryBar, 1.3f, _inventoryBarTexture);
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                .PlayerInventory.DrawInventory(spriteBatch, _inventoryBar, _inventorySlotsTexture, _inventoryHighlight);
        }

        spriteBatch.End();
    }


    /// <summary>
    /// Update checks for resolution change and gets all the stats needed to display.
    /// </summary>
    public void Update()
    {
        if (GameGlobals._inputManager.GetAction() == Action.ScreenChange)
        {
            Initialize();
            Console.WriteLine("Resized");
        }
        
        _maxAllyMana = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
            .MaxMana();
        _currentAllyMana = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId))
            .CurrentMana();
        _playerHeartsMaximum = ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.Health._maxHealth;
        _currentGold = ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).
            State.PlayerInventory.Gold;
        _currentAllyHearts = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State.Health._health;
        _currentPlayerHearts = ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.Health._health;
        _currentAllyShield = 0f;
        _currentPlayerShield = 0f;
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).
            State.PlayerInventory.Update(gameTime: GameGlobals._gameTime);
    }

    private void Hearts(string typeOfCharacter, SpriteBatch spriteBatch)
    {
        Rectangle rect = default;
        Rectangle sourceFullHeart = default;
        Rectangle sourceHalfHeart = default;
        float currentHealth = default;
        float maximumHealth = default;
        var postPone = false;
        if (typeOfCharacter == "Player")
        {
            rect = _playerHealth;
            if (_currentPlayerShield == 0)
            {
                currentHealth = _currentPlayerHearts;
                maximumHealth = _playerHeartsMaximum;
                sourceFullHeart = new Rectangle(0, 16 * 3, 16, 16);
                sourceHalfHeart = new Rectangle(0, 16 * 4, 16, 16);
            }
            else
            {
                currentHealth = (int)_currentPlayerShield;
                if (_currentPlayerShield % 1 != 0)
                {
                    postPone = true;
                } 
                maximumHealth = (int)_currentPlayerShield;
                sourceFullHeart = new Rectangle(0, 16 * 13, 16, 16);
                sourceHalfHeart = new Rectangle(0, 16 * 14, 16, 16);
            }
        }
        else if (typeOfCharacter == "Ally")
        {
            rect = _allyHealth;
            if (_currentAllyShield == 0)
            {
                currentHealth = _currentAllyHearts;
                maximumHealth = _allyHeartsMaximum;
                sourceFullHeart = new Rectangle(0, 16 * 3, 16, 16);
                sourceHalfHeart = new Rectangle(0, 16 * 4, 16, 16);
            }
            else
            {
                currentHealth = (int)_currentAllyShield;
                maximumHealth = (int)_currentAllyShield;
                if (_currentAllyShield % 1 != 0)
                {
                    postPone = true;
                }
                sourceFullHeart = new Rectangle(0, 16 * 13, 16, 16);
                sourceHalfHeart = new Rectangle(0, 16 * 14, 16, 16);
            }
        }
        else
        {
            throw new ArgumentException("Invalid character type: " + typeOfCharacter);
        }
        
        
        // calculate size of a Heart 
        _amountOfHeartsMaximum = Math.Max((int)_playerHeartsMaximum, (int)_allyHeartsMaximum);
        var size = Math.Min(
            (GameGlobals._graphics.PreferredBackBufferWidth / (HealthXDivisor * _amountOfHeartsMaximum))
            , (GameGlobals._graphics.PreferredBackBufferHeight / HealthYDivisor));
        _heart = new Rectangle(rect.X + rect.Height / 2 - size / 2, rect.Y + rect.Height / 2 - size / 2, size, size);
   
        
        
        var sourceEmptyHeart = new Rectangle(16 * 2, 16 * 4, 16, 16);
        for (int i = 0; i < maximumHealth; i++)
        {
            Rectangle source = default;
            if (currentHealth % 1 != 0 && i == (int)(currentHealth - currentHealth % 1))
            {
                source = sourceHalfHeart;
            }
            else if (i < currentHealth)
            {
                source = sourceFullHeart;
            }
            else
            {
                source = sourceEmptyHeart;
            }
            spriteBatch.Draw(_heartsTexture, _heart, source, Color.White);
            _heart.X += _heart.Width;
            
        }

        if (postPone)
        {
            spriteBatch.Draw(_heartsTexture, _heart, sourceHalfHeart, Color.White);   
        }
        
    }

    private void Gold(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_goldTexture, _goldIcon, Color.White);
        var size = GameGlobals._spriteFont.MeasureString($"{_currentGold}");
        var midX = _goldCounter.X + _goldCounter.Width / 2;
        var midY = _goldCounter.Y + _goldCounter.Height / 2;
        DrawInBackground(spriteBatch, _goldCounter, 0.7f, _goldCounterBackground);
        // Zeichne den Goldbetrag mit dem richtigen Font
        spriteBatch.DrawString(GameGlobals._spriteFont, $"{_currentGold}", new Vector2(midX - (size.X * _scale) / 2,
            midY - (size.Y * _scale) / 2), Color.Gold, 0, Vector2.Zero, _scale, SpriteEffects.None, 0);
    }

    private void DarkKnightStrings(SpriteBatch spriteBatch)
    {
        var sizeEnergy = GameGlobals._pixelFont.MeasureString("DARK KNIGHT ENERGY");
        var sizeShowdown = GameGlobals._pixelFont.MeasureString("SHOWDOWN");

        var midXEnergy = _darkKnightEnergy.X + _darkKnightEnergy.Width / 2;
        var midYEnergy = _darkKnightEnergy.Y + _darkKnightEnergy.Height / 2;
        
        var midXShowdown = _darkKnightShowdown.X + _darkKnightShowdown.Width / 2;
        var midYShowdown = _darkKnightShowdown.Y + _darkKnightShowdown.Height / 2;
        
        // draw energy subtitle
        spriteBatch.DrawString(GameGlobals._pixelFont, "DARK KNIGHT ENERGY", new Vector2(
            (midXEnergy) - (sizeEnergy.X * _scale) / 2,
            (midYEnergy) - (sizeEnergy.Y * _scale) / 2), Color.BlanchedAlmond,
            0, Vector2.Zero, _scale, SpriteEffects.None, 0);
        
        // draw showdown
        spriteBatch.DrawString(GameGlobals._pixelFont, "SHOWDOWN", new Vector2(
            (midXShowdown) - (sizeShowdown.X * _scale) / 2,
            (midYShowdown) - (sizeShowdown.Y * _scale) / 2), Color.BlanchedAlmond,
            0, Vector2.Zero, _scale, SpriteEffects.None, 0);
    }

    private void DarkKnightHearts(SpriteBatch spriteBatch)
    {
        var size = new Rectangle(_darkKnightHearts.X, _darkKnightHearts.Y,
            _darkKnightHearts.Width / GameGlobals._enemyWave.MaxNumberOfWaves, _darkKnightHearts.Height);

        var sourceBlackHeart = (new Rectangle(2 * 16, 9 * 16, 16, 16), Color.BlanchedAlmond);
        var sourceWhiteHeart = (new Rectangle(1 * 16, 9 * 16, 16, 16), Color.Cornsilk);

        
        for (int i = GameGlobals._enemyWave.MaxNumberOfWaves; i > 0 ; i--)
        {
            (Rectangle, Color) source;
            if (i > GameGlobals._enemyWave.ClearedWaves)
            {
                source = sourceBlackHeart;
            }
            else
            {
                source = sourceWhiteHeart;
            }
            spriteBatch.Draw(_heartsTexture, size, source.Item1, source.Item2);
            size.X += size.Width;
        }
    }

    private void Mana(SpriteBatch spriteBatch)
    {
        var manaCopy = _allyMana;
        manaCopy.Width = Math.Min((int)(manaCopy.Width * (_currentAllyMana / _maxAllyMana)), manaCopy.Width);
        spriteBatch.Draw(_manaTexture,manaCopy ,Color.White);
    }

    
    /// <summary>
    /// Draws a rectangle upon or underneeth another, depending which draw call you use first.
    /// froground is the already existing rectangle for relation.
    /// Draws through claculating the foregrounds mid point ad setting it the resluts midpoint and then scale it.
    /// </summary>
    /// <param name="spriteBatch"></param>
    /// <param name="foreground"></param>
    /// <param name="factorY"></param>
    /// <param name="texture"></param>
    /// <param name="factorX"></param>
    /// <param name="source"></param>
    public static Rectangle DrawInBackground(SpriteBatch spriteBatch, Rectangle foreground, float factorY,Texture2D texture, float factorX = 1f, Rectangle? source = null)
    {
        Rectangle background = new Rectangle(0,0,
        background.Width = (int)(foreground.Width * factorX),
        background.Height = (int)(foreground.Height * factorY));
        
        var midX = foreground.X + (foreground.Width / 2);
        var midY = foreground.Y + (foreground.Height / 2);
        
        background.X = midX - (background.Width / 2);
        background.Y = midY - (background.Height / 2);
        if (spriteBatch != null)
        {
            if (source.HasValue)
            {
                spriteBatch.Draw(texture, background, source, Color.White);
            }
            else
            {
                spriteBatch.Draw(texture, background, Color.White);
            }
        }
        return background;

    }
}