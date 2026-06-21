using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Items.ItemEffects;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Items;

public class Item : GameObject {
    public ItemData _itemData {get; set;}
    public event EventHandler<GameTime> AnimationEffect;
    public Dictionary<string, int> Effects = [];

    [JsonConstructor]
    public Item() {}

    public Item(ItemData itemData, Vector2 startPosition) : base(startPosition)
    {
        _objectType = GameObjectType.Item;
        _itemData = itemData;
    }
    
    public void AddEffect(GameObject effect, string effectName)
    {
        Effects = new Dictionary<string, int>();
        Effects.TryAdd(effectName, effect._id);
        AnimationEffect += (effect as ExplosionEffect)!.TriggerAnimation;
    }

    public void TriggerAnimationEffect(GameTime gameTime)
    {
        AnimationEffect?.Invoke(this, gameTime);
    }

    public override void OnReload()
    {
        foreach (var effect in Effects) {
            AnimationEffect += (GameGlobals._gameObjectManager.GetGameObjectById(effect.Value) as ExplosionEffect)!.TriggerAnimation;
        }
    }
}


