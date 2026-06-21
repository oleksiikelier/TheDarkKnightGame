using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Enemies;


namespace TheDarkKnight.Interfaces;

public interface IDamageDealer
{

    public void DealDamageToAll(float damage, Rectangle damageHitbox, float searchRadius)
    {
        var gameObjects =
            GameGlobals._gameObjectManager.GetObjectsInRadius(damageHitbox.Location.ToVector2(), searchRadius);

        foreach (var gameObject in gameObjects)
        {
            if (gameObject is IDamageable damageable && gameObject.GetSpriteHitbox().Intersects(damageHitbox))
            {
                damageable.TakeDamage(damage);
                damageable.TriggerDamageAnimation(GameGlobals._gameTime);
            }
        }
    }
    
    public void DealDamageToCharacters(float damage, Rectangle damageHitbox)
    {
        var characters = new[]
        {
            GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId),
            GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId),
            GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)
        };

        foreach (var character in characters)
        {
            if (character.GetSpriteHitbox().Intersects(damageHitbox) && character._isActive)
            {
                (character as IDamageable)!.TriggerDamageAnimation(GameGlobals._gameTime);
                (character as IDamageable)!.TakeDamage(damage);
            }
        }
    }

    public void DealDamageToEnemies(float damage, Rectangle damageHitbox, float searchRadius)
    {
        var objects = GameGlobals._gameObjectManager.GetObjectsInRadius(damageHitbox.Location.ToVector2(), searchRadius);

        foreach (var obj in objects)
        {
            if (obj is Enemy enemy && enemy.GetSpriteHitbox().Intersects(damageHitbox))
            {
                enemy.TakeDamage(damage);
                enemy.TriggerDamageAnimation(GameGlobals._gameTime);
            }
        }
    }
}