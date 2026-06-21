using System;
using System.Text.Json.Serialization;

namespace TheDarkKnight.Game.Components
{
    /// <summary>
    ///     Represents a component that manages the health of a game object.
    ///     It tracks the current health, the maximum health, and provides methods to modify the health.
    /// </summary>
    public class HealthComponent
    {
        public float _health { get; set; }
        public float _maxHealth { get; set; }
        
        [JsonConstructor]
        public HealthComponent() {}
        public HealthComponent(float initialHealth)
        {
            _health = initialHealth;
            _maxHealth = initialHealth;
        }

        /// <summary>
        ///     Increases the current health of the object.
        ///     The health is capped at the maximum health.
        /// </summary>
        /// <param name="amount">The amount of health to add to the current health.</param>
        public void IncreaseHealth(float amount)
        {
            _health = Math.Min(_health + amount, _maxHealth);   
        }

        public void IncreaseMaxHealth(float amount)
        {
            if (!IsDead())
            {
                _maxHealth += amount;   
            }
        }
        
        /// <summary>
        ///     Decreases the current health of the object.
        ///     The health is limited to a minimum of 0 (it cannot go below 0).
        /// </summary>
        /// <param name="amount">The amount of health to subtract from the current health.</param>
        public void DecreaseHealth(float amount)
        {
            _health = Math.Max(_health - amount, 0);
            Console.WriteLine("Health: "+ _health);
        }

        /// <summary>
        ///     Checks if the object is considered dead.
        ///     An object is considered dead if its health is 0 or less.
        /// </summary>
        /// <returns>True if the health is 0 or less, indicating the object is dead; otherwise, false.</returns>
        public bool IsDead()
        {
            return _health <= 0;
        }
    }
}
