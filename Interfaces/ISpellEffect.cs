using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace TheDarkKnight.Interfaces;

public interface ISpellEffect
{
    public Dictionary<string, int> Effects { get; set; }
    [JsonIgnore]
    public EventHandler<GameTime> SpellEffectAnimation { get; set; }
}