using System.Text.Json.Serialization;

namespace TheDarkKnight.Game.Components
{
    public class PlayerStateComponent
    {
        public HealthComponent Health { get; set; }
        public PlayerInventory PlayerInventory {get; set;}

        // Use this to track the amount of bloddy keys/mystical flowers spawned - the amount used
        // Allows me to ensure that I don't spawn too many
        public int mysticalFlowerAmount;
        public int bloddyKeyAmount;
        
        public float AttackDamage {get; set;}
        
        public float AttackSpeed
        {
            get; set;
        }
        
        [JsonConstructor]
        public PlayerStateComponent() {}
        
        public PlayerStateComponent(float initialHealth, float initialAttackSpeed, float initialAttackDamage = 0)
        {
            Health = new HealthComponent(initialHealth: initialHealth);
            PlayerInventory = new PlayerInventory();
            AttackDamage = initialAttackDamage;
            AttackSpeed = initialAttackSpeed;
        }

        public void AddDamage(float damage)
        {
            AttackDamage += damage;
        }
        
        public void DecreaseHealth(float amount)
        {
            Health.DecreaseHealth(amount);
        }

        public bool IsDead()
        {
            return Health.IsDead();
        }
    }
}