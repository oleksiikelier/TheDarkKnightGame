using Microsoft.Xna.Framework;
namespace TheDarkKnight.Interfaces;

public interface IDamageable
{
    public void TriggerDamageAnimation(GameTime gameTime);
    public void TakeDamage(float damage);
}
