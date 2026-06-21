using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TheDarkKnight.GraphicalInterface;
// <summary>
// Represents a slider control in the game.
// Handles rendering, user interaction (dragging), and value updates.
// </summary>
public class Slider
{
    // Textures for the slider track and thumb.
    private Texture2D _mTrackTexture;
    private Texture2D _mThumbTexture;

    // Rectangles defining the positions and dimensions of the track and thumb.
    private Rectangle _mThumbRect;
    private Rectangle _mTrackRect;

    // Tracks the dragging state of the thumb.
    public bool IsDragging {get; private set;}

    // Slider value range and current value.
    private int _mMinValue;
    private int _mMaxValue;
    private int _mCurrentValue;
    
    private float progress;

    // <summary>
    // Gets the current value of the slider.
    // </summary>
    public int Value => _mCurrentValue;

    // <summary>
    // Initializes a new instance of the Slider class.
    // </summary>
    // <param name="graphicsDevice">The graphics device used to create textures.</param>
    // <param name="trackArea">The area defining the slider track.</param>
    // <param name="minValue">The minimum value of the slider.</param>
    // <param name="maxValue">The maximum value of the slider.</param>
    // <param name="initialValue">The initial value of the slider.</param>
    public Slider(GraphicsDevice graphicsDevice, int minValue, int maxValue, int initialValue)
    {
        // Initialize slider properties 
        _mMinValue = minValue;
        _mMaxValue = maxValue;
        _mCurrentValue = initialValue;

        // Create Texture
        _mTrackTexture = new Texture2D(graphicsDevice, 1, 1); 
        _mTrackTexture.SetData(new[] {Color.Gray});
    
        _mThumbTexture = new Texture2D(graphicsDevice, 1, 1); 
        _mThumbTexture.SetData(new[] {Color.White});
    
        // Set thumb position
        progress = (float)(_mCurrentValue - _mMinValue) / (_mMaxValue - _mMinValue);
    }
    

    // <summary>
    // Updates the slider's state based on user input and the game state.
    // </summary>
    // <param name="gameTime">Provides the timing values for the game loop.</param>
    public void Update()
    {
        MouseState mouseState = Mouse.GetState();
        // Handle dragging
        if (mouseState.LeftButton == ButtonState.Pressed)
        {
            if (!IsDragging && _mThumbRect.Contains(mouseState.Position))
            {
                IsDragging = true;
            }

            if (IsDragging)
            {
                int mouseX = mouseState.X;
                int clampedX = Math.Clamp(mouseX, _mTrackRect.X, _mTrackRect.X + _mTrackRect.Width);
                progress = (float)(clampedX - _mTrackRect.X) / (_mTrackRect.Width);
                
                _mCurrentValue = _mMinValue + (int)(progress * (_mMaxValue - _mMinValue));

                progress = (float)(_mCurrentValue - _mMinValue) / (_mMaxValue - _mMinValue);
            }
        }
        else
        {
            IsDragging = false;
        }
    }

    // <summary>
    // Draws the slider on the screen.
    // </summary>
    // <param name="spriteBatch">The SpriteBatch used for rendering.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 position, Vector2 size)
    {
        _mThumbRect = new Rectangle((int)(position.X + progress * (size.X - size.Y)), (int)(position.Y*0.99f), (int)(size.Y*1.4f),
            (int)(size.Y*1.4f));
        _mTrackRect = new Rectangle((int)position.X, (int)position.Y, (int)size.X, (int)size.Y);
        
        spriteBatch.Draw(_mTrackTexture, _mTrackRect, Color.White);
        spriteBatch.Draw(_mThumbTexture, _mThumbRect, Color.White);
        
    }
}