using System.Collections.Generic;
using TheDarkKnight.Game.Statistiken;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Data;

/// <summary>
/// Used to save/load both RunStatistics and GameObjects to/from a single file
/// </summary>
public class RunSpecificData
{
    public RunStatistics runStatistics;
    public List<GameObject> coreGameObjects;
}