using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Managers;

public enum HitBoxSide
{
    Top,
    Bottom,
    Left,
    Right,
    None
}

/// <summary>
/// handles collision detection and response for a game object.
/// Checks for collisions between the owning game object and other collidable objects in the game world,
/// and updates the velocity of the owning game object as appropriate when collisions occur.
/// </summary>
public static class CollisionManager
{
    /// <summary>
    /// Checks for collisions between the <see cref="owner"/> and other collidable objects.
    /// If a collision is detected, the owner's velocity is updated to reflect the collision response.
    /// </summary>
    /// <param name="owner">The <see cref="GameObject"/> that is performing the collision check.</param>
    /// <param name="gameTime">Current game time. Needed in order to trigger some animations.</param>
    public static void Update(GameObject owner, GameTime gameTime)
    {
        Rectangle hitbox = owner.GetSpriteHitbox();
            
        // Retrieve all game objects in the area
        // TODO: Not Sure if the Search Area is Big enough or not for all cases.
        List<GameObject> objects = GameGlobals._gameObjectManager.GetObjectsInRadius(owner.GetSpatialHashPosition(), 96f);
        
        foreach (GameObject obj in objects)
        {
            if (obj._id == owner._id)
            {
                continue; // No collision check if owner and obj are the same.
            }

            switch (obj)
            {
                case Enemy enemy when !enemy.State.IsDead():
                {
                    // Handle collision with an enemy if it's alive
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, enemy.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                    
                case PlayerCharacter player:
                {
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, player.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                case Ally ally:
                {
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, ally.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                case Pet pet:
                {
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, pet.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                case Chest chest:
                {
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, chest.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                case WoodenBox woodenBox when obj._isActive:
                {
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, woodenBox.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                case WoodenBarrel woodenBarrel when obj._isActive:
                {
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, woodenBarrel.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                case PressurePlate pressurePlate:
                {
                    if (owner.GetSpriteHitbox().Intersects(pressurePlate.GetAttackHitbox()))
                    {
                        pressurePlate.TriggerAnimation(gameTime);
                    }
                    break;
                }
                case EnchantingSphereSpell enchantingSphereSpell:
                {
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, enchantingSphereSpell.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                case Merchant merchant:
                {
                    HitBoxSide collisionDirection = DetermineCollisionDirection(hitbox, merchant.GetSpriteHitbox());
                    HandleCollision(collisionDirection, owner);
                    break;
                }
                
            }
        }
    }

    /// <summary>
    /// Resolves the collision between the specified game object and another object based on the direction of the collision.
    /// </summary>
    /// <param name="hitBoxSide">The side of the game object's hitbox that was involved in the collision.</param>
    /// <param name="gameObject">The <see cref="GameObject"/> whose collision response is being handled.</param>
    public static void HandleCollision(HitBoxSide hitBoxSide, GameObject gameObject)
    {
        Vector2 velocity = gameObject._velocity;
            
        if (hitBoxSide == HitBoxSide.Top && velocity.Y < 0 || hitBoxSide == HitBoxSide.Bottom && velocity.Y > 0)
        {
            gameObject._velocity = new Vector2(gameObject._velocity.X, 0);
        }
            
        else if (hitBoxSide == HitBoxSide.Left && velocity.X < 0 || hitBoxSide == HitBoxSide.Right && velocity.X > 0)
        {
            gameObject._velocity = new Vector2(0, gameObject._velocity.Y);
        }
    }
        
    /// <summary>
    /// Resolves the collision between the specified game object and another object based on the direction of the collision.
    /// </summary>
    /// <param name="hitBoxSide">The side of the game object's hitbox that was involved in the collision</param>
    /// <param name="gameObject">The <see cref="GameObject"/> whose collision response is being handled.</param>
    public static void HandleCollisionNoVelocityCheck(HitBoxSide hitBoxSide, GameObject gameObject)
    {
        if (hitBoxSide == HitBoxSide.Top)
        {
            gameObject._position = new Vector2(gameObject._position.X, gameObject._position.Y + 1);
            gameObject._velocity = new Vector2(gameObject._velocity.X, 0);
        }
        else if (hitBoxSide == HitBoxSide.Bottom)
        {
            gameObject._position = new Vector2(gameObject._position.X, gameObject._position.Y - 1);
            gameObject._velocity = new Vector2(gameObject._velocity.X, 0);
        }
        else if (hitBoxSide == HitBoxSide.Left)
        {
            gameObject._position = new Vector2(gameObject._position.X + 1, gameObject._position.Y);
            gameObject._velocity = new Vector2(0, gameObject._velocity.Y);
        }
        else if (hitBoxSide == HitBoxSide.Right)
        {
            gameObject._position = new Vector2(gameObject._position.X - 1, gameObject._position.Y);
            gameObject._velocity = new Vector2(0, gameObject._velocity.Y);
        }
    }
    
    /// <summary>
    /// Helper Function to the determine if a collision occurs between owner and other
    /// </summary>
    /// <param name="owner">GameObject which collision is checked and handled</param>
    /// <param name="other">GameObject that may or may not collide with owner</param>
    /// <returns>HitBoxSide of the Collision for the owner</returns>
    private static HitBoxSide DetermineCollisionDirection(Rectangle owner, Rectangle other)
    {
        if ((owner.Width == 0 && owner.Height == 0) || (other.Width == 0 && other.Height == 0))
        {
            return HitBoxSide.None;
        }
        float dx = (other.Center.X - owner.Center.X);
        float dy = (other.Center.Y - owner.Center.Y);

        float width = (other.Width + owner.Width) / 2f;
        float height = (other.Height + owner.Height) / 2f;

        float crossWidth = width * dy;
        float crossHeight = height * dx;

        if (Math.Abs(dx) <= width && Math.Abs(dy) <= height)
        {
            if (crossWidth > crossHeight)
            {
                return (crossWidth > -crossHeight) ? HitBoxSide.Bottom : HitBoxSide.Left;
            }

            return (crossWidth > -crossHeight) ? HitBoxSide.Right : HitBoxSide.Top;
            
        }
        return HitBoxSide.None; // No collision
    }

}