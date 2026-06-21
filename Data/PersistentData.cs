using TheDarkKnight.Game.Statistiken;

namespace TheDarkKnight.Data;

/// <summary>
/// Used to save/load both OverallStatistics and Achievements to/from a single file
/// </summary>
public class PersistentData
{
        public OverallStatistics overallStatistics;
        public Achievements achievements;
}
