using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Managers;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Movement;

public class MoveByVelocityComponent : GameObjectComponent
{
    public float _speed;

    [JsonConstructor]
    public MoveByVelocityComponent() {}
    public MoveByVelocityComponent(float speed)
    {
        _type = GameObjectComponentType.MoveByVelocityComponent;
        _speed = speed;
    }

    public override void Initialize()
    {
    }

    public void ChangeSpeed(float newSpeed)
    {
        _speed = newSpeed;
    }
    
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        WallCollisionHandling.WallCollisionHandler(owner);
        CollisionManager.Update(owner, gameTime);
        owner._position += owner._velocity * _speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    public override void Draw(GameTime gameTime)
    {
    }
}