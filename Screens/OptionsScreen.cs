using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;
using TheDarkKnight.Managers.Sound;

namespace TheDarkKnight.Screens;

public enum OptionsButtonClick
{
    OpenMainMenu = 0,
    StayAtOptions = 7,
    Resolution1 = 1,
    Resolution2 = 2,
    Resolution3 = 3,
    Resolution4 = 4,
    Resolution5 = 5,
    Resolution6 = 6
}

public class OptionsScreen
{
    private readonly Button _openMainMenuButton;
    private readonly Button _resolution1Button;
    private readonly Button _resolution2Button;
    private readonly Button _resolution3Button;
    private readonly Button _resolution4Button;
    private readonly Button _resolution5Button;
    private readonly Button _resolution6Button;
    private readonly Texture2D _optionsBackground;
    private readonly Slider _musicVolumeSlider;
    private readonly Slider _soundEffectVolumeSlider;
    private const float _defaultSizeX = 0.23f;
    private const float _defaultSizeY = 0.09f;
    
    private Vector2 _musicSliderPos;
    private Vector2 _soundSliderPos;
    private Vector2 _sliderSize;

    public OptionsScreen(ContentManager content, Vector2 screenSize, GraphicManager graphics, GraphicsDevice graphicsDevice)
    {
        
        Vector2 defaultSize = new Vector2(screenSize.X * _defaultSizeX, screenSize.X * _defaultSizeY);
        // Load the background texture for the achievements screen.
        _optionsBackground = content.Load<Texture2D>(Paths.OptionsScreen);
        
        // Load and initialize the button to return to the main menu.
        Texture2D mainMenuButtonTexture = content.Load<Texture2D>(Paths.ReturnButton);
        _openMainMenuButton = new Button(
            mainMenuButtonTexture,
            "returnMainMenu",
            new Vector2(screenSize.X, screenSize.Y), // Position
            new Vector2(100, 100), // Size
            graphics
        );
        
        // Load and initialize the button for the resolutions
        Texture2D resolution1ButtonTexture = content.Load<Texture2D>(Paths.Resolution1Button);
        _resolution1Button = new Button(
            resolution1ButtonTexture,
            "resolution1",
            new Vector2(screenSize.X*0.17f, screenSize.Y*0.3f), // Position
            defaultSize, // Size
            graphics
        );
        
        Texture2D resolution2ButtonTexture = content.Load<Texture2D>(Paths.Resolution2Button);
        _resolution2Button = new Button(
            resolution2ButtonTexture,
            "resolution2",
            new Vector2(screenSize.X, screenSize.Y*0.2f), // Position
            defaultSize, // Size
            graphics
        );
        
        Texture2D resolution3ButtonTexture = content.Load<Texture2D>(Paths.Resolution3Button);
        _resolution3Button = new Button(
            resolution3ButtonTexture,
            "resolution3",
            new Vector2(screenSize.X, screenSize.Y*0.2f), // Position
            defaultSize, // Size
            graphics
        );
        
        Texture2D resolution4ButtonTexture = content.Load<Texture2D>(Paths.Resolution4Button);
        _resolution4Button = new Button(
            resolution4ButtonTexture,
            "resolution4",
            new Vector2(screenSize.X, screenSize.Y*0.2f), // Position
            defaultSize, // Size
            graphics
        );
        
        Texture2D resolution5ButtonTexture = content.Load<Texture2D>(Paths.Resolution5Button);
        _resolution5Button = new Button(
            resolution5ButtonTexture,
            "resolution5",
            new Vector2(screenSize.X, screenSize.Y*0.2f), // Position
            defaultSize, // Size
            graphics
        );
        
        Texture2D resolution6ButtonTexture = content.Load<Texture2D>(Paths.Resolution6Button);
        _resolution6Button = new Button(
            resolution6ButtonTexture,
            "resolution6",
            new Vector2(screenSize.X, screenSize.Y*0.2f), // Position
            defaultSize, // Size
            graphics
        );
        
        _musicVolumeSlider = new Slider(graphicsDevice, 0, 100, 0);
        _soundEffectVolumeSlider = new Slider(graphicsDevice, 0, 100, 50);
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize, SpriteFont font)
    {
        spriteBatch.Begin();
        
        Vector2 defaultSize = new Vector2(screenSize.X * _defaultSizeX, screenSize.X * _defaultSizeY);
        // Calculate scaling factors to ensure the background fills the entire screen and draw the Background.
        float scaleX = screenSize.X / _optionsBackground.Width;
        float scaleY = screenSize.Y / _optionsBackground.Height;

        spriteBatch.Draw(
            _optionsBackground,
            new Vector2(0, 0),
            null,
            Color.White,
            0f,
            Vector2.Zero,
            new Vector2(scaleX, scaleY),
            SpriteEffects.None,
            0f
        );
        float nextLine = screenSize.Y * 0.22f;
        float nextColumn = screenSize.X * 0.3f;
        var resolutionPosition = new Vector2(screenSize.X*0.2f, screenSize.Y*0.45f);

        // Draw the button to return to the main menu.
        _openMainMenuButton.Draw(spriteBatch, new Vector2(screenSize.X*0.5f, screenSize.Y*0.85f), new Vector2(screenSize.X*0.2f, screenSize.X*0.07f));
        _resolution1Button.Draw(spriteBatch, resolutionPosition, defaultSize);
        resolutionPosition.X += nextColumn;
        _resolution2Button.Draw(spriteBatch, resolutionPosition, defaultSize);
        resolutionPosition.X += nextColumn;
        _resolution3Button.Draw(spriteBatch, resolutionPosition, defaultSize);
        resolutionPosition.X = screenSize.X*0.2f;
        resolutionPosition.Y += nextLine;
        _resolution4Button.Draw(spriteBatch, resolutionPosition, defaultSize);
        resolutionPosition.X += nextColumn;
        _resolution5Button.Draw(spriteBatch, resolutionPosition, defaultSize);
        resolutionPosition.X += nextColumn;
        _resolution6Button.Draw(spriteBatch, resolutionPosition, defaultSize);
        
        //Sliders
        _musicSliderPos = new Vector2(screenSize.X * 0.1f, screenSize.Y * 0.25f);
        _soundSliderPos = new Vector2(screenSize.X * 0.6f, screenSize.Y * 0.25f);
        _sliderSize = new Vector2(screenSize.X * 0.3f, screenSize.Y * 0.02f);


        _musicVolumeSlider.Draw(spriteBatch, _musicSliderPos, _sliderSize);
        _soundEffectVolumeSlider.Draw(spriteBatch, _soundSliderPos, _sliderSize);
        
        var textPosition = new Vector2(screenSize.X * 0.1f, screenSize.Y*0.2f);
        float scaleFactor = screenSize.Y / 700f;
        
        spriteBatch.DrawString(font, "Music Volume Slider", textPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        textPosition.X += screenSize.X*0.43f;
        spriteBatch.DrawString(font, "Sound Effect Volume Slider", textPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);

        
        spriteBatch.End();
    }

    public OptionsButtonClick Update()
    {
        _musicVolumeSlider.Update();
        _soundEffectVolumeSlider.Update();
        
        float musicVolume = _musicVolumeSlider.Value / 100f;
        float soundEffectVolume = _soundEffectVolumeSlider.Value / 100f;
        
        SoundControl.SetMusicVolume(musicVolume);
        SoundControl.SetSoundEffectVolume(soundEffectVolume);
        
        _openMainMenuButton.Update();
        _resolution1Button.Update();
        _resolution2Button.Update();
        _resolution3Button.Update();
        _resolution4Button.Update();
        _resolution5Button.Update();
        _resolution6Button.Update();

        if (_openMainMenuButton.IsClicked)
        {
            return OptionsButtonClick.OpenMainMenu;
        }
        if (_resolution1Button.IsClicked)
        {
            return OptionsButtonClick.Resolution1;
        }
        if (_resolution2Button.IsClicked)
        {
            return OptionsButtonClick.Resolution2;
        }
        if (_resolution3Button.IsClicked)
        {
            return OptionsButtonClick.Resolution3;
        }
        if (_resolution4Button.IsClicked)
        {
            return OptionsButtonClick.Resolution4;
        }
        if (_resolution5Button.IsClicked)
        {
            return OptionsButtonClick.Resolution5;
        }
        if (_resolution6Button.IsClicked)
        {
            return OptionsButtonClick.Resolution6;
        }
        
        return OptionsButtonClick.StayAtOptions;
    }
}