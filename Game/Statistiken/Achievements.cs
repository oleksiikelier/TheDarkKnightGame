using System;
using System.Collections.Generic;
using System.Linq;

namespace TheDarkKnight.Game.Statistiken;

public class Achievements
{
    public HashSet<string> UnlockedAchievements = [];
    
    private readonly HashSet<string> AllAchievements =
    [
        "The Heros Promise",
        "Seasoned Savior",
        "Legendary Rescuer",
        "Speedy Savior",
        "Swift Deliverance",
        "Lightning Rescue",
        "Slaughter Spree",
        "Massacre",
        "Total Annihilation",
        "Bringer of Carnage",
        "Reapers best friend",
        "Novice Misstep",
        "Resilient Adventurer",
        "Unscathed Victory",
        "Cute little pet",
        "A sword is all I need",
        "Achievements Cleaner"
    ];
    
    public Achievements()
    {
        GameGlobals._achievements = this;
    }
    
    // Method to check and update achievements
    public void Update(OverallStatistics overall, RunStatistics run, bool cheat = false)
    {
        if (overall.runsWon >= 1) Unlock("The Heros Promise");
        if (overall.runsWon >= 5) Unlock("Seasoned Savior");
        if (overall.runsWon >= 10) Unlock("Legendary Rescuer");
        if (overall.lifetimeKills >= 2000) Unlock("Slaughter Spree");
        if (overall.lifetimeKills >= 4000) Unlock("Massacre");
        if (overall.lifetimeKills >= 10000) Unlock("Total Annihilation");
        if (overall.lifetimeDeaths >= 1) Unlock("Novice Misstep");
        if (overall.lifetimeDeaths >= 10) Unlock("Resilient Adventurer");
        
        if(run.reapersBestFriend) Unlock("Reapers best friend");
        if (run.bringerOfCarnage) Unlock("Bringer of Carnage");
        if (run.boughtPet) Unlock("Cute little pet");
        
        if (run.wonThisRun)
        {
            if (run.timeSpent < 3600f) Unlock("Speedy Savior");
            if (run.timeSpent < 1800f) Unlock("Swift Deliverance");
            if (run.timeSpent < 900f) Unlock("Lightning Rescue");
            if (run.damageTaken == 0) Unlock("Unscathed Victory");
            if (!run.boughtWeapon) Unlock("A sword is all I need");
        }
        
        
        // Prüfe, ob alle Achievements außer "Achievements Cleaner" freigeschaltet sind
        var allAchievementsExceptCleaner = new HashSet<string>(AllAchievements);
        allAchievementsExceptCleaner.Remove("Achievements Cleaner");

        if (allAchievementsExceptCleaner.All(a => UnlockedAchievements.Contains(a)))
        {
            Unlock("Achievements Cleaner");
        }
        
        if (!cheat) return;
        foreach(var achievement in AllAchievements) Unlock(achievement);
    }

    public void AddDebugOptions()
    {
        GameGlobals._debugConsole.Add(
            "AllAchievements", "Unlocks all Achievements", UnlockAllAchievements);
        GameGlobals._debugConsole.Add(
            "NoAchievements", "Locks all Achievements", ResetAchievements);
    }

    // Helper method to unlock an achievement
    private void Unlock(string achievement)
    {
        // returns if the achievement was already added before
        if (!UnlockedAchievements.Add(achievement)) return;
        Console.WriteLine($"Achievement Unlocked: {achievement}");
    }

    /// <summary>
    /// Resets all Achievements
    /// </summary>
    private void ResetAchievements()
    {
        UnlockedAchievements = [];
        // Some achievements will just re-unlock in the Update Function,
        // because overall Statistics store the condition needed to unlock them
        // We have to reset it too if we want to make sure that the Achievements stay locked until the player completes the conditions again
        GameGlobals._overallStatistics.Reset();
    }

    private void UnlockAllAchievements()
    {
        foreach(var achievement in AllAchievements) Unlock(achievement);
    }
}
