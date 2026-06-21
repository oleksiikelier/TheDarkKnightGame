using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace TheDarkKnight.Game.Components.Collision;

/// <summary>
/// Component that all Collidable Objects need to store their hitboxes
/// Updates Hitbox and Attack Hitbox with movement of the Objects
/// </summary>
public class CollisionComponent : GameObjectComponent
{
    [JsonInclude]
    private Rectangle _hitbox;
    [JsonInclude]
    private Rectangle _attackHitbox;
    [JsonInclude] 
    private Rectangle _stationaryEffectHitbox;
    [JsonInclude]
    private Point _offset;
    [JsonInclude]
    private int _previousDirection;
    
    /// <summary>
    /// Constructor to store the Hitboxes
    /// </summary>
    /// <param name="hitbox">Rectangle to represent the Collision Hitbox</param>
    /// <param name="attackHitbox">Rectangle to represent the Attack Hitbox</param>
    /// <param name="offset">Offset of the Hitboxes</param>
    public CollisionComponent(Rectangle hitbox, Rectangle attackHitbox, Point offset)
    {
        _hitbox = hitbox;
        _attackHitbox = attackHitbox;
        _offset = offset;
        _type = GameObjectComponentType.ColliderComponenent;
    }

    public Rectangle Hitbox => _hitbox;
    public Rectangle AttackHitbox => _attackHitbox;
    public Rectangle StationaryEffectHitbox => _stationaryEffectHitbox;
    public Point Offset => _offset;

    public void ChangeBodyHitbox(Rectangle newHitbox)
    {
        _hitbox = newHitbox;
    }

    public void ChangeAttackHitbox(Rectangle newAttackHitbox)
    {
        _attackHitbox = newAttackHitbox;
    }

    public void ChangeStationaryEffectHitbox(Rectangle newStationaryEffectHitbox)
    {
        _stationaryEffectHitbox = newStationaryEffectHitbox;
    }
    
    public void ChangeAttackOffset(Point newOffset)
    {
        _offset = newOffset;
    }

    /// <summary>
    /// Updates Positions of both hitboxes to reflect the object movement
    /// </summary>
    /// <param name="gameTime">Unused but provided by the abstract GameObjectComponent class</param>
    /// <param name="memberName">Name of the caller method.</param>
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    { 
        if (owner_id != -1)
        {
            var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);

            // updating the basic Hitbox, which is moving with the player.
            _hitbox.X = (int)owner._position.X + _offset.X;
            _hitbox.Y = (int)owner._position.Y + _offset.Y;
            
            _stationaryEffectHitbox.X = (int)owner._position.X + _offset.X;
            _stationaryEffectHitbox.Y = (int)owner._position.Y + _offset.Y;

            // update the attack Hitbox depending on the movement direction
            if (owner._velocity.X > 0)
            {
                _attackHitbox.X = (int)owner._position.X + _offset.X + _hitbox.Width / 2;
                _attackHitbox.Y = (int)owner._position.Y + _offset.Y + (_hitbox.Height - _attackHitbox.Height) / 2;
                _previousDirection = 1;
            }
            else if (owner._velocity.X < 0)
            {
                _attackHitbox.X = (int)owner._position.X + _offset.X + _hitbox.Width / 2 - _attackHitbox.Width;
                _attackHitbox.Y = (int)owner._position.Y + _offset.Y + (_hitbox.Height - _attackHitbox.Height) / 2;
                _previousDirection = -1;
            }
            else if (_previousDirection == 1)
            {
                _attackHitbox.X = (int)owner._position.X + _offset.X + _hitbox.Width / 2;
                _attackHitbox.Y = (int)owner._position.Y + _offset.Y + (_hitbox.Height - _attackHitbox.Height) / 2;
            }
            else
            {
                _attackHitbox.X = (int)owner._position.X + _offset.X + _hitbox.Width / 2 - _attackHitbox.Width;
                _attackHitbox.Y = (int)owner._position.Y + _offset.Y + (_hitbox.Height - _attackHitbox.Height) / 2;
            }
        }
    }

    public override void Initialize()
    {
        // Inform the GameObject of the Offset to better position the object in the Spatial Hash
        GameGlobals._gameObjectManager.GetGameObjectById(owner_id).SetSpacialHashingOffset(_offset.ToVector2() + _hitbox.Size.ToVector2() / 2);
    }

    public override void Draw(GameTime gameTime)
    {
    }
}
