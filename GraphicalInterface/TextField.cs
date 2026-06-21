using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace TheDarkKnight.GraphicalInterface;

/// <summary>
/// Represents a text field that can be drawn to the screen
/// </summary>
/// <param name="content">ContentManager used to load the font and background texture</param>
public class TextField(ContentManager content)
{
    private readonly SpriteFont _font = content.Load<SpriteFont>("Fonts/LargeBoldFont");
    private readonly Texture2D _background = content.Load<Texture2D>("textfieldBackground");

    /// <summary>
    /// Draws the Text field on the screen, writing the text string in it.
    /// Both field and string are scaled in Relation to screenSize
    /// </summary>
    /// <param name="spriteBatch">SpriteBatch needed for drawing</param>
    /// <param name="text">String that is drawn inside the text field</param>
    /// <param name="screenSize">Size of the Screen for Scaling and Positioning the field correctly</param>
    public void Draw(SpriteBatch spriteBatch, string text, Vector2 screenSize)
    {
    // Split the text into lines
    string[] lines = text.Split('\n');

    // Calculate the width and height of a single line
    float lineHeight = _font.MeasureString("A").Y; // Measure a single line of text
    int lineSpacing = 5; // Optional additional spacing between lines

    // Calculate total height of the text block
    float totalTextHeight = (lineHeight * lines.Length) + (lineSpacing * (lines.Length - 1));

    // Calculate dimensions for the background and center it
    int width = (int)screenSize.X / 3;
    int height = Math.Max((int)totalTextHeight + 20, (int)screenSize.Y / 20); // Add padding
    int x = (int)screenSize.X / 2 - width / 2;
    int y = (int)screenSize.Y / 2 - height / 2;
    Rectangle field = new Rectangle(x, y, width, height);

    spriteBatch.Draw(_background, field, Color.White);

    // Calculate scale for the text to fit within the width
    Vector2 textSize = _font.MeasureString(text); // Measure without splitting for scale
    float scaleX = (width - 10) / textSize.X; // Leave a padding on each side
    float scaleY = (height - 10) / textSize.Y; // Leave a padding on top and bottom
    float scale = Math.Min(scaleX, scaleY); // Use the smaller scale to maintain aspect ratio

    // Calculate position to center the first line of text
    float textY = field.Y + (height - totalTextHeight * scale) / 2; // Start at the top, centered vertically

    // Draw each line
    foreach (string line in lines)
    {
        Vector2 lineSize = _font.MeasureString(line);
        float lineWidth = lineSize.X * scale;
        float lineX = field.X + (width - lineWidth) / 2; // Center each line horizontally
        spriteBatch.DrawString(_font, line, new Vector2(lineX, textY), Color.Black, 0, Vector2.Zero,
            scale, SpriteEffects.None, 0);

        textY += (lineHeight + lineSpacing) * scale; // Move down for the next line
    }
    }

}