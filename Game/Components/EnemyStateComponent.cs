using System.Text.Json.Serialization;

namespace TheDarkKnight.Game.Components
{
    public class EnemyStateComponent
    {
        // The HealthComponent to manage health-related logic 
        public HealthComponent Health { get; set; }

        [JsonConstructor]
        public EnemyStateComponent() {}
        
        /// <summary>
        /// Spawns enemy with initial health and adds additional health based on the current room.
        /// </summary>
        /// <param name="initialHealth"></param>
        public EnemyStateComponent(float initialHealth)
        {
            Health = new HealthComponent(initialHealth); 
            ApplyScaling(GameGlobals.roomManager.GetRoomCounter());
        }

        public void DecreaseHealth(float amount)
        {
            Health.DecreaseHealth(amount); 
        }

        public void IncreaseHealth(float amount)
        {
            Health.IncreaseHealth(amount);
        }

        private void IncreaseMaxHealth(float amount)
        {
            Health.IncreaseMaxHealth(amount);
            IncreaseHealth(amount);
        }
        
        public bool IsDead()
        {
            return Health.IsDead();
        }
        
        private void ApplyScaling(int currentLevel)
        {
            if (currentLevel is >= (int)GameStage.EarlyGame and < (int)GameStage.MidGame)
            {
                IncreaseMaxHealth(2.5f);
            }

            if (currentLevel is >= (int)GameStage.MidGame and < (int)GameStage.LateGame)
            {
                IncreaseMaxHealth(4.5f);
            }
            if (currentLevel is >= (int)GameStage.LateGame and <= (int)GameStage.EndGame)
            {
                IncreaseMaxHealth(6.5f);
            }
        }

    }

}