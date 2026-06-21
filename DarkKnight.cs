using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using TheDarkKnight.Managers;
using TheDarkKnight.Managers.Sound;


namespace TheDarkKnight;

public class DarkKnight : Microsoft.Xna.Framework.Game
{
    private readonly GraphicsDeviceManager _graphicsDeviceManager;
    private readonly InputManager _mInputManager = new InputManager();
    private readonly GraphicManager _graphicManager = new GraphicManager();
    private ScreenManager _screenManager;
    
    /// <summary>
    /// Basic Monogame Setup
    /// </summary>
    public DarkKnight()
    {
        _graphicsDeviceManager = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        IsFixedTimeStep = true;
    }
    
    /// <summary>
    /// Initialize the ScreenManager and Sound
    /// </summary>
    protected override void LoadContent()
    {
        _screenManager = new ScreenManager(
            _mInputManager,
            _graphicsDeviceManager,
            GraphicsDevice,
            _graphicManager,
            Content,
            // why was that set to true? Well I guess this takes care of the mouseCursor visible when it should be INvisible bug
            () => IsMouseVisible = false, 
            () => IsMouseVisible = true);
        SoundControl.LoadSoundsAndMusic(Content);
        GameGlobals._inputManager = _mInputManager;
        
    }

    /// <summary>
    /// Tell ScreenManager to update the current Screen or shut down the Game
    /// </summary>
    /// <param name="gameTime">Some of the Updates require the gameTime</param>
    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
        {
            Exit();
        }

        _screenManager.Update(gameTime);
        base.Update(gameTime);
    }
    
    /// <summary>
    /// Tell ScreenManager to draw the current Screen
    /// </summary>
    /// <param name="gameTime">Some of the Drawing requires the gameTime</param>
    protected override void Draw(GameTime gameTime)
    {
        _screenManager.Draw(gameTime, GraphicsDevice);
        base.Draw(gameTime);
    }
}
