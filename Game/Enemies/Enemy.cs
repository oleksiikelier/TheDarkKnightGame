using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components;
using TheDarkKnight.Game.Components.Movement;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
using TheDarkKnight.Objects;
using TheDarkKnight.Interfaces;

namespace TheDarkKnight.Game.Enemies;


public class Enemy : GameObject, IDamageable, IDamageDealer, IBuffable
{
    public float Damage { get; set; }
    public float Speed { get; set; }

    public BuffType CurrentBuff { get; set; }
    public bool IsAttackBuffed { get; set; }
    public bool IsSpeedBuffed { get; set; }

    public EnemyStateComponent State { get; set; }

    protected Enemy()
    {
        _objectType = GameObjectType.Enemy; 
    }

    protected Enemy(Vector2 spawnPosition)
    {
        _objectType = GameObjectType.Enemy;
        SetGameObjectInitialPosition(spawnPosition);
    }
    
    protected void SetInitialHealth(float initialHealth)
    {
        State = new EnemyStateComponent(initialHealth);
    }

    public EnemyStateComponent GetState() {
        return State;
    }
    
    public void TakeDamage(float damage)
    {
        State.DecreaseHealth(damage);
    }

    public float GetSpeed()
    {
        return Speed;
    }
    
    public void SetActive(bool active)
    {
        _isActive = active;
    }

    public void TriggerDamageAnimation(GameTime gameTime)
    {
        Immobilize(true);
        GetComponentByType(GameObjectComponentType.DrawComponent).Update(gameTime);
        Immobilize(false);
    }

    public void DealDamage(float damage, Rectangle attackHitbox)
    {
        (this as IDamageDealer).DealDamageToCharacters(damage, attackHitbox);
    }

    public void ApplyBuff(BuffType buffType)
    {
        switch (buffType)
        {
            case BuffType.Attack when !IsAttackBuffed:
                ApplyDamageBuff(EnchantingSphereSpellData.DamageIncrease);
                IsAttackBuffed = true;
                break;
            
            case BuffType.Speed when !IsSpeedBuffed:
                ApplySpeedBuff(EnchantingSphereSpellData.SpeedIncrease);
                IsSpeedBuffed = true;
                break;
            
            case BuffType.Health:
                ApplyHealingBuff(EnchantingSphereSpellData.HealingPerTime);
                break;
        }
    }

    public void RemoveBuffs()
    {
        if (IsAttackBuffed)
        {
            Damage -= EnchantingSphereSpellData.DamageIncrease;
            IsAttackBuffed = false;
        }
        else if (IsSpeedBuffed)
        {
            Speed -= EnchantingSphereSpellData.SpeedIncrease;
            IsSpeedBuffed = false;    
        }
        
    }

    private void ApplyDamageBuff(float increaseDamageBy)
    {
        Damage += increaseDamageBy;
        IsAttackBuffed = true;
    }

    private void ApplySpeedBuff(float increaseSpeedBy)
    {
        Speed += increaseSpeedBy;
        (GameGlobals._gameObjectManager.GetGameObjectById(_id)
            .GetComponentByType(GameObjectComponentType.MoveByVelocityComponent) as MoveByVelocityComponent)!.ChangeSpeed(Speed);
    }

    private void ApplyHealingBuff(float healBy)
    {
        if (State.Health._health < EnchantingSphereSpellData.HealingThreshold && !State.IsDead())
        {
            State.IncreaseHealth(healBy);
        }
    }
    
}
