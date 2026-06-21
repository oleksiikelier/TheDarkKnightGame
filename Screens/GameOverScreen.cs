using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Statistiken;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Screens;

public enum GameOverButtonClick
{
    OpenMainMenu = 0,
    StayAtGameOver = 1,
    ResumeGame = 2,
}

/// <summary>
/// Class to represent the winning screen. Displays final run statistics and a quit button.
/// </summary>
public class GameOverScreen
{
    private readonly Button _openMainMenuButton;
    private readonly Button _retryButton;
    private readonly Texture2D _gameOverScreenBackground;

    /// <summary>
    /// Initializes the winning screen, including the quit button and background.
    /// </summary>
    /// <param name="content">Content manager to load textures and assets.</param>
    /// <param name="screenSize">Current size of the game screen (used for positioning).</param>
    /// <param name="graphics">Graphic manager used by the button class.</param>
    public GameOverScreen(ContentManager content, Vector2 screenSize, GraphicManager graphics)
    {

        // Load the background texture for the winning screen.
        _gameOverScreenBackground = content.Load<Texture2D>(Paths.GameOverScreen);
        
        var unneeded = new Vector2(0, 0); // Actual Size, Position determined in the draw calls
        Texture2D quitButtonTexture = content.Load<Texture2D>(Paths.QuitButton);
        Texture2D retryButtonTexture = content.Load<Texture2D>(Paths.RetryButton);
        _openMainMenuButton = new Button(quitButtonTexture, "End", unneeded, unneeded, graphics);
        _retryButton = new Button(retryButtonTexture, "retry", unneeded, unneeded, graphics);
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
        float scaleX = screenSize.X / _gameOverScreenBackground.Width;
        float scaleY = screenSize.Y / _gameOverScreenBackground.Height;

        spriteBatch.Draw(
            _gameOverScreenBackground,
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
        var scaleFactor = screenSize.Y / 750f;
        var statsPosition = new Vector2(screenSize.X * 0.25f, screenSize.Y * 0.5f);
        var nextLine = screenSize.Y * 0.07f;
        var nextColumn = screenSize.X * 0.31f;
        spriteBatch.DrawString(font, $"Time Spent:{statistics.timeSpent:F2}s", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Rooms Cleared:{statistics.roomsCleared}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Enemies Killed:{statistics.enemiesKilled}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y = screenSize.Y * 0.5f;
        statsPosition.X += nextColumn;
        spriteBatch.DrawString(font, $"Damage Dealt:{statistics.damageDealt}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Mana Spent:{statistics.manaSpent}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(font, $"Damage Taken:{statistics.damageTaken}", statsPosition, Color.DarkGray, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);

        // Draw buttons
        _openMainMenuButton.Draw(spriteBatch, new Vector2(screenSize.X * 0.42f, screenSize.Y * 0.74f),
            new Vector2(screenSize.X * 0.15f, screenSize.Y * 0.08f));
        
        _retryButton.Draw(spriteBatch,
            new Vector2(screenSize.X * 0.58f, screenSize.Y * 0.74f),
            new Vector2(screenSize.X * 0.15f, screenSize.Y * 0.08f));
            
        spriteBatch.End();
    }

    /// <summary>
    /// Updates the winning screen, including checking for quit and resume button click.
    /// </summary>
    public GameOverButtonClick Update()
    {
        _openMainMenuButton.Update();
        _retryButton.Update();
        
        if (_openMainMenuButton.IsClicked)
        {
            return GameOverButtonClick.OpenMainMenu;
        }
        
        return _retryButton.IsClicked ? GameOverButtonClick.ResumeGame : GameOverButtonClick.StayAtGameOver;
    }
}
