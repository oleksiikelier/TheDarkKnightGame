using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Statistiken;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Screens;

public enum WinningButtonClick
{
    OpenMainMenu = 0,
    StayAtWinning = 1,
}

/// <summary>
/// Class to represent the winning screen. Displays final run statistics and a quit button.
/// </summary>
public class WinningScreen
{
    private readonly Button _openMainMenuButton;
    private readonly Texture2D _winningScreenBackground;

    /// <summary>
    /// Initializes the winning screen, including the quit button and background.
    /// </summary>
    /// <param name="content">Content manager to load textures and assets.</param>
    /// <param name="screenSize">Current size of the game screen (used for positioning).</param>
    /// <param name="graphics">Graphic manager used by the button class.</param>
    public WinningScreen(ContentManager content, Vector2 screenSize, GraphicManager graphics)
    {

        // Load the background texture for the winning screen.
        _winningScreenBackground = content.Load<Texture2D>(Paths.WinningScreen);

        // Initialize the Open Main Menu button.
        Vector2 defaultSizeQuitButton = new Vector2(screenSize.X * 0.15f, screenSize.Y * 0.08f);
        Texture2D quitButtonTexture = content.Load<Texture2D>(Paths.QuitButton);
        _openMainMenuButton = new Button(
            quitButtonTexture,
            "End",
            new Vector2(screenSize.X * 0.5f, screenSize.Y * 0.74f), // Position
            defaultSizeQuitButton, // Size
            graphics);
    }

    /// <summary>
    /// Draws the winning screen, including its background, button, and run statistics.
    /// </summary>
    /// <param name="spriteBatch">Sprite batch used for drawing textures and text.</param>
    /// <param name="screenSize">Current size of the game screen (used for scaling).</param>
    /// <param name="statistics">Object containing player statistics to display.</param>
    /// <param name="font">Font used to render the statistics text.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize, RunStatistics statistics, SpriteFont font)
    {
        spriteBatch.Begin();

        // Scale the background to fill the screen.
        float scaleX = screenSize.X / _winningScreenBackground.Width;
        float scaleY = screenSize.Y / _winningScreenBackground.Height;

        spriteBatch.Draw(
            _winningScreenBackground,
            new Vector2(0, 0),
            null,
            Color.White,
            0f,
            Vector2.Zero,
            new Vector2(scaleX, scaleY),
            SpriteEffects.None,
            0f
        );

        // Draw the run statistics.
        float scaleFactor = screenSize.Y / 500f; // 1080 als Referenzhöhe, kann angepasst werden
        var statsPosition = new Vector2(screenSize.X * 0.24f, screenSize.Y * 0.4f);
        float nextLine = screenSize.Y * 0.09f;
        float nextCollumn = screenSize.X * 0.33f;
        spriteBatch.DrawString(font, $"Time Spent: {statistics.timeSpent:F2} seconds", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Rooms Cleared: {statistics.roomsCleared}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Enemies Killed: {statistics.enemiesKilled}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y = screenSize.Y * 0.4f;
        statsPosition.X += nextCollumn;
        spriteBatch.DrawString(font, $"Damage Dealt: {statistics.damageDealt}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Mana Spent: {statistics.manaSpent}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Damage Taken: {statistics.damageTaken}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);

        // Draw the quit button.
        _openMainMenuButton.Draw(spriteBatch, new Vector2(screenSize.X * 0.5f, screenSize.Y * 0.74f),
            new Vector2(screenSize.X * 0.15f, screenSize.Y * 0.08f));

        spriteBatch.End();
    }

    /// <summary>
    /// Updates the winning screen, including checking for quit button click.
    /// </summary>
    /// <returns>True if the quit button is clicked, false otherwise.</returns>
    public WinningButtonClick Update()
    {
        _openMainMenuButton.Update();
        
        if (_openMainMenuButton.IsClicked)
        {
            return WinningButtonClick.OpenMainMenu;
        }

        // Check if the quit button is clicked.
        return WinningButtonClick.StayAtWinning;
    }
}
