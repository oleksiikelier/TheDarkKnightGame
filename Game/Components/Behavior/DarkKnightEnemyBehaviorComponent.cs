using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Behavior;

public class DarkKnightEnemyBehaviorComponent : GameObjectComponent
{
    private readonly Vector2 _offset = new(110, 160);
    
    private readonly List<ItemSubType> _runes = 
        [ItemSubType.SpiritRune, ItemSubType.FrostRune, ItemSubType.WindRune, ItemSubType.ArcaneRune, ItemSubType.VitalityRune];
    
    [JsonConstructor]
    public DarkKnightEnemyBehaviorComponent()
    {
        _type = GameObjectComponentType.BreakableWallBehaivorComponent;
    }
    
    public override void Initialize()
    {
    }
    
    public override void Update(GameTime gameTime, string memberName = "")
    {
        
    }

    public override void Draw(GameTime gameTime)
    {
        
    }
    
    /// <summary>
    /// Spawn Items at the owner position
    /// </summary>
    public void SpawnItem()
    {
        var pos = GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._position + _offset;
        var rand = new Random();
        
        // Spawn one key
        var key = ItemSpawner.CreateKey(pos);
        GameGlobals._gameObjectManager.AddGameObject(key);
        
        // Spawn one rune
        var runeSubType = _runes[rand.Next(_runes.Count)];
        var rune = ItemSpawner.CreateByType(runeSubType, pos + ItemSpawner.offsets[2]);
        GameGlobals._gameObjectManager.AddGameObject(rune);
        
        // Check if another rune should be spawned (50% chance)
        if (rand.Next(0, 2) != 0) return;
        var runeSubType2 = _runes[rand.Next(_runes.Count)];
        var rune2 = ItemSpawner.CreateByType(runeSubType2, pos - ItemSpawner.offsets[2]);
        GameGlobals._gameObjectManager.AddGameObject(rune2);
        
    }
}