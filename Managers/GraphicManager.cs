using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheDarkKnight.Managers;

// <summary>
// This class will be responsible for handling graphics.
// </summary>
public class GraphicManager
{
    // <summary>
    // Works for buttons to (added size scaling)
    // Draws a sprite at the specified position.
    // </summary>
    // <param name="spriteBatch">The SpriteBatch used to draw the sprite.</param>
    // <param name="spriteTexture">The texture to be drawn as the sprite.</param>
    // <param name="position">The position to draw the sprite at.</param>
    // <param name="size">The size for the texture.</param>
    // <param name="color">Color over the texture.</param>
    public void DrawSprite(SpriteBatch spriteBatch, Texture2D texture, Vector2 position, Vector2 size, Color color)
    {
        if (texture != null)
        {
            var destinationRectangle = new Rectangle(
                (int)position.X,
                (int)position.Y,
                (int)size.X,
                (int)size.Y
            );

            spriteBatch.Draw(texture,
                destinationRectangle,
                null,
                color,
                0.0f,
                new Vector2(texture.Width, texture.Height) * 0.5f,
                SpriteEffects.None,
                0.0f);
        }

    }
}