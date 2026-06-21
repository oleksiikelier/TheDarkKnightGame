using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;

public class BombDrawComponent: LayeredDrawComponent
{
    [JsonInclude] private const int ExplosionSoundFrame = 4;
    [JsonInclude] private const int ActionFrame = 9;
    [JsonInclude] private const string PickupMessage = "Press [E] To Pick Up";
    [JsonIgnore] private SpriteFont _font;
    [JsonInclude] private ItemData _itemData;
        
    [JsonConstructor]
    public BombDrawComponent() {}

    public BombDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scaling, ItemData itemData)
        : base(textures, scaling)
    {
        _type = GameObjectComponentType.DrawComponent;
        _itemData = itemData;
        
        const int bombSingleFrameWidth = 50;
        const int bombSingleFrameHeight = 50;
        FramesPerSecond = 12;
        
        AddAnimationMatrix("bomb_idle", 3, 1, 0, 0, bombSingleFrameWidth, bombSingleFrameHeight);
        AddAnimationMatrix("bomb_explode", 11, 1, 0, 0, bombSingleFrameWidth, bombSingleFrameHeight);
        AddAnimationMatrix("bomb_end", 1, 1, 0, 0, bombSingleFrameWidth, bombSingleFrameHeight);

        CurrentAnimation = "bomb_idle";
    }

    public override void Update(GameTime gameTime, string memberName = "")
    {
        PlayAnimation("bomb_explode");
        base.Update(gameTime, memberName);
    }

    protected override void AnimationDone(string name)
    {
        switch (CurrentAnimation)
        {
            case "bomb_explode":
                CurrentAnimation = "bomb_end";
                var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
                owner._isActive = false;
                break;
        }
        
    }

    protected override void OnNextAnimationFrame(GameTime gameTime)
    {
        if (CurrentAnimation == "bomb_explode" && RowIndex == ActionFrame)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Item; 
            owner!.TriggerAnimationEffect(gameTime);
            
            // Get all BWs
            var breakableWallObjects = GameGlobals._gameObjectManager.GetGameObjectsByType(GameObjectType.BreakableWall);
            
            // If none were found
            if (breakableWallObjects.Count == 0)
            {
                Console.WriteLine("List of BWs is empty.");
                return;
            }
            
            Console.WriteLine("Size of the list with breakable walls: " + breakableWallObjects.Count);
            
            // Pick first
            var minBreakableWall = breakableWallObjects[0] as BreakableWall;
            var distanceToBreakalbeWall = Vector2.Distance(
                owner._position, minBreakableWall!.Position.ToVector2() + BreakableWallData.Hitbox.Size.ToVector2() / 2
            );

            // If we have more then 1 BW (Is it possible? ---> ASK TODAY) find the nearest.
            if (breakableWallObjects.Count > 1)
            {
                var minDist = 10000f;
                foreach (var gameObject in breakableWallObjects)
                {
                    var breakableWall = (BreakableWall)gameObject;
                    distanceToBreakalbeWall = Vector2.Distance(
                        owner._position,
                        breakableWall.Position.ToVector2() + BreakableWallData.Hitbox.Size.ToVector2() / 2
                    );

                    if (distanceToBreakalbeWall < minDist)
                    {
                        minDist = distanceToBreakalbeWall;
                        minBreakableWall = breakableWall;
                    }
                }
                minBreakableWall!.OnBombExplosion(minDist);
            }
            else
            {
                minBreakableWall!.OnBombExplosion(distanceToBreakalbeWall);
            }

        }
    }

    protected override void OnDraw(GameTime gameTime)
    {
        _font ??= GameGlobals._contentManager.Load<SpriteFont>("Fonts/Font");
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        var playerPosition = 
            GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
        
        GameGlobals._spriteBatch.DrawString(
            _font,
            _itemData.displayName,
            owner._position + (_itemData.size / 2) + new Vector2(-_font.MeasureString(_itemData.displayName).X / 2,-_itemData.size.Y), Color.White);
        
        if ((playerPosition - owner._position - ItemSpawner.bombOffset).Length() < 100.0f)
        {
            GameGlobals._spriteBatch.DrawString(
                _font, PickupMessage, 
                owner._position + (_itemData.size / 2) + new Vector2(-_font.MeasureString(PickupMessage).X / 2,-_itemData.size.Y + 15f),
                Color.White);
        }

        base.OnDraw(gameTime);
    }
    
    public override void Initialize()
    {
    }
}