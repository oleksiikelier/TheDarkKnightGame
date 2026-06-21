using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using TheDarkKnight.Debugging;

namespace TheDarkKnight.Managers;

public enum Action
{
    Escape,
    Pause,
    Winning,
    GameOver,
    Save,
    Load,
    Resume,
    Erungenschaften,
    Options,
    Space,
    DebugRoomSize,
    OpenBackPack,
    PickUpItem,
    Shop,
    ScreenChange,
    InventoryLeft,
    InventoryRight,
    InventoryUp,
    InventoryDown,
    InventoryInteract,
    DropItem,
    UseItem,
    OpenMapScreen,
    None
}

/// <summary>
///     This class will be responsible for handling keys and mouse clicks.
/// </summary>
public class InputManager()
{
    private KeyboardState _previousState;
    private KeyboardState _currentState;
    private int _previousScrollValue;

    /// <summary>
    ///     Returns the action based on the current key pressed.
    /// </summary>
    /// <returns>Returns an Action enum value representing the current action.</returns>
    public Action GetPreviousAction()
    {
        if (_previousState.IsKeyDown(Keys.Space))
        {
            return Action.Space;
        }
        return Action.Escape;
    }
    public Action GetAction()
    {
        if (_previousState.IsKeyDown(Keys.Enter) && !_currentState.IsKeyDown(Keys.Enter))
        {
            return Action.UseItem;
        }

        if (_currentState.IsKeyDown(Keys.E))
        {
            return Action.Shop;
        }
        
        if (_currentState.IsKeyDown(Keys.Escape))
        {
            return Action.Pause;
        }

        if (_currentState.IsKeyDown(Keys.Space))
        {
            return Action.Space;
        }

        if (_previousState.IsKeyDown(Keys.F) && !_currentState.IsKeyDown(Keys.F))
        {
            return Action.DropItem;
        }
        
        if (_previousState.IsKeyDown(Keys.I) && !_currentState.IsKeyDown(Keys.I))
        {
            return Action.OpenBackPack;
        }
        
        if (_previousState.IsKeyDown(Keys.M) && !_currentState.IsKeyDown(Keys.M))
        {
            return Action.OpenMapScreen;
        }
        
        if (_previousState.IsKeyDown(Keys.E) && !_currentState.IsKeyDown(Keys.E))
        {
            return Action.PickUpItem;
        }
        
        if (_currentState.IsKeyDown(Keys.F4))
        {
            return Action.ScreenChange;
        }

        if (_previousState.IsKeyDown(Keys.RightShift) && !_currentState.IsKeyDown(Keys.RightShift))
        {
            return Action.InventoryInteract;
        }
        
        if (_previousState.IsKeyDown(Keys.Left) && !_currentState.IsKeyDown(Keys.Left))
        {
            return Action.InventoryLeft;
        }

        if (_previousState.IsKeyDown(Keys.Right) && !_currentState.IsKeyDown(Keys.Right))
        {
            return Action.InventoryRight;
        }
        
        if (_previousState.IsKeyDown(Keys.Up) && !_currentState.IsKeyDown(Keys.Up))
        {
            return Action.InventoryUp;
        }
        
        if (_previousState.IsKeyDown(Keys.Down) && !_currentState.IsKeyDown(Keys.Down))
        {
            return Action.InventoryDown;
        }
        
        return Action.None;
        
    }

    /// <summary>
    ///     Method that checks if the key was pressed and released at once.
    ///     <returns> Returns a Vector2 instance which represents direction of the movement.</returns>
    /// </summary>
    public Vector2 GetMovementDirection()
    {
        var movementDirection = Vector2.Zero;

        // Überprüfen, welche Bewegungsaktionen aktiv sind
        if (_currentState.IsKeyDown(Keys.W))
        {
            movementDirection.Y -= 1; // Nach oben
        }

        if (_currentState.IsKeyDown(Keys.S))
        {
            movementDirection.Y += 1; // Nach unten
        }

        if (_currentState.IsKeyDown(Keys.A))
        {
            movementDirection.X -= 1; // Nach links
        }

        if (_currentState.IsKeyDown(Keys.D))
        {
            movementDirection.X += 1; // Nach rechts
        }

        return movementDirection;
    }
    
    public float ZoomChange()
    {
        MouseState mouseState = Mouse.GetState();
        int scrollDelta = mouseState.ScrollWheelValue - _previousScrollValue;
        float zoomChange = 0f;
        float zoomIncrement = 0.1f; // Adjust zoom by small increments
        if (scrollDelta != 0)
        {
            zoomChange = scrollDelta > 0 ? zoomIncrement : -zoomIncrement; 
            
        }
        _previousScrollValue = mouseState.ScrollWheelValue;
        return zoomChange;
    }
    public void UpdateKeyboardState(KeyboardState currentState) {
        _previousState = _currentState;
        _currentState = currentState;
    }
    
    public void ProcessOptionKeys(DebugConsole debugConsole, ScreenSize screenSize)
    {
        if (_currentState.IsKeyDown(Keys.F4) && (_currentState != _previousState))
        {
            screenSize.SwitchSize();
        }

        if (_currentState.IsKeyDown(Keys.F1) && (_currentState != _previousState))
        {
            debugConsole.ToggleActive();
        }
    }
    
}