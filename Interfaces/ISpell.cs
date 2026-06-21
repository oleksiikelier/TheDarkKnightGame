using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Spells.AllySpells;
using TheDarkKnight.Managers;

namespace TheDarkKnight.Interfaces;

public interface ISpell
{
    public float SpellDamage { get; set; }
    public float SpellCooldown { get; set; }

    
    
    public void UpdatePosition(Vector2 position);
    public void UpdateSpiteEffect(SpriteEffects spriteEffect);
    public void TriggerAnimation(object sender, GameTime gameTime);

    public FileBackedTexture2D GetSpellIcon();
    
    public void AddSpellEffect(int ownerId, Vector2 position, int numberOfEffects, SpellEffects spellEffectType)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(ownerId) as ISpellEffect;
        
        owner!.Effects.Clear();
        owner!.SpellEffectAnimation = null;
        
        for (var i = 0; i < numberOfEffects; i++)
        {
            SpellEffect spellEffect = new SpellEffect(spellEffectType);
            
            var offsetToCenter = (spellEffectType == SpellEffects.Ice) 
                ? IceSpikesSpellData.OffsetForAfterEffect 
                : HolySwordsSpellData.OffsetForAfterEffect;
            
            spellEffect.SetGameObjectInitialPosition(
                GameObjectsSpawnerManager.GetSpawnPointAroundTheOrigin(position + offsetToCenter, 100)
            );

            var effectHitboxSize = (spellEffectType == SpellEffects.Ice)
                ? IceSpikesSpellData.AfterEffectHitboxSize
                : HolySwordsSpellData.AfterEffectHitboxSize;
            
            var attackOffset = (spellEffectType == SpellEffects.Ice)
                ? new Point(64, 48)
                : new Point(96, 48);
            
            spellEffect.SetNewAttackOffset(attackOffset);

            spellEffect.SetNewAttackHitbox(
                new Rectangle(
                    spellEffect._position.ToPoint(),
                    effectHitboxSize
                )
            );
            
            GameGlobals._gameObjectManager.AddGameObject(spellEffect);
            
            owner!.Effects.TryAdd("spell_effect_" + i, spellEffect._id);
            owner!.SpellEffectAnimation += spellEffect.TriggerAnimation;   
        }
    }


}