using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Objects;


namespace TheDarkKnight.Game.Components.Behavior.StateMachine;

public static class ConditionsCollection
{
    private const float EnemySuperClose = 100f;
    private const float EnemyClose = 250f;
    private const float EnemyMid = 450f;
    private const float EnemyFar = 1000f;

    public static bool EnemyIntersectsCharacter(Rectangle ownerAttackHitbox)
    {
        if (ownerAttackHitbox.Intersects(GameGlobals._gameObjectManager.GetGameObjectById(
                GameGlobals._playerObjectId).GetSpriteHitbox()))
        {
            return true;
        }
        if (AllyIsAlive() && ownerAttackHitbox.Intersects(GameGlobals._gameObjectManager.GetGameObjectById(
                GameGlobals._allyObjectId).GetSpriteHitbox()))
        {
            return true;
        }

        if (PetIsAlive() && ownerAttackHitbox.Intersects(GameGlobals._gameObjectManager.GetGameObjectById(
                GameGlobals._petObjectId).GetSpriteHitbox()))
        {
            return true;
        }

        return false;
    }
    
    public static int AmountOfEnemies()
    { 
        return GameGlobals._gameObjectManager.GetGameObjectsByType(GameObjectType.Enemy).Count;
    }

    public static float DistanceDarkKnightPlayer()
    {
        return (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position -
                GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._darkKnightObjectId)._position)
            .LengthSquared();
    }

    public static float DistancePetPlayer()
    {
        return (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId).GetSpriteMidPoint() -
                GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint())
            .LengthSquared();
    }
    
    public static float DistanceAllyPlayer()
    {
        return (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)._position -
                GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)._position)
            .LengthSquared();
    }

    public static bool PlayerHealthHalf()
    {
        return ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.Health._health <= 
               ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.Health._maxHealth / 2;
        
    }

    public static bool IsPlayerLowerThenAlly()
    {
        return ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
               .Health._health <
               ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State.Health._health;
    }

    public static bool IsManaLow()
    {
        return ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).CurrentMana() <=
               ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).MaxMana() * (1f / 2f);
    }

    public static bool IsManaMid()
    {
        return ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).CurrentMana() <=
               ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).MaxMana() * (2f / 3f);
    }

    public static bool IsManaHigh()
    {
        return ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).CurrentMana() >
               ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).MaxMana() * (2f / 3f);
    }

    public static float CurrentMana()
    {
        return ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).CurrentMana();
    }

    public static bool IsManaEmpty()
    {
        return ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).CurrentMana() == 0f;
    }

    public static bool IsAllyHealthLow()
    {
        return ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State.Health._health <= 
               ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State.Health._maxHealth * (1f / 3f);
    }

    public static bool IsPetHealthLow()
    {
        return ((Pet)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)).State.Health._health <= 
               ((Pet)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)).State.Health._maxHealth * (1f/ 2f);
    }

    public static bool IsPlayerHealthLow()
    {
        return ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.Health._health <= 
               ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State.Health._maxHealth * (1f/2f);
    }

    public static bool AllyIsDead()
    {
        return ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State.Health.IsDead();
    }

    public static bool AllyIsAlive()
    {
        return !((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State.Health.IsDead();
    }

    public static bool PetIsAlive()
    {
        return !((Pet)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)).State.Health.IsDead();
    }

    public static bool PetIsDead()
    {
        return ((Pet)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)).State.Health.IsDead();
    }

    public static bool ContainsManaPotion()
    {
        var inventory = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory;
        if (inventory.ContainsItem(ItemSubType.ManaPotion1) || inventory.ContainsItem(ItemSubType.ManaPotion2))
        {
            return true;
        }
        return false;
    }

    public static bool ContainsHealthPotion()
    {
        var inventory = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory;
        if (inventory.ContainsItem(ItemSubType.HealingPotion1) || inventory.ContainsItem(ItemSubType.HealingPotion2))
        {
            return true;
        }
        return false;
    }

    public static bool ManaPotionIsEmpty()
    {
        var inventory = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory;
        var item = inventory.GetItemBySubType((ItemSubType.ManaPotion1, ItemSubType.ManaPotion2)) as Potion;
        return item!.used == item.Usage;
    }

    public static bool ContainsMysticalFlower()
    {
        var inventory = ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory;
        return inventory.ContainsItem(ItemSubType.MysticalFlower);
    }

    public static bool ContainsSpell(ItemSubType spell)
    {
        return ((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).AllyInventory.ContainsSpell(spell);
    }

    public static bool EnemyIsClose()
    {
        var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(
            GameGlobals._allyObjectId).GetSpriteMidPoint();
        var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            allyMidPoint, EnemyClose);

        foreach (GameObject gameObject in gameObjects)
        {
            if (gameObject._objectType == GameObjectType.Enemy && gameObject._isActive && gameObject._id != GameGlobals._darkKnightObjectId)
            {
                return true;
            }
        }

        return false;
    }
    public static bool EnemyIsSuperClose()
    {
        var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(
            GameGlobals._allyObjectId).GetSpriteMidPoint();
        var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            allyMidPoint, EnemySuperClose);

        foreach (GameObject gameObject in gameObjects)
        {
            if (gameObject._objectType == GameObjectType.Enemy && gameObject._isActive && gameObject._id != GameGlobals._darkKnightObjectId)
            {
                return true;
            }
        }

        return false;
    }

    public static bool EnemyIsMid()
    {
        var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(
            GameGlobals._allyObjectId).GetSpriteMidPoint();
        var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            allyMidPoint, EnemyMid);

        foreach (GameObject gameObject in gameObjects)
        {
            if (gameObject._objectType == GameObjectType.Enemy && gameObject._isActive && gameObject._id != GameGlobals._darkKnightObjectId)
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsEnemyInRange()
    {
        var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(
            GameGlobals._allyObjectId).GetSpriteMidPoint();
        var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            allyMidPoint, EnemyFar);

        foreach (GameObject gameObject in gameObjects)
        {
            if (gameObject._objectType == GameObjectType.Enemy && (gameObject._isActive) && gameObject._id != GameGlobals._darkKnightObjectId)
            {
                return true;
            }
        }

        return false;
    }
    
    public static bool IsEnemyInPetRange()
    {
        var petMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(
            GameGlobals._petObjectId).GetSpriteMidPoint();
        var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            petMidPoint, EnemySuperClose);

        foreach (GameObject gameObject in gameObjects)
        {
            if (gameObject._objectType == GameObjectType.Enemy && gameObject.GetSpriteHitbox().Intersects(GameGlobals.
                    _gameObjectManager.GetGameObjectById(GameGlobals._petObjectId).GetAttackHitbox()) && gameObject._isActive
                && gameObject._id != GameGlobals._darkKnightObjectId)
            {
                return true;
            }
        }

        return false;
    }
    
    private static Vector2 GetAim(Vector2 allyMidPoint, List<GameObject> gameObjects)
    {
        var closestEnemy = new Vector2(-10000,-10000);
        foreach (GameObject gameObject in gameObjects)
        {
            if (gameObject._objectType == GameObjectType.Enemy && (gameObject._isActive) && gameObject._id != GameGlobals._darkKnightObjectId)
            {
                if ((gameObject.GetSpriteMidPoint() - allyMidPoint).LengthSquared() <=
                    (closestEnemy - allyMidPoint).LengthSquared())
                {
                    closestEnemy = gameObject.GetSpriteMidPoint();
                }
            }
        }
        Console.WriteLine(closestEnemy);
        return closestEnemy;        
    }
    
    public static Vector2 GetFireSpellAim()
    {
        var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(
            GameGlobals._allyObjectId).GetSpriteMidPoint();
        var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            allyMidPoint, EnemyMid);

        return GetAim(allyMidPoint, gameObjects);
    }
    
    
    public static Vector2 GetIceSpellAim()
    {
        var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(
            GameGlobals._allyObjectId).GetSpriteMidPoint();
        var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            allyMidPoint, EnemyClose);

        return GetAim(allyMidPoint, gameObjects);

    }

    public static Vector2 GetSwordSpellAim()
    {
        var allyMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(
            GameGlobals._allyObjectId).GetSpriteMidPoint();
        var gameObjects = GameGlobals._gameObjectManager.GetObjectsInRadius(
            allyMidPoint, EnemyFar);

        return GetAim(allyMidPoint, gameObjects);
    }

    public static Vector2 GetHealSpellAim()
    {
        if (((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById
                (GameGlobals._playerObjectId)).State.Health._health
            <= ((Ally)GameGlobals._gameObjectManager.GetGameObjectById
                (GameGlobals._allyObjectId)).State.Health._health)
        {
            return GameGlobals._gameObjectManager.GetGameObjectById(
                GameGlobals._playerObjectId).GetSpriteMidPoint();
        }
        else
        {
            return GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId).GetSpriteMidPoint();
        }
    }
    
}