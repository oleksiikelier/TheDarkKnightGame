using TheDarkKnight.Screens;

namespace TheDarkKnight.GraphicalInterface;

/// <summary>
/// Handles mouse visibility logic.
/// </summary>
public class MouseCursorControl(System.Action setMouseInvisible, System.Action setMouseVisible)
{
    /// <summary>
    /// Updates the mouse cursor visibility based on the game state and screen mode.
    /// </summary>
    /// <param name="isFullscreen">Indicates whether the game is in fullscreen mode.</param>
    /// <param name="state">The current game state.</param>
    public void UpdateCursorVisibility(bool isFullscreen, GameState state)
    {
        if (isFullscreen && state == GameState.Playing)
        {
            setMouseInvisible();
        }
        else
        {
            setMouseVisible();
        }
    }
}