using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Statistiken;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Screens;

/// <summary>
/// Enumeration to represent the actions triggered by pause menu buttons.
/// </summary>
public enum PauseButtonClick
{
    openMainMenu = 0,
    resumeGame = 1,
    openOptionsMenu = 3,
    stayAtPause = 2
}

/// <summary>
/// Class to represent the Pause Menu. Used to draw and update every UI Element of the Pause Menu
/// </summary>
public class PauseMenu
{
    private readonly Button _openMainMenuButton;
    private readonly Button _openOptionsMenuButton;
    private readonly Button _resumeGameButton;
    private readonly Texture2D _pauseBackground;

    /// <summary>
    /// Initializes the pause menu, including its buttons and background texture.
    /// </summary>
    /// <param name="content">Content manager to load textures and assets.</param>
    /// <param name="graphicsDevice">Graphics device manager for rendering purposes.</param>
    /// <param name="graphics">graphic manager used by the button class.</param>
    public PauseMenu(ContentManager content, Vector2 screenSize, GraphicManager graphics)
    {
        Vector2  defaultSizeQuitButton = new Vector2(screenSize.X * 0.2f, screenSize.Y *  0.11f);
        Vector2 defaultSizeOptionsButton = new Vector2(screenSize.X * 0.06f, screenSize.X * 0.06f);
        Vector2  defaultSizeResumeButton = new Vector2(screenSize.X * 0.18f, screenSize.Y *  0.08f);
        // Load the background texture for the pause screen.
        _pauseBackground = content.Load<Texture2D>(Paths.PauseScreen);

        
        // Load and initialize the "Resume Game" button.
        Texture2D resumeInPauseButtonTexture = content.Load<Texture2D>(Paths.PauseResumeButton);
        _resumeGameButton = new Button(
            resumeInPauseButtonTexture,
            "Resume",
            new Vector2(screenSize.X * 0.415f, screenSize.Y * 0.74f), // Position
            defaultSizeResumeButton, // Size
            graphics);
        
        // Load and initialize the "Open Main Menu" button.
        Texture2D endInPauseButtonTexture = content.Load<Texture2D>(Paths.PauseQuitButton);
        _openMainMenuButton = new Button(
            endInPauseButtonTexture,
            "End",
            new Vector2(screenSize.X * 0.60f, screenSize.Y * 0.75f), // Position
            defaultSizeQuitButton, // Size
            graphics);
        
        Texture2D openOptionsMenuButtonTexture = content.Load<Texture2D>(Paths.OptionsGear);
        _openOptionsMenuButton = new Button(
            openOptionsMenuButtonTexture,
            "OpenOptionsMenu",
            new Vector2(screenSize.X * 0.93f, screenSize.Y * 0.12f), // Position
            defaultSizeOptionsButton, // Size
            graphics);
    }

    /// <summary>
    /// Draws the pause menu, including its background, buttons, and player statistics.
    /// </summary>
    /// <param name="spriteBatch">Sprite batch used for drawing textures and text.</param>
    /// <param name="screenSize">Current size of the game screen (used for scaling).</param>
    /// <param name="statistics">Object containing player statistics to display.</param>
    /// <param name="font">Font used to render the statistics text.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize, RunStatistics statistics, SpriteFont font)
    {
        spriteBatch.Begin();

        // Calculate scaling factors to ensure the background fills the entire screen and draw the Background.
        float scaleX = screenSize.X / _pauseBackground.Width;
        float scaleY = screenSize.Y / _pauseBackground.Height;
        
        spriteBatch.Draw(
            _pauseBackground,
            new Vector2(0, 0),
            null,
            Color.White,
            0f,
            Vector2.Zero,
            new Vector2(scaleX, scaleY),
            SpriteEffects.None,
            0f
        );

        // Draw the buttons on the pause menu.
        _resumeGameButton.Draw(spriteBatch, new Vector2(screenSize.X * 0.415f, screenSize.Y * 0.74f),
            new Vector2(screenSize.X * 0.18f, screenSize.Y *  0.08f));
        _openMainMenuButton.Draw(spriteBatch,
            new Vector2(screenSize.X * 0.60f, screenSize.Y * 0.75f), new Vector2(screenSize.X * 0.2f, screenSize.Y *  0.11f));
        _openOptionsMenuButton.Draw(spriteBatch, new Vector2(screenSize.X * 0.93f, screenSize.Y * 0.12f),
            new Vector2(screenSize.X * 0.06f, screenSize.X * 0.06f));
        
        // Draw the player statistics
        float scaleFactor = screenSize.Y / 500f;
        var statsPosition = new Vector2(screenSize.X*0.36f, screenSize.Y*0.32f);
        float nextLine = screenSize.Y*0.06f;
        spriteBatch.DrawString(font, $"Time Spent: {statistics.timeSpent:F2} seconds", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Rooms Cleared: {statistics.roomsCleared}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Enemies Killed: {statistics.enemiesKilled}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Damage Dealt: {statistics.damageDealt}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Mana Spent: {statistics.manaSpent}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Damage Taken: {statistics.damageTaken}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);

        spriteBatch.End();
    }
    
    /// <summary>
    /// Updates the state of the pause menu, including checking for button clicks.
    /// </summary>
    /// <returns>A value from the PauseButtonClick enum indicating the selected action.</returns>
    public PauseButtonClick Update()
    {
        // Update the state of both buttons to detect clicks.
        _resumeGameButton.Update();
        _openMainMenuButton.Update();
        _openOptionsMenuButton.Update();
        
        if (_openMainMenuButton.IsClicked)
        {
            return PauseButtonClick.openMainMenu;
        }
        
        if (_resumeGameButton.IsClicked)
        {
            return PauseButtonClick.resumeGame;
        }

        if (_openOptionsMenuButton.IsClicked)
        {
            return PauseButtonClick.openOptionsMenu;
        }

        // If no button is clicked, remain in the pause menu.
        return PauseButtonClick.stayAtPause;
    }
}
