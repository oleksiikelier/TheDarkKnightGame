using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheDarkKnight.Managers;

/// <summary>
/// Resizes the Screen (Fullscreen or windowed)
/// </summary>
/// <param name="graphics">GraphicsDeviceManager needed to resize the screen</param>
public class ScreenSize(GraphicsDeviceManager graphics)
{
    public float ViewportScale { get; private set; } = 1.0f;
    
    /// <summary>
    /// Set the game to Fullscreen. Format and Resolution depends on the Display
    /// </summary>
    public void MakeFullscreen()
    {
            graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            graphics.IsFullScreen = true;
            graphics.ApplyChanges();
            ViewportScale = 1.0f;
    }

    /// <summary>
    /// Set the game to a custom windowed size
    /// </summary>
    /// <param name="size"> factor by which the windowed size is smaller than the display size </param>
    private void MakeWindowed(float size = 0.5f)
    {
        graphics.IsFullScreen = false;
        graphics.PreferredBackBufferWidth = (int)(graphics.PreferredBackBufferWidth * size);
        graphics.PreferredBackBufferHeight =  (int)(graphics.PreferredBackBufferHeight * size);
        graphics.ApplyChanges();
        ViewportScale = size;
    }
    
    /// <summary>
    /// Switches between Fullscreen and Windowed Screen
    /// </summary>
    public void SwitchSize()
    {
        if (graphics.IsFullScreen)
        {
            MakeWindowed();
        }
        else
        {
            MakeFullscreen();
        }
    }
    
    /// <summary>
    /// Sets the game to the resolution given by width and height
    /// </summary>
    /// <param name="width"> width of the resolution </param>
    /// <param name="height"> height of the resolution </param>
    public void SetResolution(int width, int height)
    {
        graphics.IsFullScreen = false;
        graphics.PreferredBackBufferWidth = width;
        graphics.PreferredBackBufferHeight = height;
        graphics.ApplyChanges();
        ViewportScale = (float)width / GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
    }
}
