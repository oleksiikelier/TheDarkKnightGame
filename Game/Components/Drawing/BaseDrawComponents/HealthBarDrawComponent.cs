using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Character;

namespace TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;

public class HealthBarDrawComponent : GameObjectComponent
{
    [JsonInclude]
    private float _healthLastFrame = -1;
    [JsonInclude]
    private float _healthUpdateInterval = 0.0f;
    [JsonInclude]
    private float _healthUpdateElapsed = 0.0f;

    [JsonInclude]
    private Vector2 _dimensions;
    [JsonInclude]
    private Vector2 _offsetToOwner;

    private Texture2D _barTexture;

    [JsonInclude]
    private Color _healthColor;
    [JsonInclude]
    private Color _damageTakenColor;

    [JsonConstructor]
    public HealthBarDrawComponent() {}
    /// <summary>
    /// Creates a HealthBarComponent
    /// </summary>
    /// <param name="health"></param>
    /// <param name="healthUpdateInterval"> After which time to reset the Damage taken indicator</param>
    public HealthBarDrawComponent(float healthUpdateInterval, Vector2 dimensions, Vector2 offsetToOwner, Color healthColor, Color damageTakenColor) {
        _type = GameObjectComponentType.DrawComponent;
        _healthUpdateInterval = healthUpdateInterval;
        _dimensions = dimensions;
        _offsetToOwner = offsetToOwner;
        _healthColor = healthColor;
        _damageTakenColor = damageTakenColor;
    }

    public override void Initialize()
    {
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        HealthComponent _health;
        if (GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._objectType == GameObjectType.Pet)
        {
            _health = (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Pet)!.State.Health;
        }
        else
        {
            _health = (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Enemy)!.GetState().Health;
        }

        if (_healthLastFrame == -1){
            _healthLastFrame = _health._health;
        }
        if (_health._health < _healthLastFrame){
            _healthUpdateElapsed += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_healthUpdateElapsed > _healthUpdateInterval) {
                _healthUpdateElapsed -= _healthUpdateInterval;
                _healthLastFrame = _health._health;
            }
        } else {
            _healthUpdateElapsed = 0;
        }
    }

    public override void Draw(GameTime gameTime)
    {
        HealthComponent _health;
        if (GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._objectType == GameObjectType.Pet)
        {
            _health = (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Pet)!.State.Health;
        }
        else
        {
            _health = (GameGlobals._gameObjectManager.GetGameObjectById(owner_id) as Enemy)!.GetState().Health;
        }
        
        if (_barTexture is null) {
            _barTexture = new Texture2D(GameGlobals._spriteBatch.GraphicsDevice, 1,1);
            Color[] data =
            [
                Color.White, // Set the color to white
            ];
            _barTexture.SetData(data); // Apply the color data to the texture
        } 

        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (!_health.IsDead()){
            // Also Center Healthbar
            Vector2 position = owner._position + _offsetToOwner - (_dimensions/2);

            // Draw the background rectangle (the full health bar)
            GameGlobals._spriteBatch.Draw(
                _barTexture,
                new Rectangle((int)position.X, (int)position.Y, (int)_dimensions.X, (int)_dimensions.Y),
                Color.Gray // Background color
            );

            // Calculate the width of the current health bar
            float healthPercentage = (float)_health._health / _health._maxHealth;
            int currentHealthWidth = (int)(_dimensions.X * healthPercentage);

            // Calculate the width of the damage indicator
            int damageWidth = (int)(_dimensions.X * ((float)_healthLastFrame / _health._maxHealth));

            // Draw the damage indicator rectangle
            GameGlobals._spriteBatch.Draw(
                _barTexture, // Assuming you have a white texture for the damage indicator
                new Rectangle((int)position.X, (int)position.Y, damageWidth, (int)_dimensions.Y),
                _damageTakenColor
            );

            // Draw the current health rectangle
            GameGlobals._spriteBatch.Draw(
                _barTexture,
                new Rectangle((int)position.X, (int)position.Y, currentHealthWidth, (int)_dimensions.Y),
                _healthColor
            );
        }
    }

}