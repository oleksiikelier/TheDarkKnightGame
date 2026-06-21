using Microsoft.Xna.Framework;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Game.Components.Behavior.StateMachine;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.PetDrawComponent;
using TheDarkKnight.Game.Components.Drawing.AllyDrawComponents;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Components.Drawing.EnemyDrawComponents;
using TheDarkKnight.Game.Components.Drawing.MerchantDrawComponent;
using TheDarkKnight.Game.Components.Drawing.PlayerDrawComponents;
using TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;
using TheDarkKnight.Game.Components.Movement;

namespace TheDarkKnight.Objects;

/// <summary>
///  All GameObjectComponentTypes, Ordering of execution of components is according to the ordering here.
/// </summary>
public enum GameObjectComponentType{
    InputComponent,
    BehaviorComponent,
    MoveTowardsPlayerSimpleComponent,
    DrawComponent,
    ColliderComponenent,
    InteractionComponent,
    MoveByVelocityComponent,
    BreakableWallBehaivorComponent,
}


[JsonDerivedType(derivedType: typeof(CollisionComponent), typeDiscriminator: "collision")]
[JsonDerivedType(derivedType: typeof(AllyDrawComponent), typeDiscriminator: "ally_draw")]
[JsonDerivedType(derivedType: typeof(ChestDrawComponent), typeDiscriminator: "chest_draw")]
[JsonDerivedType(derivedType: typeof(FireSpellDrawComponent), typeDiscriminator: "firespell_draw")]
[JsonDerivedType(derivedType: typeof(FlameTrapDrawComponent), typeDiscriminator: "flametrap_draw")]
[JsonDerivedType(derivedType: typeof(FlyingEyeDrawComponent), typeDiscriminator: "flyingeye_draw")]
[JsonDerivedType(derivedType: typeof(GoblinDrawComponent), typeDiscriminator: "goblin_draw")]
[JsonDerivedType(derivedType: typeof(HealthBarDrawComponent), typeDiscriminator: "healthbar_draw")]
[JsonDerivedType(derivedType: typeof(ItemDrawComponent), typeDiscriminator: "item_draw")]
[JsonDerivedType(derivedType: typeof(MushroomEnemyDrawComponent), typeDiscriminator: "mushroom_draw")]
[JsonDerivedType(derivedType: typeof(PlayerDrawComponent), typeDiscriminator: "player_draw")]
[JsonDerivedType(derivedType: typeof(PressurePlateDrawComponent), typeDiscriminator: "pressureplate_draw")]
[JsonDerivedType(derivedType: typeof(SkeletonEnemyDrawComponent), typeDiscriminator: "skeleton_draw")]
[JsonDerivedType(derivedType: typeof(WoodenObjectDrawComponent), typeDiscriminator: "woodenobject_draw")]
[JsonDerivedType(derivedType: typeof(MoveByVelocityComponent), typeDiscriminator: "movebyvelocity")]
[JsonDerivedType(derivedType: typeof(MoveTowardsPlayerPathfindingComponent), typeDiscriminator: "movetowardsplayerpathfinding")]
[JsonDerivedType(derivedType: typeof(PlayerMovementInputComponent), typeDiscriminator: "playermovementinputsimple")]
[JsonDerivedType(derivedType: typeof(ItemHandleCollisionComponent), typeDiscriminator: "itemhandlecollision")]
[JsonDerivedType(derivedType: typeof(DarkKnightEnemyDrawComponent), typeDiscriminator: "darkKnightEnemy_draw")]
[JsonDerivedType(derivedType: typeof(DarkBeamDrawComponent), typeDiscriminator: "darkKnightEnemy_beam_spell_draw")]
[JsonDerivedType(derivedType: typeof(DarkHandDrawComponent), typeDiscriminator: "darkKnightEnemy_hand_spell_draw")]
[JsonDerivedType(derivedType: typeof(DarkPortalDrawComponent), typeDiscriminator: "darkKnightEnemy_portal_spell_draw")]
[JsonDerivedType(derivedType: typeof(EnchantingSphereDrawComponent), typeDiscriminator: "darkKnightEnemy_sphere_spell_draw")]
[JsonDerivedType(derivedType: typeof(ExplodingEyeDrawComponent), typeDiscriminator: "darkKnightEnemy_eye_spell_draw")]
[JsonDerivedType(derivedType: typeof(MerchantDrawComponent), typeDiscriminator: "merchant_draw")]

[JsonDerivedType(derivedType: typeof(BreakableWallBehaviorComponent), typeDiscriminator: "breakableWall_behavior")]
[JsonDerivedType(derivedType: typeof(ChestBehaviorComponent), typeDiscriminator: "chest_behavior")]
[JsonDerivedType(derivedType: typeof(DarkKnightEnemyBehaviorComponent), typeDiscriminator: "darkKnight_behavior")]
[JsonDerivedType(derivedType: typeof(FlameTrapBehaviorComponent), typeDiscriminator: "flameTrap_behavior")]
[JsonDerivedType(derivedType: typeof(FlyingEyeBehaviorComponent), typeDiscriminator: "flyingEye_behavior")]
[JsonDerivedType(derivedType: typeof(GoblinBehaviorComponent), typeDiscriminator: "goblin_behavior")]
[JsonDerivedType(derivedType: typeof(MushroomBehaviorComponent), typeDiscriminator: "mushroom_behavior")]
[JsonDerivedType(derivedType: typeof(PressurePlateBehaviorComponent), typeDiscriminator: "pressurePlate_behavior")]
[JsonDerivedType(derivedType: typeof(SkeletonBehaviorComponent), typeDiscriminator: "skeleton_behavior")]
[JsonDerivedType(derivedType: typeof(WoodenObjectBehaviorComponent), typeDiscriminator: "woodenObject_behavior")]
[JsonDerivedType(derivedType: typeof(BringerOfDeathBehaviorComponent), typeDiscriminator: "bringer_of_death_behavior")]
[JsonDerivedType(derivedType: typeof(MimicBehaviorComponent), typeDiscriminator: "mimic_behavior")]

[JsonDerivedType(derivedType: typeof(PetDrawComponent), typeDiscriminator: "pet_draw")]
[JsonDerivedType(derivedType: typeof(EarthSpikesDrawComponent), typeDiscriminator: "pet_earth_spell_draw")]
[JsonDerivedType(derivedType: typeof(BringerOfDeathDrawComponent), typeDiscriminator:"bod_draw")]
[JsonDerivedType(derivedType: typeof(DeathCrystalDrawComponent), typeDiscriminator:"bod_death_crystal_spell_draw")]
[JsonDerivedType(derivedType: typeof(DeathHandDrawComponent), typeDiscriminator:"bod_death_hand_spell_draw")]
[JsonDerivedType(derivedType: typeof(MimicDrawComponent), typeDiscriminator: "mimic_draw")]
[JsonDerivedType(derivedType:typeof(HealingSpellDrawComponent), typeDiscriminator:"healing_spell_draw")]
[JsonDerivedType(derivedType:typeof(IceSpikesDrawComponent), typeDiscriminator:"ice_spell_draw")]
[JsonDerivedType(derivedType: typeof(HolySwordsDrawComponent), typeDiscriminator: "holy_swords_spell_draw")]
[JsonDerivedType(derivedType: typeof(SpellEffectDrawComponent), typeDiscriminator: "spell_effect_draw")]
[JsonDerivedType(derivedType: typeof(BombDrawComponent), typeDiscriminator: "bomb_item_draw")]
[JsonDerivedType(derivedType: typeof(SpikeTrapDrawComponent), typeDiscriminator: "spike_trap_draw")]
[JsonDerivedType(derivedType: typeof(ExplosionEffectDrawComponent), typeDiscriminator: "explosion_effect_draw")]

[JsonDerivedType(derivedType: typeof(AllyStateMachine), typeDiscriminator: "ally_state_machine")]
[JsonDerivedType(derivedType: typeof(StateMachineCore), typeDiscriminator: "core_state_machine")]
[JsonDerivedType(derivedType: typeof(PetStateMachine), typeDiscriminator: "pet_state_machine")]
[JsonDerivedType(derivedType: typeof(DarkKnightStateMachine), typeDiscriminator: "darkKnight_state_machine")]


public abstract class GameObjectComponent{
    public int owner_id = -1;
    public GameObjectComponentType _type {get; set;}

    /// <summary>
    /// Initialize Gets Called, once the OwnerId in the GameObjectManager is known.
    /// </summary>
    public abstract void Initialize();
    public abstract void Update(GameTime gameTime, [CallerMemberName] string memberName="");
    public abstract void Draw(GameTime gameTime);

    /// <summary>
    /// Gets Called after all Objects have been reloaded from Disk to rebuild, for example Events
    /// </summary>
    public virtual void OnReload() {}
}