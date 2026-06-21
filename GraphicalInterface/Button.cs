using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheDarkKnight.Managers;

namespace TheDarkKnight.GraphicalInterface;

// <summary>
// This class represents a clickable button in the game.
// It handles drawing, updates for hover detection, and click events.
// </summary>
public class Button
{
    public Texture2D Texture;
    public string Text;
    private Vector2 _mPosition;
    private Vector2 _mSize;
    private Rectangle _mRectangle;
    private Color _mShade = Color.White;
    private bool _isActive = true;
    public bool IsHovering {get; private set;}

    // Waiting, till mouse clicking is implemented.
    private MouseState _mLastMouseState;

    private readonly GraphicManager _mGraphicManager;
    
    public bool IsClicked { get; private set; }

    // <summary>
    // Simple Constructor for Button creation.
    // Font not implemented yet.
    // </summary>    
    public Button(Texture2D texture, string text, Vector2 position, Vector2 size, GraphicManager graphicManager)
    {
        Texture = texture;
        Text = text;
        _mPosition = position;
        _mSize = size;
        _mGraphicManager = graphicManager;
        IsClicked = false;
       _mRectangle = new Rectangle(
            (int)(_mPosition.X - _mSize.X / 2),
            (int)(_mPosition.Y - _mSize.Y / 2),
            (int)_mSize.X,
            (int)_mSize.Y);  
    }

    // <summary>
    // Updates the button state, including hover and click detection.
    // </summary> 
    public void Update()
    {
        if (!_isActive) return;
       
        MouseState currentMouseState = Mouse.GetState();
        Rectangle cursor = new(currentMouseState.Position.X, currentMouseState.Position.Y, 1, 1);
        IsClicked = false;
        IsHovering = false;
        if (cursor.Intersects(_mRectangle))
        {
            IsHovering = true;
            
            if (currentMouseState.LeftButton == ButtonState.Released && _mLastMouseState.LeftButton == ButtonState.Pressed)
            {
                ButtonClicked();
            }
        }
        _mLastMouseState = currentMouseState;
    }

    // <summary>
    // Executes the action when the button is clicked.
    // Currently, logs a message to the console and sets IsClicked to true.
    // </summary>    
    private void ButtonClicked()
    {
        Console.WriteLine("Button clicked!");
        IsClicked = true;
    }
    
    // <summary>
    // Draws the button with its current state (hovered or not).
    // </summary>
    public void Draw(SpriteBatch spriteBatch, Vector2 position = default, Vector2 size = default)
    {
        // Screen may have changed it's size. Account for that.
        if (position != default)
        {
            _mPosition = position;
        }

        if (size != default)
        {
            _mSize = size;
        }
        
        if (position != default || size != default)
        {
            _mRectangle = new Rectangle(
                (int)(_mPosition.X - _mSize.X / 2),
                (int)(_mPosition.Y - _mSize.Y / 2),
                (int)_mSize.X,
                (int)_mSize.Y);
        }
        
        var color = IsHovering ? Color.Gray : _mShade;  
        _mGraphicManager.DrawSprite(spriteBatch, Texture, _mPosition, _mSize, color);
        
    }

    public void SetInactive()
    {
        _isActive = false;
        IsClicked = false; 
        IsHovering = true; // to permanently give the button the darker look that you normally get while hovering
    }

    public void SetActive()
    {
        _isActive = true;
    }
}
