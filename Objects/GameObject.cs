using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Movement;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.PlayerDrawComponents;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Game.Items;
using TheDarkKnight.Game.Items.ItemEffects;
using TheDarkKnight.Game.Spells.PetSpells;
using TheDarkKnight.Game.Spells.AllySpells;
using TheDarkKnight.Game.Spells.BringerOfDeathSpells;
using TheDarkKnight.Game.Spells.DarkKnightSpells;
namespace TheDarkKnight.Objects;


public enum GameObjectType{
    Player,
    Enemy,
    Chest,
    Ally,
    Pet,
    Trap,
    TrapTrigger,
    Terrain,    
    Box,
    Bomb,
    Barrel,
    Item,
    Spell,
    Merchant,
    BreakableWall,
    Effect
}


/// <summary>
///     This class provides the ability to build and move any game object.
/// </summary>
[JsonDerivedType(derivedType: typeof(PlayerCharacter), typeDiscriminator: "player")]
[JsonDerivedType(derivedType: typeof(Ally), typeDiscriminator: "ally")]
[JsonDerivedType(derivedType: typeof(FlyingEye), typeDiscriminator: "flyingeye")]
[JsonDerivedType(derivedType: typeof(Goblin), typeDiscriminator: "goblin")]
[JsonDerivedType(derivedType: typeof(Mushroom), typeDiscriminator: "mushroom")]
[JsonDerivedType(derivedType: typeof(Skeleton), typeDiscriminator: "skeleton")]
[JsonDerivedType(derivedType: typeof(Chest), typeDiscriminator: "chest")]
[JsonDerivedType(derivedType: typeof(WoodenBarrel), typeDiscriminator: "woodenbarrel")]
[JsonDerivedType(derivedType: typeof(WoodenBox), typeDiscriminator: "woodenbox")]
[JsonDerivedType(derivedType: typeof(FlameTrap), typeDiscriminator: "flametrap")]
[JsonDerivedType(derivedType: typeof(PressurePlate), typeDiscriminator: "pressureplate")]
[JsonDerivedType(derivedType: typeof(Item), typeDiscriminator: "item")]
[JsonDerivedType(derivedType: typeof(FireSpell), typeDiscriminator: "firespell")]
[JsonDerivedType(derivedType: typeof(DarkKnightEnemy), typeDiscriminator: "darkKnightEnemy")]
[JsonDerivedType(derivedType: typeof(DarkBeamSpell), typeDiscriminator: "darkKnightEnemy_beam_spell")]
[JsonDerivedType(derivedType: typeof(DarkHandSpell), typeDiscriminator: "darkKnightEnemy_hand_spell")]
[JsonDerivedType(derivedType: typeof(EnchantingSphereSpell), typeDiscriminator: "darkKnightEnemy_sphere_spell")]
[JsonDerivedType(derivedType: typeof(DarkPortalSpell), typeDiscriminator: "darkKnightEnemy_portal_spell")]
[JsonDerivedType(derivedType: typeof(ExplodingEyeSpell), typeDiscriminator: "darkKnightEnemy_eye_spell")]
[JsonDerivedType(derivedType: typeof(Merchant), typeDiscriminator: "merchant")]
[JsonDerivedType(derivedType: typeof(Pet), typeDiscriminator: "pet")]
[JsonDerivedType(derivedType: typeof(EarthSpikesSpell), typeDiscriminator: "pet_earth_spell")]
[JsonDerivedType(derivedType: typeof(BringerOfDeath), typeDiscriminator: "bod_enemy")]
[JsonDerivedType(derivedType: typeof(DeathCrystalSpell), typeDiscriminator: "bod_death_crystal_spell")]
[JsonDerivedType(derivedType: typeof(DeathHandSpell), typeDiscriminator: "bod_death_hand_spell")]
[JsonDerivedType(derivedType: typeof(Mimic), typeDiscriminator: "mimic")]
[JsonDerivedType(derivedType: typeof(BreakableWall), typeDiscriminator: "BreakableWall")]
[JsonDerivedType(derivedType:typeof(HealingSpell), typeDiscriminator:"healing_spell")]
[JsonDerivedType(derivedType:typeof(IceSpikesSpell), typeDiscriminator:"ice_spell")]
[JsonDerivedType(derivedType: typeof(HolySwordsSpell), typeDiscriminator: "holy_swords_spell")]
[JsonDerivedType(derivedType: typeof(SpellEffect), typeDiscriminator:"spell_effect")]
[JsonDerivedType(derivedType: typeof(SpikeTrap), typeDiscriminator: "spike_trap")]
[JsonDerivedType(derivedType: typeof(ExplosionEffect), typeDiscriminator: "explosion_effect")]

public abstract class GameObject
{
    [JsonPropertyName("ObjectId")]
    public int _id { get; set; }
    public Vector2 _position { get; set; }

    // Offset for SpatialHashing, only used internally for that.
    [JsonInclude]
    private Vector2 _spatialHashingOffset = Vector2.Zero;

    /// <summary>
    /// Direction and Distance the Object is Going to Move next Update, if it has the MoveByVelocityComponent Component.
    /// </summary>
    public Vector2 _velocity { get; set; } = Vector2.Zero;

    [JsonInclude] private List<GameObjectComponent> _components = [];
    [JsonIgnore] private Dictionary<GameObjectComponentType, List<GameObjectComponent>> _componentLookup = [];
    public GameObjectType _objectType { get; set; }
    public bool _isActive { get; set; }


    public GameObject(Vector2 startPosition)
    {
        _position = startPosition;
        _velocity = Vector2.Zero;
        _isActive = true;
    }

    public GameObject()
    {
        _velocity = Vector2.Zero;
        _isActive = true;
    }

    public void SetGameObjectInitialPosition(Vector2 initialPosition)
    {
        _position = initialPosition;
    }





    public virtual void Initialize()
    {

    }

    public void Update(GameTime gameTime)
    {
        foreach (GameObjectComponent comp in _components)
        {
            // Do not continue Updating on getting inactive
            if (!_isActive) {
                return;
            }
            comp.Update(gameTime);
        }
    }

    public void Draw(GameTime gameTime)
    {
        foreach (GameObjectComponent comp in _components)
        {
            comp.Draw(gameTime);
        }
    }

    public void AddComponent(GameObjectComponent component)
    {
        _components.Add(component);
        _components = [.. _components.OrderBy(x => (int)x._type)];
        component.owner_id = _id;
        
        // Also Add into Lookup table for faster lookup by type
        if (_componentLookup.ContainsKey(component._type))
        {
            _componentLookup[component._type].Add(component);
        }
        else
        {
            _componentLookup.Add(component._type, [component]);
        }
    }
    
    public void UpdateOwnerId(){
        foreach (var comp in _components){
            comp.owner_id = _id;
            comp.Initialize();
        }
    }

    public GameObjectComponent GetComponentByType(GameObjectComponentType componentType){
        return _componentLookup[componentType][0];
    }
    
    public bool HasComponent(GameObjectComponentType componentType) {
        return _componentLookup.ContainsKey(componentType);
    }

    /// <summary>
    /// Helper Function which first calls the Objects OnReload and then all the Components OnReload
    /// </summary>
    public void CallOnReload() {
        _componentLookup = new Dictionary<GameObjectComponentType, List<GameObjectComponent>>(_components.Count);
        foreach (var component in _components)
        {
            if (_componentLookup.ContainsKey(component._type))
            {
                _componentLookup[component._type].Add(component);
            }
            else
            {
                _componentLookup.Add(component._type, [component]);
            }
        }
        
        OnReload();
        foreach (var comp in _components) {
            comp.OnReload();
        }
    }

    /// <summary>
    /// Gets Called after all Objects have been reloaded from Disk to rebuild.
    /// For example Events
    /// </summary>
    public virtual void OnReload() {} 
    
    public SpriteEffects GetSpriteEffect()
    {
        var objectDrawComponent = GetComponentByType(GameObjectComponentType.DrawComponent) as LayeredDrawComponent;
        if (objectDrawComponent == null)
        {
            throw new NullReferenceException("DrawComponent of object " + _objectType + " is null.");
        }

        return objectDrawComponent.SpriteEffect;
    }
    
    
    public Vector2 GetSpriteMidPoint()
    {
        var offset = GetHitboxOffset();
        var hitbox = GetSpriteHitbox();
        return _position + new Vector2(offset.X, offset.Y) + new Vector2(hitbox.Width / 2f, hitbox.Height / 2f);
    }
    
    
    /// <summary>
    /// Get main hitbox of the gameObject. 
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NullReferenceException"></exception>
    public Rectangle GetSpriteHitbox()
    {
        var objectCollisionComponent = GetComponentByType(GameObjectComponentType.ColliderComponenent) as CollisionComponent;
        if (objectCollisionComponent == null)
        {
            throw new NullReferenceException("CollisionComponent of object " + _objectType + "is null.");
        }
        return objectCollisionComponent.Hitbox;
    }
    
    public Rectangle GetSpriteStationaryEffectHitbox()
    {
        var objectCollisionComponent = GetComponentByType(GameObjectComponentType.ColliderComponenent) as CollisionComponent;
        if (objectCollisionComponent == null)
        {
            throw new NullReferenceException("CollisionComponent of object " + _objectType + "is null.");
        }
        return objectCollisionComponent.StationaryEffectHitbox;
    }

    
    /// <summary>
    /// Gets smaller hitbox which is responsible for the attack.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NullReferenceException"></exception>
    public Rectangle GetAttackHitbox()
    {
        var objectCollisionComponent = GetComponentByType(GameObjectComponentType.ColliderComponenent) as CollisionComponent;
        if (objectCollisionComponent == null)
        {
            throw new NullReferenceException("CollisionComponent of object " + _objectType + "is null.");
        }
        return objectCollisionComponent.AttackHitbox;
    }

    public Point GetHitboxOffset()
    {
        var objectCollisionComponent = GetComponentByType(GameObjectComponentType.ColliderComponenent) as CollisionComponent;
        if (objectCollisionComponent == null)
        {
            throw new NullReferenceException("CollisionComponent of object " + _objectType + "is null.");
        }
        return objectCollisionComponent.Offset;
    }


    /// <summary>
    /// Sets new hitbox for the gameObject.
    /// </summary>
    /// <param name="newHitbox"></param>
    /// <exception cref="NullReferenceException"></exception>
    public void SetNewBodyHitbox(Rectangle newHitbox)
    {
        var objectCollisionComponent = GetComponentByType(GameObjectComponentType.ColliderComponenent) as CollisionComponent;
        if (objectCollisionComponent == null)
        {
            throw new NullReferenceException("CollisionComponent of object " + _objectType + "is null.");
        }
        
        objectCollisionComponent.ChangeBodyHitbox(newHitbox);
    }

    /// <summary>
    /// Sets new hitbox for the gameObject. This is used mainly when the object is turning around. 
    /// </summary>
    /// <param name="newHitbox"></param>
    /// <exception cref="NullReferenceException"></exception>
    public void SetNewAttackHitbox(Rectangle newHitbox)
    {
        var objectCollisionComponent = GetComponentByType(GameObjectComponentType.ColliderComponenent) as CollisionComponent;
        if (objectCollisionComponent == null)
        {
            throw new NullReferenceException("CollisionComponent of object " + _objectType + "is null.");
        }
        objectCollisionComponent.ChangeAttackHitbox(newHitbox);
    }

    /// <summary>
    /// Sets new hitbox for the gameObject. This is used mainly when the object is turning around. 
    /// </summary>
    /// <param name="newHitbox"></param>
    /// <exception cref="NullReferenceException"></exception>
    public void SetNewStationaryEffectHitbox(Rectangle newHitbox)
    {
        var objectCollisionComponent = GetComponentByType(GameObjectComponentType.ColliderComponenent) as CollisionComponent;
        if (objectCollisionComponent == null)
        {
            throw new NullReferenceException("CollisionComponent of object " + _objectType + "is null.");
        }
        objectCollisionComponent.ChangeStationaryEffectHitbox(newHitbox);
    }

    
    /// <summary>
    /// Sets new hitbox for the gameObject. This is used mainly when the object is turning around. 
    /// </summary>
    /// <param name="newPoint"></param>
    /// <exception cref="NullReferenceException"></exception>
    public void SetNewAttackOffset(Point newPoint)
    {
        var objectCollisionComponent = GetComponentByType(GameObjectComponentType.ColliderComponenent) as CollisionComponent;
        if (objectCollisionComponent == null)
        {
            throw new NullReferenceException("CollisionComponent of object " + _objectType + "is null.");
        }
        objectCollisionComponent.ChangeAttackOffset(newPoint);
        // Also Update the Spatial Hashing Offset
        SetSpacialHashingOffset(newPoint.ToVector2());
    }

    public void SetSpacialHashingOffset(Vector2 vec) {
        _spatialHashingOffset = vec;
    } 

    public Vector2 GetSpatialHashingOffset() {
        return _spatialHashingOffset;
    }

    /// <summary>
    /// Gets the Position + SpatialHashOffset of the Object to use in the Spatial Hashing
    /// </summary>
    /// <returns></returns>
    public Vector2 GetSpatialHashPosition() {
        return _position + _spatialHashingOffset;
    }
    
    /// <summary>
    /// Gets an attack state of an gameObject like player or enemy.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NullReferenceException"></exception>
    public bool GetPlayerAttackState()
    {
        var objectPlayerDrawComponent =
            GetComponentByType(GameObjectComponentType.DrawComponent) as PlayerDrawComponent;
        if (objectPlayerDrawComponent == null)
        {
            throw new NullReferenceException("DrawComponent of object " + _objectType + "is null.");
        }

        return objectPlayerDrawComponent._isAttacking;
    }
    
    /// <summary>
    /// Sets immobilize flag to true which prevents object from moving by setting its velocity to 0.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="NullReferenceException"></exception>
    public void Immobilize(bool value)
    {
        if (_id == GameGlobals._darkKnightObjectId)
        {
            return;
        }

        if (
            GetComponentByType(GameObjectComponentType.MoveTowardsPlayerSimpleComponent)
            is not MoveTowardsPlayerPathfindingComponent move
        )


        {
            throw new NullReferenceException("MoveTowardsPlayerSimpleComponent of object " + _objectType +
                                             "is null.");
        }
        move.ImmobilizeFlag = value;
    }

}
