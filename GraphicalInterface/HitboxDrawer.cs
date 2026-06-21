using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Objects;

namespace TheDarkKnight.GraphicalInterface;

/// <summary>
/// Used to draw collision Boxes for debugging
/// </summary>
public class  HitboxDrawer
{
    private readonly Texture2D _texture;
    private bool _debugCollision = false;
    
    public HitboxDrawer(GraphicsDevice graphics)
    {
        _texture = new Texture2D(graphics, 1, 1);
        _texture.SetData([Color.White]); // Create a 1x1 white texture.
        GameGlobals._debugConsole.Add("toggleHitbox", "Make Hitboxes visible/invisible", () => _debugCollision = !_debugCollision);
    }
    
    /// <summary>
    /// Draws Hitboxes around every GameObject that has a collision component using HitboxDrawer.DrawRectangle()
    /// </summary>
    /// <param name="spriteBatch"> Sprite Batch to draw the debug texture</param>
    /// <param name="gameObjectManager">Needed to get a list of all Game Objects</param>
    public void DrawHitboxes(SpriteBatch spriteBatch, GameObjectManager gameObjectManager)
    {
        if (!_debugCollision)
        {
            return;
        }
        
        List<(int ID, GameObject obj)> objectsAndId = gameObjectManager.GetAllObjects();
        List<GameObject> objects = objectsAndId.Select(item => item.obj).ToList();
        
        foreach (GameObject obj in objects)
        {
            if (obj.HasComponent(GameObjectComponentType.ColliderComponenent) && obj._isActive)
            {
                DrawRectangle(spriteBatch, obj.GetAttackHitbox(), Color.Red);
                DrawRectangle(spriteBatch, obj.GetSpriteHitbox(), Color.Blue);
                DrawRectangle(spriteBatch, obj.GetSpriteStationaryEffectHitbox(), Color.Green);

            }
        }   
    }
    
    /// <summary>
    /// Helper function for HitboxDrawer.DrawHitboxes. Is used to draw the actual hitbox
    /// </summary>
    private void DrawRectangle(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
    {
        // Top
        spriteBatch.Draw(
            _texture, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, 1), color);

        // Bottom
        spriteBatch.Draw(
            _texture, new Rectangle(rectangle.X, rectangle.Y + rectangle.Height - 1, rectangle.Width, 1), color);

        // Left
        spriteBatch.Draw(
            _texture, new Rectangle(rectangle.X, rectangle.Y, 1, rectangle.Height), color);

        // Right
        spriteBatch.Draw(
            _texture, new Rectangle(rectangle.X + rectangle.Width - 1, rectangle.Y, 1, rectangle.Height), color);
    }
}