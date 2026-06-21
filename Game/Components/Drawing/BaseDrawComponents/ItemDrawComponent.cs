using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;

public class ItemDrawComponent : GameObjectComponent
{
    [JsonInclude]
    private ItemData _itemData;
    [JsonInclude]
    private FileBackedTexture2D _texture;
    private SpriteFont _font;

    [JsonConstructor]
    public ItemDrawComponent() {}

    public ItemDrawComponent(ItemData itemData) {
        _type = GameObjectComponentType.DrawComponent;
        _texture = itemData.texture;
        _itemData = itemData;
    }
    public override void Draw(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (_font is null) {
            _font = GameGlobals._contentManager.Load<SpriteFont>("Fonts/Font");
        }
        // Draw Item, center on Item Position
        var destinationRectangle = new Rectangle(owner._position.ToPoint() - (_itemData.size / 2).ToPoint(), _itemData.size.ToPoint());
        GameGlobals._spriteBatch.Draw(_texture.GetTexture(), destinationRectangle, Color.White);
        
        // Display Displayname above item if not gold:
        if (_itemData.itemType != ItemType.Gold)
        {
            GameGlobals._spriteBatch.DrawString(_font, _itemData.displayName, owner._position + (_itemData.size / 2) + new Vector2(-_font.MeasureString(_itemData.displayName).X / 2,-_itemData.size.Y - 40.0f), Color.White);
        }

        // Only if Item is automatically picked up:
        if (_itemData.itemType is ItemType.Gold or ItemType.Rune or ItemType.Permanent) return;
        
        // Draw Prompt for Pickup if the Player is near enough
        const String PickupMessage = "Press [E] To Pick Up";
        var playerPosition = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
        if ((playerPosition - owner._position).Length() < 100.0f) {
            GameGlobals._spriteBatch.DrawString(_font, PickupMessage, owner._position + (_itemData.size / 2) + new Vector2(-_font.MeasureString(PickupMessage).X / 2,-_itemData.size.Y - 20.0f), Color.White);
        }
    }

    public override void Initialize()
    {
        _font = GameGlobals._contentManager.Load<SpriteFont>("Fonts/Font");
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {

    }
}