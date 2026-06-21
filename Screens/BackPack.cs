using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Managers;
using Action = TheDarkKnight.Managers.Action;
using TheDarkKnight.Game.Character;

namespace TheDarkKnight.Screens;

public enum BackPackState
{
    Open,
    Close
}

public class BackPack
{
    // LOGIC
    public BackPackState State;


    // BACKPACK
    private float _scale;
    private const int GeneralDistanceDivisor = 20;
    private const int GeneralXDivisor = 4;
    
    private Rectangle _allyBackpack;
    private Rectangle _allyIcon;
    private Rectangle _allyGrid;
    private Rectangle _allyTop;
    private const int AllyBackpackYDivisor = 3;

    private Rectangle _playerBackpack;
    private Rectangle _playerIcon;
    private Rectangle _playerGrid;
    private Rectangle _playerTop;
    private const int PlayerBackpackYDivisor = 2;

    private Rectangle _petBackpack;
    private Rectangle _petIcon;
    private const float PetBackpackYDivisor = 3.75f;

    private Rectangle _inventory;
    private const int InventoryYDivisor = 10;

    // TEXTURES
    private readonly Texture2D _basicSlotTexture;
    private readonly Texture2D _surroundedSlotTexture;
    private readonly Texture2D _goldSlotTexture;
    private readonly Texture2D _backgroundTexture;
    private readonly Texture2D _allySprite;
    private readonly Texture2D _playerSprite;
    private readonly Texture2D _cornerKnot;
    private readonly Texture2D _petSprite;
    private readonly Texture2D _distanceTexture;
    private readonly Texture2D _inventoryHighlight;
    
    private readonly Texture2D _petHealSpell;
    private readonly Texture2D _petArmor;
    private readonly Texture2D _petAttackSpell;
    private readonly Texture2D _petBasicAttack;

    public BackPack(GraphicsDeviceManager graphics, ContentManager content)
    {
        State = BackPackState.Close;

        // loading manager
        GameGlobals._graphics = graphics;

        // loading content
        _basicSlotTexture = content.Load<Texture2D>(Paths.HudHealthBackground);
        _backgroundTexture = content.Load<Texture2D>(Paths.HudSpriteBackground);
        _allySprite = content.Load<Texture2D>(Paths.HudAllyTexture);
        _playerSprite = content.Load<Texture2D>(Paths.HudPlayerTexture);
        _surroundedSlotTexture = content.Load<Texture2D>(Paths.HudInventorySlot);
        _goldSlotTexture = content.Load<Texture2D>(Paths.BackPackGoldenSlot);
        _cornerKnot = content.Load<Texture2D>(Paths.BackPackCorner);
        _petSprite = content.Load<Texture2D>(Paths.BackPackPetSprite);
        _distanceTexture = content.Load<Texture2D>(Paths.BackPackDistance);
        _inventoryHighlight = content.Load<Texture2D>(Paths.HudHighlight);
        
        _petHealSpell = content.Load<Texture2D>(Paths.BackPackPetHeal);
        _petArmor = content.Load<Texture2D>(Paths.BackPackPetArmor);
        _petAttackSpell = content.Load<Texture2D>(Paths.BackPackPetSpell);
        _petBasicAttack = content.Load<Texture2D>(Paths.BackPackPetAttack);
    }

    public void Initialize()
    {
        // INVENTORY
        _inventory = new Rectangle(
            GameGlobals._graphics.PreferredBackBufferWidth / 2 + (GameGlobals._graphics.PreferredBackBufferWidth / GeneralDistanceDivisor) / 2
            , 0, GameGlobals._graphics.PreferredBackBufferWidth / GeneralXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / InventoryYDivisor);
        _inventory.Y = GameGlobals._graphics.PreferredBackBufferHeight - _inventory.Height;
        _inventory = Hud.Settle(_inventory, GameGlobals._graphics);

        // PLAYER BACKPACK
        _playerBackpack = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / GeneralXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / PlayerBackpackYDivisor);
        _playerBackpack = Hud.Positioning(_playerBackpack, HudPosition.AboveOf, _inventory, GeneralDistanceDivisor,
            GameGlobals._graphics);
        _playerGrid = Hud.DrawInBackground(null, new Rectangle(_playerBackpack.X,
            _playerBackpack.Y + _playerBackpack.Height / 2,
            _playerBackpack.Width, _playerBackpack.Height / 2 - _playerBackpack.Height / 10), 0.8f, null, 0.8f, null);
        _playerTop = Hud.DrawInBackground(null, new Rectangle(_playerBackpack.X,
            _playerBackpack.Y,
            _playerBackpack.Width, _playerBackpack.Height / 2 - _playerBackpack.Height / 10), 0.8f, null, 0.8f, null);

        // ALLY BACKPACK
        _allyBackpack = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / GeneralXDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / AllyBackpackYDivisor);
        _allyBackpack = Hud.Positioning(_allyBackpack, HudPosition.LeftOf, _playerBackpack, GeneralDistanceDivisor,
            GameGlobals._graphics);
        _allyTop = Hud.DrawInBackground(null, new Rectangle(_allyBackpack.X,
            _allyBackpack.Y,
            _allyBackpack.Width, _allyBackpack.Height / 2 - _allyBackpack.Height / 10), 0.8f, null, 0.8f, null);

        // PET BACKPACK
        _petBackpack = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / GeneralXDivisor,
            (int)(GameGlobals._graphics.PreferredBackBufferHeight / PetBackpackYDivisor));
        _petBackpack = Hud.Positioning(_petBackpack, HudPosition.BelowOf, _allyBackpack, GeneralDistanceDivisor,
            GameGlobals._graphics);

    }

    public void Update()
    {
        if (GameGlobals._inputManager.GetAction() == Action.ScreenChange)
        {
            Initialize();
        }

        if (GameGlobals._inputManager.GetAction() == Action.OpenBackPack)
        {
            if (State == BackPackState.Close)
            {
                State = BackPackState.Open;
            }
            else
            {
                State = BackPackState.Close;
            }
        }
    }

    public void Draw(SpriteBatch spriteBatch, float scale)
    {
        _scale = scale;
        if (State == BackPackState.Open)
        {
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            // CONNECTIONS
            DrawInBetween(spriteBatch, _inventory, _playerBackpack, HudPosition.BelowOf);
            DrawInBetween(spriteBatch, _petBackpack, _allyBackpack, HudPosition.BelowOf);
            DrawInBetween(spriteBatch, _inventory, _petBackpack, HudPosition.RightOf);
            DrawInBetween(spriteBatch, _playerBackpack, _allyBackpack, HudPosition.RightOf);
            
            // ALLY
            spriteBatch.Draw(_backgroundTexture, _allyBackpack, Color.White);
            DrawCorners(spriteBatch, _allyBackpack);
            DrawIcon(spriteBatch, _allyBackpack, _allySprite, new Rectangle(64, 40, 64, 64), "ally");
            _allyGrid = new Rectangle(_allyBackpack.X + _allyBackpack.Width / 10, _allyIcon.Y + _allyIcon.Height + _allyBackpack.Height / 10
                , _allyBackpack.Width - (_allyBackpack.Width / 10) * 2, _allyBackpack.Height / 5);
            ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory.
                DrawInventory(spriteBatch, _allyGrid, _basicSlotTexture, _surroundedSlotTexture);
            ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory.
                DrawImportant(spriteBatch, _allyIcon, _allyTop,_basicSlotTexture);
            
            // PLAYER
            spriteBatch.Draw(_backgroundTexture, _playerBackpack, Color.White);
            DrawCorners(spriteBatch, _playerBackpack);
            DrawIcon(spriteBatch, _playerBackpack, _playerSprite, new Rectangle(32, 16, 64, 52), "player");
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.PlayerInventory.DrawGrid(spriteBatch,
                _playerGrid,
                _surroundedSlotTexture, _basicSlotTexture,  _inventoryHighlight, _scale);
            
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.PlayerInventory.DrawImportant(spriteBatch,
                _playerIcon,_playerTop, _goldSlotTexture, _basicSlotTexture, GameGlobals._graphics);
            
            
            // PET
            spriteBatch.Draw(_backgroundTexture, _petBackpack, Color.White);
            DrawCorners(spriteBatch, _petBackpack);
            if (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)._isActive)
            {
                DrawIcon(spriteBatch, _petBackpack, _petSprite, new Rectangle(64, 16, 64, 40), "pet");
                ((Pet)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)).DrawSpells(spriteBatch, 
                    _petIcon, _basicSlotTexture,new []
                    {
                        _petAttackSpell, _petBasicAttack, _petArmor, _petHealSpell
                    }, GameGlobals._graphics);
            }

            // INVENTORY
            spriteBatch.Draw(_backgroundTexture, _inventory, Color.White);
            ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
                .PlayerInventory.DrawInventory(spriteBatch, ScaleRectangle(_inventory, (0.8f, 0.8f)),
                    _surroundedSlotTexture, _inventoryHighlight);
            DrawCorners(spriteBatch, _inventory);
            
            spriteBatch.End();
        }
    }

    public static void DrawIndex(SpriteBatch spriteBatch, Rectangle source, int amount, float scale)
    {
        var size = GameGlobals._spriteFont.MeasureString($"{amount}");
        var midX = source.X + source.Width * 0.75f;
        var midY = source.Y + source.Height * 0.75f;
        spriteBatch.DrawString(GameGlobals._pixelFont, $"{amount}", new Vector2(midX - (size.X * scale) / 2,
            midY - (size.Y * scale) / 2), Color.White, 0, Vector2.Zero, scale * 0.8f, SpriteEffects.None, 0);
    }


    private void DrawIcon(SpriteBatch spriteBatch, Rectangle source, Texture2D texture, Rectangle icon, string type)
    {

        Rectangle iconBackground = default;
        (float, float) factors = default;
        if (type == "ally")
        {
            _allyIcon = new Rectangle(source.X + source.Width / 2, source.Y + source.Height / 5, source.Width / 5,
                source.Height / 5);
            _allyIcon.X -= _allyIcon.Width / 2;
            factors = (0.6f, 0.8f);
            iconBackground = _allyIcon;
        }
        else if (type == "pet")
        {
            _petIcon = new Rectangle(source.X + source.Width / 2, source.Y + source.Height / 5, source.Width / 5,
                source.Height / 5);
            _petIcon.X -= _petIcon.Width / 2;
            factors = (1f, 1f);
            iconBackground = _petIcon;
        }
        else
        {
            _playerIcon = new Rectangle(source.X + source.Width / 2, source.Y + source.Height / 5, source.Width / 5,
                source.Height / 5);
            _playerIcon.X -= _playerIcon.Width / 2;
            factors = (1f, 0.8f);
            iconBackground = _playerIcon;
        }
        spriteBatch.Draw(_backgroundTexture, iconBackground, Color.White);
        Hud.DrawInBackground(spriteBatch, iconBackground, factors.Item2, texture, factors.Item1, icon);
    }

    private Rectangle ScaleRectangle(Rectangle source, (float, float) factors)
    {
        var oldMid = ((source.X + source.Width / 2), (source.Y + source.Height / 2));
        source.Width = (int)(source.Width * factors.Item1);
        source.Height = (int)(source.Height * factors.Item2);
        source.X = oldMid.Item1 - source.Width / 2;
        source.Y = oldMid.Item2 - source.Height / 2;
        return source;
    }

    private void DrawCorners(SpriteBatch spriteBatch, Rectangle source)
    {
        var size = GameGlobals._graphics.PreferredBackBufferWidth / 40;
        source.X -= size / 2;
        source.Y -= size / 2;
        spriteBatch.Draw(_cornerKnot, new Rectangle(source.X, source.Y, size, size), Color.White);
        spriteBatch.Draw(_cornerKnot, new Rectangle(source.X, source.Y + source.Height, size, size), Color.White);
        spriteBatch.Draw(_cornerKnot, new Rectangle(source.X + source.Width, source.Y, size, size), Color.White);
        spriteBatch.Draw(_cornerKnot, new Rectangle(source.X + source.Width, source.Y + source.Height, size, size),
            Color.White);
    }

    private void DrawInBetween(SpriteBatch spriteBatch, Rectangle rect1, Rectangle rect2, HudPosition relation)
    {
        float size = _scale * 1.3171f * 2f;
        var between = new Rectangle(0, 0, GameGlobals._graphics.PreferredBackBufferWidth / GeneralDistanceDivisor,
            GameGlobals._graphics.PreferredBackBufferHeight / GeneralXDivisor / 4);
        int mid = default;
        switch (relation)
        {
            case HudPosition.BelowOf:
            {
                int midY = rect2.Y + rect2.Height + GameGlobals._graphics.PreferredBackBufferHeight / GeneralDistanceDivisor / 2;
                mid = rect2.X + Math.Max(rect1.Width, rect2.Width) / 2;
                between.X = mid - between.Width / 2;
                between.Y = rect2.Y + rect2.Height;
                spriteBatch.Draw(_distanceTexture, new Vector2(mid, midY), null, Color.White, MathHelper.PiOver2,
                    new Vector2(_distanceTexture.Width / 2f, _distanceTexture.Height / 2f), size, SpriteEffects.None, 0f);
                break;
            }
            case HudPosition.RightOf:
            {
                int mid3 = rect2.X + rect2.Width;
                if (rect2.Height > rect1.Height)
                {
                    mid = rect1.Y + rect1.Height / 2;
                }
                else
                {
                    mid = rect2.Y + rect2.Height / 2;
                }

                spriteBatch.Draw(_distanceTexture,
                    new Rectangle(mid3, mid, (int)(_distanceTexture.Width * size),
                        (int)(_distanceTexture.Height * size)), Color.White);
                break;
            }
            default: break;
        }
    }
}