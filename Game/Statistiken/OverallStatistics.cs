

namespace TheDarkKnight.Game.Statistiken;

public class OverallStatistics
{
    public OverallStatistics()
    {
        GameGlobals._overallStatistics = this;
    }
    
    // statistics
    public int runsAttempted;
    public int runsWon;

    public int lifetimeRoomsCleared;
    public int lifetimeKills;
    public int lifetimeRunesCollected;
    public int lifetimeGoldCollected;
    
    // records
    public int lifetimeGoldRecord;
    public int lifetimeChestsOpenedRecord;
    public int lifetimeAllyRevivalRecord;
    
    // helpers for the achievements
    public int lifetimeDeaths;
    
    /// <summary>
    /// Increment the number of runs attempted
    /// </summary>
    public void RunAttempted() => runsAttempted++;

    /// <summary>
    /// Increment the number of runs won
    /// </summary>
    public void RunWon() =>  runsWon++;
    
    /// <summary>
    /// Increment the number of deaths
    /// </summary>
    public void RunLost() => lifetimeDeaths++;
    
    public void Update(RunStatistics runStatistics)
    {
        lifetimeKills += runStatistics.enemiesKilled;
        lifetimeRoomsCleared += runStatistics.roomsCleared;
        lifetimeGoldCollected += runStatistics.goldCollected;
        lifetimeRunesCollected += runStatistics.runesCollected;

        if (lifetimeGoldRecord < runStatistics.goldCollected)
        {
            lifetimeGoldRecord = runStatistics.goldCollected;
        }

        if (lifetimeChestsOpenedRecord < runStatistics.chestsOpened)
        {
            lifetimeChestsOpenedRecord = runStatistics.chestsOpened;
        }

        if (lifetimeAllyRevivalRecord < runStatistics.allyRevived)
        {
            lifetimeAllyRevivalRecord = runStatistics.allyRevived;
        }
    }

    public void Reset()
    {
    runsAttempted = 0;
    runsWon = 0;
    lifetimeRoomsCleared = 0;
    lifetimeKills = 0;
    lifetimeRunesCollected = 0;
    lifetimeGoldCollected = 0;
    lifetimeGoldRecord = 0;
    lifetimeChestsOpenedRecord = 0;
    lifetimeAllyRevivalRecord = 0;
    lifetimeDeaths = 0;
    }
}
