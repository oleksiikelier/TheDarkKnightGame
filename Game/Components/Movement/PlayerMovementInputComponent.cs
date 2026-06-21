using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Movement;

public class PlayerMovementInputComponent : GameObjectComponent
{
    public PlayerMovementInputComponent()
    {
        _type = GameObjectComponentType.InputComponent;
    }

    public override void Draw(GameTime gameTime)
    {
    }

    public override void Initialize()
    {
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        Vector2 movementDirection = GameGlobals._inputManager.GetMovementDirection();
        owner._velocity = movementDirection;
    }
}