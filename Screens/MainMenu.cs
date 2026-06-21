using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Screens;

/// <summary>
/// Enumeration to represent the actions triggered by main menu buttons.
/// </summary>
public enum MenuButtonClick
{
    resumeGame = 0,
    startGame = 1,
    openAchievements = 2,
    openTechDemo = 4,
    stayAtMainMenu = 3,
    openOptions = 5,
    quitGame = 6
}

/// <summary>
/// Represents the main menu screen, responsible for rendering and handling user interactions with main menu buttons.
/// </summary>
public class MainMenu
{
    private readonly Button _startGameButton;
    private readonly Button _quitGameButton;
    private readonly Button _resumeGameButton;
    private readonly Button _openAchievementsButton;
    private readonly Button _openOptionsButton;
    private readonly Button _techDemoButton;
    private readonly Texture2D _menuBackground;
    private const float XPosition = 0.82f;
    private const float YPositionStart = 0.46f;
    private const float YPositionQuit = 0.82f;
    private const float YPositionResume = 0.58f;
    private const float YPositionTechDemo = 0.34f;
    private const float YPositionOptions = 0.70f;
    private const float DefaultSizeX = 0.13f;
    private const float DefaultSizeY = 0.09f;
    private const int AchievementButtonPosition = 60;

    /// <summary>
    /// Initializes the main menu by loading necessary assets and setting up UI elements.
    /// </summary>
    /// <param name="content">Content manager to load assets such as textures.</param>
    /// <param name="graphicsDevice">Graphics device manager to determine screen dimensions.</param>
    /// <param name="graphics">Custom graphics manager for button drawing and interactivity.</param>
    public MainMenu(ContentManager content, Vector2 screenSize, GraphicManager graphics)
    {
        Vector2  defaultSize = new Vector2(screenSize.X * DefaultSizeX, screenSize.Y * DefaultSizeY);
        // Load the main menu background image.
        _menuBackground = content.Load<Texture2D>(Paths.StartScreen);
        
        // Initialize the "Start Game" button.
        Texture2D startButtonTexture = content.Load<Texture2D>(Paths.StartButton);
        _startGameButton = new Button(
            startButtonTexture,
            "Start the Game",
            new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionStart), // Position
            defaultSize, // Size
            graphics
        );
        
        // Initialize the "Quit Game" button.
        Texture2D quitButtonTexture = content.Load<Texture2D>(Paths.QuitButton);
        _quitGameButton = new Button(
            quitButtonTexture,
            "Quit the Game",
            new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionQuit), // Position
            defaultSize, // Size
            graphics
        );
        
        // Initialize TechDemo Button
        Texture2D techDemoButtonTexture = content.Load<Texture2D>(Paths.TechdemoButton);
        _techDemoButton = new Button(
            techDemoButtonTexture,
            "Start the Game",
            new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionStart), // Position
            defaultSize, // Size
            graphics
        );

        // Initialize the "Achievements" button.
        Texture2D achievementButtonTexture = content.Load<Texture2D>(Paths.AchievementsButton);
        _openAchievementsButton = new Button(
            achievementButtonTexture,
            "achievement",
            new Vector2(
                screenSize.X*0.96f, screenSize.Y*0.07f), // Position in top-right corner.
            new Vector2(screenSize.X*0.07f, screenSize.X*0.07f), // Size
            graphics
        );

        // Initialize the "Options" button.
        Texture2D optionsButtonTexture = content.Load<Texture2D>(Paths.OptionsButton);
        _openOptionsButton = new Button(
            optionsButtonTexture,
            "options",
            new Vector2(
                screenSize.X - AchievementButtonPosition, AchievementButtonPosition), // Position in top-right corner.
            new Vector2(100, 100), // Size
            graphics
        );

        // Initialize the "Resume Game" button.
        Texture2D resumeStartButtonTexture = content.Load<Texture2D>(Paths.ResumeButton);
        _resumeGameButton = new Button(
            resumeStartButtonTexture,
            "Resume",
            new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionResume), // Position
            defaultSize, // Size
            graphics
        );
    }

    /// <summary>
    /// Draws the main menu, including background and buttons.
    /// </summary>
    /// <param name="spriteBatch">SpriteBatch for rendering textures and UI elements.</param>
    /// <param name="screenSize">The dimensions of the screen, used for scaling and positioning elements.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize)
    {
        Vector2 defaultSize = new Vector2(screenSize.X * DefaultSizeX, screenSize.Y * DefaultSizeY);
        spriteBatch.Begin();

        // Calculate scaling factors to ensure the background fills the entire screen and draw the Background.
        float scaleX = screenSize.X / _menuBackground.Width;
        float scaleY = screenSize.Y / _menuBackground.Height;
        
        spriteBatch.Draw(
            _menuBackground,
            new Vector2(0, 0),
            null,
            Color.White,
            0f,
            Vector2.Zero,
            new Vector2(scaleX, scaleY),
            SpriteEffects.None,
            0f
        );

        // Draw the Buttons
        _startGameButton.Draw(spriteBatch,
            new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionStart), defaultSize);
        _resumeGameButton.Draw(spriteBatch,
            new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionResume), defaultSize);
        _openAchievementsButton.Draw(spriteBatch,
            new Vector2(screenSize.X*0.96f, screenSize.Y*0.07f), new Vector2(screenSize.X*0.07f, screenSize.X*0.07f));
        _openOptionsButton.Draw(spriteBatch, 
            new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionOptions), defaultSize);
        _techDemoButton.Draw(spriteBatch,
            new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionTechDemo), defaultSize);
        _quitGameButton.Draw(spriteBatch, new Vector2(screenSize.X * XPosition, screenSize.Y * YPositionQuit), defaultSize);

        spriteBatch.End();
    }

    /// <summary>
    /// Updates the state of the main menu, checking for button clicks.
    /// </summary>
    /// <returns>An enum value indicating the button clicked by the user.</returns>
    public MenuButtonClick Update()
    {
        // Update each button's state to check if it has been clicked.
        _startGameButton.Update();
        _resumeGameButton.Update();
        _openAchievementsButton.Update();
        _openOptionsButton.Update();
        _techDemoButton.Update();
        _quitGameButton.Update();

        // Return appropriate actions based on button clicks.
        if (_startGameButton.IsClicked)
        {
            return MenuButtonClick.startGame;
        }
        if (_resumeGameButton.IsClicked)
        {
            return MenuButtonClick.resumeGame;
        }
        if (_openAchievementsButton.IsClicked)
        {
            return MenuButtonClick.openAchievements;
        }

        if (_openOptionsButton.IsClicked)
        {
            return MenuButtonClick.openOptions;
        }
        if (_techDemoButton.IsClicked)
        {
            return MenuButtonClick.openTechDemo;
        }

        if (_quitGameButton.IsClicked)
        {
            return MenuButtonClick.quitGame;
        }
        
        return MenuButtonClick.stayAtMainMenu;
    }
}
