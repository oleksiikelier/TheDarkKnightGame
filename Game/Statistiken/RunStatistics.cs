using System;
using System.Collections.Generic;

namespace TheDarkKnight.Game.Statistiken;

/// <summary>
///     Tracks all statistics and achievements for the current run.
/// </summary>
public class RunStatistics
{
    // Properties for run statistics.
    public float timeSpent;
    public int roomsCleared;
    public int enemiesKilled;
    public float damageDealt;
    public float  manaSpent;
    public float damageTaken;
    
    // Helper variables for the overall statistics
    public int chestsOpened;
    public int goldCollected;
    public int allyRevived;
    public int runesCollected;

    // Helper variable for the Achievements
    public bool wonThisRun = false;
    public bool boughtPet  = false;
    public bool boughtWeapon = false;
    public bool bringerOfCarnage  = false;
    public bool reapersBestFriend = false;

    private const int _bringerOfCarnageEnemies = 20;
    private const int _bringerOfCarnageTime = 30;
    private const int _reapersBestFriendEnemies = 50;
    private const int _reapersBestFriendTime = 60;
    
    // List to store the timestamps of the last 50 enemy kills
    private List<DateTime> _enemyKillTimestamps = [];
    
    public RunStatistics()
    {
        GameGlobals._runStatistics = this;
    }
    
    /// <summary>
    ///     Updates the time spent in the current run.
    /// </summary>
    /// <param name="deltaTime">Time elapsed since the last update.</param>
    public void UpdateTimeSpent(float deltaTime) => timeSpent += deltaTime;
    
    /// <summary>
    ///     Increments the number of cleared rooms.
    /// </summary>
    public void AddRoomCleared() => roomsCleared++;

    /// <summary>
    ///     Increments the number of enemies killed.
    /// </summary>
    public void AddEnemyKilled()
    {
       enemiesKilled++; 
       
       // Add the current timestamp to the list
       var now = DateTime.Now;
       _enemyKillTimestamps.Add(now);

       // Remove timestamps that are now longer needed
       _enemyKillTimestamps.RemoveAll(timestamp => (now - timestamp).TotalSeconds > _reapersBestFriendTime);
       
       // Check for bringer_of_carnage and the reapers_best_friend achievement
       if (!bringerOfCarnage && _enemyKillTimestamps.Count >= _bringerOfCarnageEnemies)
       {
           var timeSpan = now - _enemyKillTimestamps[^_bringerOfCarnageEnemies];
           if (timeSpan.TotalSeconds <= _bringerOfCarnageTime)
           {
               bringerOfCarnage = true;
           }
       }
       
       if (!reapersBestFriend && _enemyKillTimestamps.Count >= _reapersBestFriendEnemies)
       {
           var timeSpan = now - _enemyKillTimestamps[^_reapersBestFriendEnemies];
           if (timeSpan.TotalSeconds <= _reapersBestFriendTime)
           {
               reapersBestFriend = true;
           }
       }
    }
    
    /// <summary>
    ///     Adds to the total damage dealt.
    /// </summary>
    /// <param name="amount">The amount of damage dealt.</param>
    public void AddDamageDealt(float amount) => damageDealt += amount;
    
    /// <summary>
    ///     Adds to the total mana spent.
    /// </summary>
    /// <param name="amount">The amount of mana spent.</param>
    public void AddManaSpent(float amount) => manaSpent += amount;
    
    /// <summary>
    ///     Adds to the total damage taken.
    /// </summary>
    /// <param name="amount">The amount of damage taken.</param>
    public void AddDamageTaken(float amount) =>  damageTaken += amount;
    
    /// <summary>
    /// Increments the number of chests opened
    /// </summary>
    public void ChestsOpened() => chestsOpened++;
    
    /// <summary>
    /// Increments the number of gold coins collected
    /// </summary>
    public void GoldCollected() => goldCollected++;
    
    /// <summary>
    /// Increments the number of runes collected
    /// </summary>
    public void RunesCollected() => runesCollected++;
    
    /// <summary>
    /// Increments the number of time the Ally was revived
    /// </summary>
    public void AllyRevived() => allyRevived++;
    
    /// <summary>
    /// Call if the game was won. This allows me to unlock certain achievements that are both
    /// run specific and require the game to be won in order to be unlocked
    /// </summary>
    public void RunWon() => wonThisRun = true;
    
}