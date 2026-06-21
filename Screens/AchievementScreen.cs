using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Data;
using TheDarkKnight.Game.Statistiken;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Screens;

/// <summary>
/// Enumeration to represent the actions triggered by Achievement Screen buttons.
/// </summary>
public enum AchievementsButtonClick
{
    openMainMenu = 0,
    stayAtAchievements = 1,
}

/// <summary>
/// Represents the Achievements Screen, used to display and update all UI elements related to achievements.
/// </summary>
public class AchievementScreen
{
    private readonly Button _openMainMenuButton;
    private readonly Texture2D _achievementsBackground;
    
    private const float _defaultSizeX = 0.13f;
    private const float _defaultSizeY = 0.09f;
    
    private readonly Dictionary<string, Texture2D> _achievementTextures;

    // Load them so we don't have to make a game for getting the achievements;
    private Achievements _achievements;
    private OverallStatistics _overallStatistics;
    
    /// <summary>
    /// Initializes the Achievements Screen with its background and UI elements.
    /// </summary>
    /// <param name="content">Content manager for loading assets.</param>
    /// <param name="screenSize">ScreenSize for Scaling.</param>
    /// <param name="graphics">graphic manager used by the button class.</param>
    public AchievementScreen(ContentManager content, Vector2 screenSize, GraphicManager graphics)
    {
        Vector2  defaultSize = new Vector2(screenSize.X * _defaultSizeX, screenSize.Y * _defaultSizeY);
        
        // Load the background texture for the achievements screen.
        _achievementsBackground = content.Load<Texture2D>(Paths.AchievementsScreen);
        
        // Load and initialize the button to return to the main menu.
        Texture2D achievementButtonTexture = content.Load<Texture2D>(Paths.AchievementsButton);
        _openMainMenuButton = new Button(
            achievementButtonTexture,
            "achievement",
            new Vector2(screenSize.X*0.96f, screenSize.Y*0.07f), // Position
            new Vector2(screenSize.X*0.07f, screenSize.X*0.07f), // Size
            graphics);
        
        if (FileManager.DoesFileExist(Path.Combine(Paths.SavesFolder, Paths.PersistentSaveFile))){
            var persistentData = FileManager.ReadAndDeserialize<PersistentData>(
                Path.Combine(Paths.SavesFolder, Paths.PersistentSaveFile));
            _overallStatistics = persistentData.overallStatistics;
            _achievements = persistentData.achievements;
        } else {
            Console.WriteLine("No Achievements exist yet!");
            _overallStatistics = new OverallStatistics();
            _achievements = new Achievements();
        }

        //Achievement emblems
        var achievementsCleaner = content.Load<Texture2D>(Paths.AchievementsCleaner);
         var aSwordIsAllINeed = content.Load<Texture2D>(Paths.ASwordIsAllINeed);
         var bringerOfCarnage = content.Load<Texture2D>(Paths.BringerOfCarnage);
         var cuteLittlePet = content.Load<Texture2D>(Paths.CuteLittlePet);
         var legendaryRescuer = content.Load<Texture2D>(Paths.LegendaryRescuer);
         var lightningRescue = content.Load<Texture2D>(Paths.LightningRescue);
         var massacre = content.Load<Texture2D>(Paths.Massacre);
         var noviceMisstep = content.Load<Texture2D>(Paths.NoviceMisstep);
         var reapersBestFriend = content.Load<Texture2D>(Paths.ReapersBestFriend);
         var resilientAdventurer = content.Load<Texture2D>(Paths.ResilientAdventurer);
         var seasonedSavior = content.Load<Texture2D>(Paths.SeasonedSavior);
         var slaughterSpree = content.Load<Texture2D>(Paths.SlaughterSpree);
         var speedySavior = content.Load<Texture2D>(Paths.SpeedySavior);
         var swiftDeliverance = content.Load<Texture2D>(Paths.SwiftDeliverance);
         var theHerosPromise = content.Load<Texture2D>(Paths.TheHerosPromise);
         var totalAnnihilation = content.Load<Texture2D>(Paths.TotalAnnihilation);
         var unscathedVictory = content.Load<Texture2D>(Paths.UnscathedVictory);
         
         _achievementTextures = new Dictionary<string, Texture2D>
         {
             { "Seasoned Savior", seasonedSavior },
             { "Bringer of Carnage", bringerOfCarnage },
             { "Cute little pet", cuteLittlePet },
             { "Legendary Rescuer", legendaryRescuer },
             { "Lightning Rescue", lightningRescue },
             { "Massacre", massacre },
             { "Novice Misstep", noviceMisstep },
             { "Reapers best friend", reapersBestFriend },
             { "Resilient Adventurer", resilientAdventurer },
             { "Slaughter Spree", slaughterSpree },
             { "Speedy Savior", speedySavior },
             { "Swift Deliverance", swiftDeliverance },
             { "The Heros Promise", theHerosPromise },
             { "Total Annihilation", totalAnnihilation },
             { "Unscathed Victory", unscathedVictory },
             { "A sword is all I need", aSwordIsAllINeed },
             { "Achievements Cleaner", achievementsCleaner}
         };
    }

    /// <summary>
    /// Draws the achievements screen, including background, statistics, and achievements list.
    /// </summary>
    /// <param name="spriteBatch">Sprite batch used for drawing textures and text.</param>
    /// <param name="screenSize">The current size of the game screen, used for scaling.</param>
    /// <param name="statistics">Overall statistics object containing player progress data.</param>
    /// <param name="achievements">Achievements object containing the unlocked and total achievements.</param>
    /// <param name="font">Font used to render text.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize, SpriteFont font, Achievements achievements = null, OverallStatistics statistics = null)
    {   
        // Only Optionally require Achievements and statistics, else use the stuff loaded from the savefile.
        if (achievements is not null) {
            _achievements = achievements;
        }
        if (statistics is not null) {
            _overallStatistics = statistics;
        }
        
        spriteBatch.Begin();

        // Calculate scaling factors to ensure the background fills the entire screen and draw the Background.
        float scaleX = screenSize.X / _achievementsBackground.Width;
        float scaleY = screenSize.Y / _achievementsBackground.Height;

        spriteBatch.Draw(
            _achievementsBackground,
            new Vector2(0, 0),
            null,
            Color.White,
            0f,
            Vector2.Zero,
            new Vector2(scaleX, scaleY),
            SpriteEffects.None,
            0f
        );

        // Draw the button to return to the main menu.
        _openMainMenuButton.Draw(
            spriteBatch,
            new Vector2(screenSize.X*0.96f, screenSize.Y*0.07f),
            new Vector2(screenSize.X*0.07f, screenSize.X*0.07f));
        
        float scaleFactor = screenSize.Y / 850f; // 1080 als Referenzhöhe, kann angepasst werden
        var statsPosition = new Vector2(screenSize.X*0.11f, screenSize.Y*0.765f);
        float nextLine = screenSize.Y * 0.062f;
        float nextColumn = screenSize.X * 0.3f;
        
        // Display player statistics on the screen.
        spriteBatch.DrawString(
            font,
            $"Runs Attempted: {_overallStatistics.runsAttempted}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(
            font,
            $"Runs Won: {_overallStatistics.runsWon}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(
            font,
            $"Lifetime Rooms Cleared: {_overallStatistics.lifetimeRoomsCleared}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y -= nextLine+nextLine;
        statsPosition.X += nextColumn;
        spriteBatch.DrawString(
            font,
            $"Lifetime Kills: {_overallStatistics.lifetimeKills}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(
            font,
            $"Lifetime Runes Collected: {_overallStatistics.lifetimeRunesCollected}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(
            font,
            $"Lifetime Gold Collected: {_overallStatistics.lifetimeGoldCollected}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y -= nextLine+nextLine;
        statsPosition.X += nextColumn;
        spriteBatch.DrawString(
            font,
            $"Lifetime Gold Record: {_overallStatistics.lifetimeGoldRecord}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(
            font,
            $"Lifetime Chests Opened: {_overallStatistics.lifetimeChestsOpenedRecord}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        statsPosition.Y += nextLine;
        spriteBatch.DrawString(
            font,
            $"Lifetime Ally Revival Record: {_overallStatistics.lifetimeAllyRevivalRecord}",
            statsPosition, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
        
        // Display the achievements
        
        // Define grid layout parameters
        float startX = screenSize.X * 0.075f;
        float startY = screenSize.Y * 0.2f;
        float nextAchievementColumn = screenSize.X * 0.061f;
        float nextAchievementRow = screenSize.Y * 0.03f;
        float iconWidth = screenSize.X * 0.24f;
        float iconHeight = screenSize.Y * 0.11f;

        // Definiere die Positionen und Hierarchien der Achievements
        var achievementPositions = new Dictionary<string, (int col, int row, string[] hierarchy)>
        {
            // Column 0 (left)
            { "The Heros Promise", (0, 0, new[] { "The Heros Promise", "Seasoned Savior", "Legendary Rescuer" }) },
            { "Bringer of Carnage", (0, 1, new[] { "Bringer of Carnage", "Reapers best friend" }) },
            { "Unscathed Victory", (0, 2, new[] { "Unscathed Victory" }) },

            // Column 1 (middle)
            { "Speedy Savior", (1, 0, new[] { "Speedy Savior", "Swift Deliverance", "Lightning Rescue" }) },
            { "Novice Misstep", (1, 1, new[] { "Novice Misstep", "Resilient Adventurer" }) },
            { "Cute little pet", (1, 2, new[] { "Cute little pet" }) },

            // Column 2 (right)
            { "Slaughter Spree", (2, 0, new[] { "Slaughter Spree", "Massacre", "Total Annihilation" }) },
            { "A sword is all I need", (2, 1, new[] { "A sword is all I need" }) },
            { "Achievements Cleaner", (2, 2, new[] { "Achievements Cleaner" }) }
        };

        // Zeichne jedes Achievement basierend auf der Hierarchie
        foreach (var entry in achievementPositions)
        {
            var (col, row, hierarchy) = entry.Value;
            
            // Finde das höchste freigeschaltete Achievement in der Hierarchie
            Texture2D textureToDraw = null;
            foreach (var achievementName in hierarchy)
            {
                if (_achievements.UnlockedAchievements.Contains(achievementName) && 
                    _achievementTextures.TryGetValue(achievementName, out var tex))
                {
                    textureToDraw = tex;
                }
            }

            // Berechne Position
            float posX = startX + (col * (iconWidth + nextAchievementColumn));
            float posY = startY + (row * (iconHeight + nextAchievementRow));

            // Zeichne das Achievement (falls gefunden)
            if (textureToDraw != null)
            {
                spriteBatch.Draw(
                    textureToDraw,
                    new Rectangle((int)posX, (int)posY, (int)iconWidth, (int)iconHeight),
                    Color.White
                );
            }
        }

        spriteBatch.End();
    }

    /// <summary>
    /// Updates the state of the achievements screen, including checking for button clicks.
    /// </summary>
    /// <returns>A value from the AchievementsButtonClick enum indicating the selected action.</returns>
    public AchievementsButtonClick Update()
    {
        _openMainMenuButton.Update();
        // If the main menu button is clicked, return the corresponding value.
        // If no button is clicked, stay on the achievements screen.
        return _openMainMenuButton.IsClicked ? AchievementsButtonClick.openMainMenu :
            AchievementsButtonClick.stayAtAchievements;
    }
}