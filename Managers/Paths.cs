namespace TheDarkKnight.Managers;

public static class Paths
{
    // SOUND DIRS
    public const string PlayerWalkingSoundsFolder = "Sounds/playerWalkingSounds";
    public const string PlayerSwordAttackSoundFolder = "Sounds/playerHittingSounds";
    public const string ChestOpeningSoundFolder = "Sounds/chestOpening";
    public const string WoodenObjectDestructionSoundFolder = "Sounds/woodenObjectsDestruction";
    public const string FireTrapSoundFolder = "Sounds/fireTrapSounds";
    public const string EnemySkeletonAttackSoundFolder = "Sounds/skeletonAttackingSounds";
    public const string EnemySkeletonDyingSoundFolder = "Sounds/skeletonDyingSounds";
    public const string PlayerDyingSoundFolder = "Sounds/playerDyingSounds/";
    public const string EnemyMushroomAttackSoundFolder = "Sounds/mushroomAttackSounds/";
    public const string EnemyMushroomDeathSoundFolder = "Sounds/mushroomDyingSounds/";
    public const string PressurePlateSoundFolder = "Sounds/pressurePlateSounds/";
    public const string BombExplosionSoundFolder = "Sounds/bombExplosionSounds";
    public const string SpikeTrapSoundFolder = "Sounds/spikeTrapSounds";
    public const string HealingPotionSoundFolder = "Sounds/healingPotionSounds";

    public const string MimicAttackSoundFolder = "Sounds/mimicAttackSounds/";
    public const string MimicDeathSoundFolder = "Sounds/mimicDeathSounds/";

    public const string FlyingEyeAttackSoundFolder = "Sounds/flyingEyeAttackSounds/";
    public const string FlyingEyeDeathSoundFolder = "Sounds/flyingEyeDeathSounds/";

    public const string BodDeathSoundFolder = "Sounds/bodDeath/";
    
    public const string FinalRoomSoundFolder = "Sounds/finalRoom/";
    // MUSIC DIRS
    public const string BackgroundMusicFolder = "Music/backgroundMusic";

    // SAVE FILE
    public const string SavesFolder = "Saves";
    public const string CurrentSaveFile = "saveFile.json";
    public const string CurrentSaveFileManagers = "saveFileManagers.json";
    public const string PersistentSaveFile = "persistentsaveFile.json";

    //SPRITE ATLASES FILES
    //public const string ChestsSpriteAtlas = "GameObjects/chests_big";
    public const string ChestLayeredTextures = "GameObjects/chest";
    public const string BoxesAndBarrelsAtlas = "GameObjects/wooden_objects";
    public const string FireTrapAtlas = "GameObjects/fire_trap";
    public const string EnemySkeletonAtlas = "EnemySprites/Skeleton/skeletonEnemySpriteAtlas";
    
    // LAYERED SPRITES FOLDERS 
    public const string PlayerLayeredTexturesFolder = "PlayerSpritesV2/";
    public const string MushroomEnemyLayeredTexturesFolder = "EnemySprites/Mushroom/";
    public const string FlyingEyeLayeredTexturesFolder = "EnemySprites/FlyingEye";
    public const string GolbinLayeredTexturesFolder = "EnemySprites/Goblin";
    public const string AllyFireSpellLayeredTexturesFolder = "AllySprites/FireSpell";
    public const string AllyLayeredTextures = "AllySprites/Ally";
    public const string AllyHolySwordsSpellLayeredTextures = "AllySprites/HolySwordsSpell";
    public const string AllyIceSpikesSpellLayeredTextures = "AllySprites/IceSpikesSpell";
    public const string SpellEffectsLayeredTextures = "AllySprites/SpellEffect";
    public const string AllyHealingSpellLayeredTextures = "AllySprites/HealingSpell";
    public const string AllyFireSpellIcon = "SpellIcons/Ally/FireBird";
    public const string AllyIceSpikesSpellIcon = "SpellIcons/Ally/IceSpikes";
    public const string AllyHolySwordsSpellIcon = "SpellIcons/Ally/HolySwords";
    public const string AllyHealingSpellIcon = "SpellIcons/Ally/Healing";
    
    public const string BombLayeredTextures = "Items/Bomb/animation";
    public const string ExplosionEffectLayeredTextures = "Effects/Explosion";

    public const string SpikeTrapLayeredTextures = "GameObjects/SpikeTrap";
    public const string DarkKnightLayeredTextures = "EnemySprites/DarkKnight/Moveset";
    public const string DarkBeamLayeredTextures = "EnemySprites/DarkKnight/Attacks/BeamAttackSprites";
    public const string ExplodingEyeLayeredTextures = "EnemySprites/DarkKnight/Attacks/ExplodingEyeAttackSprites";
    public const string EnchantingSphereLayeredTextures = "EnemySprites/DarkKnight/Attacks/EnchantingSphere";
    public const string DarkPortalLayeredTextures = "EnemySprites/DarkKnight/Attacks/DarkPortalSprites";
    public const string DarkHandLayeredTextures = "EnemySprites/DarkKnight/Attacks/DarkHandSprites";
    public const string MerchantLayeredTextures = "MerchantSprites";
    public const string PetLayeredTextures = "PetSprites";
    public const string PetSpellAttackLayeredTextures = "PetSpellAttack";
    public const string BringerOfDeathLayeredTextures = "EnemySprites/BringerOfDeath/Moveset";
    public const string DeathHandSpellLayeredTextures = "EnemySprites/BringerOfDeath/DeathHandSpell";
    public const string DeathCrystalSpellLayeredTextures = "EnemySprites/BringerOfDeath/DeathCrystalSpell";
    public const string MimicLayeredTextures = "EnemySprites/Mimic";


    // FONT
    public const string Font = "Fonts/Font";

    // ITEMS
    public const string ScrollItemTexture = "Items/Scroll";
    
    //Sword Items
    public const string KnightSwordsTexture = "Shop/knight_sword";
    public const string BattleAxeTexture = "Shop/Battleaxe";
    public const string WyvernSlayerTexture = "Shop/WyvernSlayer";
    public const string FlailTexture = "Shop/flail";
    public const string DaggerTexture = "Shop/dagger";
    
    //Ally Items
    public const string HolySwordsTexture = "Shop/HolySwords";
    public const string HealingTexture = "Shop/HealingSpell"; 
    public const string FirebirdTexture = "Shop/Firebird";
    public const string IceSpikesTexture = "Shop/IceSpikes";
    
    //Consumable Items
    public const string HealingPotion1Texture = "Shop/HealthTier1";
    public const string HealingPotion2Texture = "Shop/HealthTier2";
    public const string ManaPotion1Texture = "Shop/ManaTier1";
    public const string ManaPotion2Texture = "Shop/ManaTier2";
    public const string EmptyPotionTexture = "EmptyPotion";
    public const string BombTexture = "Shop/bomb";
    public const string PotionOfLifeTexture = "Shop/potion_of_life";
    
    //Permanent Items
    public const string MapTexture = "Shop/map_new"; //TODO
    public const string IceShardTexture = "Shop/ice_shard";
    public const string SpeedRingTexture = "Shop/speed_ring";
    public const string HealthNecklaceTexture = "Shop/health_necklaces";
    public const string ManaBraceletTexture = "Shop/bracelet";
    
    //LOOT
    public const string CoinTexture = "coin_Sheet";
    public const string RunesTexture = "rune_a";
    public const string MysticalFlowerTexture = "mystical_flower"; 
    public const string KeyTexture = "door_key";
    public const string BloddyKeyTexture = "chest_key";
    public const string ArcaneRuneTexture = "ArcaneRune";
    public const string FrostRuneTexture = "FrostRune";
    public const string SpiritRuneTexture = "SpiritRune";
    public const string VitalityRuneTexture = "VitalityRune";
    public const string WindRuneTexture = "WindRune";
    
    //BUTTONS
    public const string QuitButton = "MainMenuScreen/QuitButton";
    public const string OptionsButton = "MainMenuScreen/OptionsButton";
    public const string TechdemoButton = "TechdemoButton3";
    public const string StartScreen = "FinalStartScreen";
    public const string StartButton = "StartButton";
    public const string ReturnButton = "OptionsButtons/ReturnButton";
    public const string Resolution1Button = "OptionsButtons/Resolution1Button";
    public const string Resolution2Button = "OptionsButtons/Resolution2Button";
    public const string Resolution3Button = "OptionsButtons/Resolution3Button";
    public const string Resolution4Button = "OptionsButtons/Resolution4Button";
    public const string Resolution5Button = "OptionsButtons/Resolution5Button";
    public const string Resolution6Button = "OptionsButtons/Resolution6Button";
    public const string ResumeButton = "ResumeButton";
    
    //OPTIONS SCREEN
    public const string OptionsScreen = "OptionsScreen";
    
    //PAUSE SCREEN
    public const string OptionsGear = "PauseMenu/Gear";
    public const string PauseQuitButton = "PauseMenu/PauseQuitButton";
    public const string PauseResumeButton = "PauseMenu/PauseResumeButton";
    public const string PauseScreen = "PauseMenu/PauseMenu";

    //MAP SCREEN
    public const string MiniMap = "MiniMap";
    
    //ACHIEVEMENT SCREEN
    public const string AchievementsCleaner = "Achievements/AchievementsCleaner";
    public const string ASwordIsAllINeed = "Achievements/ASwordIsAllINeed";
    public const string BringerOfCarnage = "Achievements/BringerOfCarnage";
    public const string CuteLittlePet = "Achievements/CuteLittlePet";
    public const string LegendaryRescuer = "Achievements/LegendaryRescuer";
    public const string LightningRescue = "Achievements/LightningRescue";
    public const string Massacre = "Achievements/Massacre";
    public const string NoviceMisstep = "Achievements/NoviceMisstep";
    public const string ReapersBestFriend = "Achievements/ReapersBestFriend";
    public const string ResilientAdventurer = "Achievements/ResilientAdventurer";
    public const string SeasonedSavior = "Achievements/SeasonedSavior";
    public const string SlaughterSpree = "Achievements/SlaughterSpree";
    public const string SpeedySavior = "Achievements/SpeedySavior";
    public const string SwiftDeliverance = "Achievements/SwiftDeliverance";
    public const string TheHerosPromise = "Achievements/TheHerosPromise";
    public const string TotalAnnihilation = "Achievements/TotalAnnihilation";
    public const string UnscathedVictory = "Achievements/UnscathedVictory";
    public const string AchievementsScreen = "Achievements/AchievementMenu";
    public const string AchievementsButton = "Achievements/Achievement";

    //FONTS
    public const string MainFont = "Fonts/PressStart2P";
    public const string SmallFont = "Fonts/Font";
    
    // BREAKABLE WALL
    public const string BreakableWallHole = "BreakableWall/Break";
    public const string BreakableWallStones = "BreakableWall/Stones";
    public const string BreakableWallHorizontalStones = "BreakableWall/HorizontalStones";
    public const string BreakableWallHorizontalHole = "BreakableWall/BreakHorizontal";
    
    // OTHER SMALL TEXTURES
    public const string PressurePlateTexture = "Enviroment/PressurePlate/pressure_plate";

    // HUD TEXTURE FILES
    public const string HudAllyTexture = "NewHud/AllySprite";
    public const string HudPlayerTexture = "NewHud/PlayerSprite";
    public const string HudHealthTexture = "NewHud/hearts";
    public const string HudManaTexture = "NewHud/ValueBlue_120x8";
    public const string HudManaBackground = "NewHud/ValueBar_128x16";
    public const string HudHealthBackground = "NewHud/CharacterBox_56x57";
    public const string HudSpriteBackground = "NewHud/RectangleBox_96x96";
    public const string HudInventoryBar = "NewHud/HealthBarPanel_160x41";
    public const string HudInventorySlot = "NewHud/HotkeyBox_34x34";
    public const string HudGoldCoin = "NewHud/icon20";
    public const string HudGoldBackground = "NewHud/TitleBox_64x16";
    public const string HudHighlight = "NewHud/HighlightSlot_26x26";
    public const string TextfieldBackground = "textfieldBackground";

    // BACKPACK TEXTURE FILES
    public const string BackPackGoldenSlot = "NewHud/MenusBox_34x34";
    public const string BackPackCorner = "NewHud/CornerKnot_14x14";
    public const string BackPackPetSprite = "PetSprites/armored_idle";
    public const string BackPackDistance = "NewHud/AttributesBar_41x9";

    public const string BackPackPetHeal = "NewHud/PetIcons/release_v1.2-single_2";
    public const string BackPackPetArmor = "NewHud/PetIcons/release_v1.2-single_7";
    public const string BackPackPetAttack = "NewHud/PetIcons/release_v1.2-single_63";
    public const string BackPackPetSpell = "NewHud/PetIcons/release_v1.2-single_54";

    // MAP FILES
    // TECH DEMO
    public const string TechDemoBackground = "TiledData/TechDemo_Background.csv";
    public const string TechDemoCarpet = "TiledData/TechDemo_Carpet.csv";
    public const string TechDemoWalls = "TiledData/TechDemo_Walls.csv";
    public const string TechDemoDesign = "TiledData/TechDemo_Design.csv";
    public const string TechDemoSpiderwebs = "TiledData/TechDemo_Spiderweb.csv";
    public const string TechDemoCollision = "TiledData/TechDemo_Collision.csv";
    
    // CROSS
    public const string CrossBackground = "TiledData/Cross/Layer_Background.csv";
    public const string CrossCarpet = "TiledData/Cross/Layer_Carpet.csv";
    public const string CrossWalls = "TiledData/Cross/Layer_Walls.csv";
    public const string CrossDesign = "TiledData/Cross/Layer_Design.csv";
    public const string CrossSpiderweb = "TiledData/Cross/Layer_Spiderweb.csv";
    public const string CrossCleared = "TiledData/Cross/Layer_Cleared.csv";
    public const string CrossCollision = "TiledData/Cross/Layer_Collision.csv";
    public const string CrossDoor = "TiledData/Cross/Layer_Door.csv";

    // DEAD END
    // LEFT
    public const string DeadEndLeftBackground = "TiledData/DeadEnd/Left/Layer_Background.csv";
    public const string DeadEndLeftCarpet = "TiledData/DeadEnd/Left/Layer_Carpet.csv";
    public const string DeadEndLeftWalls = "TiledData/DeadEnd/Left/Layer_Walls.csv";
    public const string DeadEndLeftDesign = "TiledData/DeadEnd/Left/Layer_Design.csv";
    public const string DeadEndLeftSpiderweb = "TiledData/DeadEnd/Left/Layer_Spiderweb.csv";
    public const string DeadEndLeftCleared = "TiledData/DeadEnd/Left/Layer_Cleared.csv";
    public const string DeadEndLeftCollision = "TiledData/DeadEnd/Left/Layer_Collision.csv";
    public const string DeadEndLeftDoor = "TiledData/DeadEnd/Left/Layer_Door.csv";

    // RIGHT
    public const string DeadEndRightBackground = "TiledData/DeadEnd/Right/Layer_Background.csv";
    public const string DeadEndRightCarpet = "TiledData/DeadEnd/Right/Layer_Carpet.csv";
    public const string DeadEndRightWalls = "TiledData/DeadEnd/Right/Layer_Walls.csv";
    public const string DeadEndRightDesign = "TiledData/DeadEnd/Right/Layer_Design.csv";
    public const string DeadEndRightSpiderweb = "TiledData/DeadEnd/Right/Layer_Spiderweb.csv";
    public const string DeadEndRightCleared = "TiledData/DeadEnd/Right/Layer_Cleared.csv";
    public const string DeadEndRightCollision = "TiledData/DeadEnd/Right/Layer_Collision.csv";
    public const string DeadEndRightDoor = "TiledData/DeadEnd/Right/Layer_Door.csv";

    // TOP
    public const string DeadEndTopBackground = "TiledData/DeadEnd/Top/Layer_Background.csv";
    public const string DeadEndTopCarpet = "TiledData/DeadEnd/Top/Layer_Carpet.csv";
    public const string DeadEndTopWalls = "TiledData/DeadEnd/Top/Layer_Walls.csv";
    public const string DeadEndTopDesign = "TiledData/DeadEnd/Top/Layer_Design.csv";
    public const string DeadEndTopSpiderweb = "TiledData/DeadEnd/Top/Layer_Spiderweb.csv";
    public const string DeadEndTopCleared = "TiledData/DeadEnd/Top/Layer_Cleared.csv";
    public const string DeadEndTopCollision = "TiledData/DeadEnd/Top/Layer_Collision.csv";
    public const string DeadEndTopDoor = "TiledData/DeadEnd/Top/Layer_Door.csv";

    // BOTTOM
    public const string DeadEndBottomBackground = "TiledData/DeadEnd/Bottom/Layer_Background.csv";
    public const string DeadEndBottomCarpet = "TiledData/DeadEnd/Bottom/Layer_Carpet.csv";
    public const string DeadEndBottomWalls = "TiledData/DeadEnd/Bottom/Layer_Walls.csv";
    public const string DeadEndBottomDesign = "TiledData/DeadEnd/Bottom/Layer_Design.csv";
    public const string DeadEndBottomSpiderweb = "TiledData/DeadEnd/Bottom/Layer_Spiderweb.csv";
    public const string DeadEndBottomCleared = "TiledData/DeadEnd/Bottom/Layer_Cleared.csv";
    public const string DeadEndBottomCollision = "TiledData/DeadEnd/Bottom/Layer_Collision.csv";
    public const string DeadEndBottomDoor = "TiledData/DeadEnd/Bottom/Layer_Door.csv";
    
    // I SHAPE
    // HORIZONTAL
    public const string IShapeHorizontalBackground = "TiledData/IShape/Horizontal/Layer_Background.csv";
    public const string IShapeHorizontalCarpet = "TiledData/IShape/Horizontal/Layer_Carpet.csv";
    public const string IShapeHorizontalWalls = "TiledData/IShape/Horizontal/Layer_Walls.csv";
    public const string IShapeHorizontalDesign = "TiledData/IShape/Horizontal/Layer_Design.csv";
    public const string IShapeHorizontalSpiderweb = "TiledData/IShape/Horizontal/Layer_Spiderweb.csv";
    public const string IShapeHorizontalCleared = "TiledData/IShape/Horizontal/Layer_Cleared.csv";
    public const string IShapeHorizontalCollision = "TiledData/IShape/Horizontal/Layer_Collision.csv";
    public const string IShapeHorizontalDoor = "TiledData/IShape/Horizontal/Layer_Door.csv";

    // VERTICAL
    public const string IShapeVerticalBackground = "TiledData/IShape/Vertical/Layer_Background.csv";
    public const string IShapeVerticalCarpet = "TiledData/IShape/Vertical/Layer_Carpet.csv";
    public const string IShapeVerticalWalls = "TiledData/IShape/Vertical/Layer_Walls.csv";
    public const string IShapeVerticalDesign = "TiledData/IShape/Vertical/Layer_Design.csv";
    public const string IShapeVerticalSpiderweb = "TiledData/IShape/Vertical/Layer_Spiderweb.csv";
    public const string IShapeVerticalCleared = "TiledData/IShape/Vertical/Layer_Cleared.csv";
    public const string IShapeVerticalCollision = "TiledData/IShape/Vertical/Layer_Collision.csv";
    public const string IShapeVerticalDoor = "TiledData/IShape/Vertical/Layer_Door.csv";

    // L SHAPE
    // LEFT TOP
    public const string LShapeLeftTopBackground = "TiledData/LShape/LeftTop/Layer_Background.csv";
    public const string LShapeLeftTopCarpet = "TiledData/LShape/LeftTop/Layer_Carpet.csv";
    public const string LShapeLeftTopWalls = "TiledData/LShape/LeftTop/Layer_Walls.csv";
    public const string LShapeLeftTopDesign = "TiledData/LShape/LeftTop/Layer_Design.csv";
    public const string LShapeLeftTopSpiderweb = "TiledData/LShape/LeftTop/Layer_Spiderweb.csv";
    public const string LShapeLeftTopCleared = "TiledData/LShape/LeftTop/Layer_Cleared.csv";
    public const string LShapeLeftTopCollision = "TiledData/LShape/LeftTop/Layer_Collision.csv";
    public const string LShapeLeftTopDoor = "TiledData/LShape/LeftTop/Layer_Door.csv";

    // LEFT BOTTOM
    public const string LShapeLeftBottomBackground = "TiledData/LShape/LeftBottom/Layer_Background.csv";
    public const string LShapeLeftBottomCarpet = "TiledData/LShape/LeftBottom/Layer_Carpet.csv";
    public const string LShapeLeftBottomWalls = "TiledData/LShape/LeftBottom/Layer_Walls.csv";
    public const string LShapeLeftBottomDesign = "TiledData/LShape/LeftBottom/Layer_Design.csv";
    public const string LShapeLeftBottomSpiderweb = "TiledData/LShape/LeftBottom/Layer_Spiderweb.csv";
    public const string LShapeLeftBottomCleared = "TiledData/LShape/LeftBottom/Layer_Cleared.csv";
    public const string LShapeLeftBottomCollision = "TiledData/LShape/LeftBottom/Layer_Collision.csv";
    public const string LShapeLeftBottomDoor = "TiledData/LShape/LeftBottom/Layer_Door.csv";

    // RIGHT TOP
    public const string LShapeRightTopBackground = "TiledData/LShape/RightTop/Layer_Background.csv";
    public const string LShapeRightTopCarpet = "TiledData/LShape/RightTop/Layer_Carpet.csv";
    public const string LShapeRightTopWalls = "TiledData/LShape/RightTop/Layer_Walls.csv";
    public const string LShapeRightTopDesign = "TiledData/LShape/RightTop/Layer_Design.csv";
    public const string LShapeRightTopSpiderweb = "TiledData/LShape/RightTop/Layer_Spiderweb.csv";
    public const string LShapeRightTopCleared = "TiledData/LShape/RightTop/Layer_Cleared.csv";
    public const string LShapeRightTopCollision = "TiledData/LShape/RightTop/Layer_Collision.csv";
    public const string LShapeRightTopDoor = "TiledData/LShape/RightTop/Layer_Door.csv";

    // RIGHT BOTTOM
    public const string LShapeRightBottomBackground = "TiledData/LShape/RightBottom/Layer_Background.csv";
    public const string LShapeRightBottomCarpet = "TiledData/LShape/RightBottom/Layer_Carpet.csv";
    public const string LShapeRightBottomWalls = "TiledData/LShape/RightBottom/Layer_Walls.csv";
    public const string LShapeRightBottomDesign = "TiledData/LShape/RightBottom/Layer_Design.csv";
    public const string LShapeRightBottomSpiderweb = "TiledData/LShape/RightBottom/Layer_Spiderweb.csv";
    public const string LShapeRightBottomCleared = "TiledData/LShape/RightBottom/Layer_Cleared.csv";
    public const string LShapeRightBottomCollision = "TiledData/LShape/RightBottom/Layer_Collision.csv";
    public const string LShapeRightBottomDoor = "TiledData/LShape/RightBottom/Layer_Door.csv";

    // T SHAPE
    // LEFT
    public const string TShapeLeftBackground = "TiledData/TShape/Left/Layer_Background.csv";
    public const string TShapeLeftCarpet = "TiledData/TShape/Left/Layer_Carpet.csv";
    public const string TShapeLeftWalls = "TiledData/TShape/Left/Layer_Walls.csv";
    public const string TShapeLeftDesign = "TiledData/TShape/Left/Layer_Design.csv";
    public const string TShapeLeftSpiderweb = "TiledData/TShape/Left/Layer_Spiderweb.csv";
    public const string TShapeLeftCleared = "TiledData/TShape/Left/Layer_Cleared.csv";
    public const string TShapeLeftCollision = "TiledData/TShape/Left/Layer_Collision.csv";
    public const string TShapeLeftDoor = "TiledData/TShape/Left/Layer_Door.csv";

    // RIGHT
    public const string TShapeRightBackground = "TiledData/TShape/Right/Layer_Background.csv";
    public const string TShapeRightCarpet = "TiledData/TShape/Right/Layer_Carpet.csv";
    public const string TShapeRightWalls = "TiledData/TShape/Right/Layer_Walls.csv";
    public const string TShapeRightDesign = "TiledData/TShape/Right/Layer_Design.csv";
    public const string TShapeRightSpiderweb = "TiledData/TShape/Right/Layer_Spiderweb.csv";
    public const string TShapeRightCleared = "TiledData/TShape/Right/Layer_Cleared.csv";
    public const string TShapeRightCollision = "TiledData/TShape/Right/Layer_Collision.csv";
    public const string TShapeRightDoor = "TiledData/TShape/Right/Layer_Door.csv";

    // TOP
    public const string TShapeTopBackground = "TiledData/TShape/Top/Layer_Background.csv";
    public const string TShapeTopCarpet = "TiledData/TShape/Top/Layer_Carpet.csv";
    public const string TShapeTopWalls = "TiledData/TShape/Top/Layer_Walls.csv";
    public const string TShapeTopDesign = "TiledData/TShape/Top/Layer_Design.csv";
    public const string TShapeTopSpiderweb = "TiledData/TShape/Top/Layer_Spiderweb.csv";
    public const string TShapeTopCleared = "TiledData/TShape/Top/Layer_Cleared.csv";
    public const string TShapeTopCollision = "TiledData/TShape/Top/Layer_Collision.csv";
    public const string TShapeTopDoor = "TiledData/TShape/Top/Layer_Door.csv";

    // BOTTOM
    public const string TShapeBottomBackground = "TiledData/TShape/Bottom/Layer_Background.csv";
    public const string TShapeBottomCarpet = "TiledData/TShape/Bottom/Layer_Carpet.csv";
    public const string TShapeBottomWalls = "TiledData/TShape/Bottom/Layer_Walls.csv";
    public const string TShapeBottomDesign = "TiledData/TShape/Bottom/Layer_Design.csv";
    public const string TShapeBottomSpiderweb = "TiledData/TShape/Bottom/Layer_Spiderweb.csv";
    public const string TShapeBottomCleared = "TiledData/TShape/Bottom/Layer_Cleared.csv";
    public const string TShapeBottomCollision = "TiledData/TShape/Bottom/Layer_Collision.csv";
    public const string TShapeBottomDoor = "TiledData/TShape/Bottom/Layer_Door.csv";

    // CORRIDOR FILES
    // HORIZONTAL
    public const string CorridorVerticalBackground = "TiledData/Corridor/CorridorVertical/Layer_Background.csv";
    public const string CorridorVerticalCarpet = "TiledData/Corridor/CorridorVertical/Layer_Carpet.csv";
    public const string CorridorVerticalWall = "TiledData/Corridor/CorridorVertical/Layer_Wall.csv";
    public const string CorridorVerticalDesign = "TiledData/Corridor/CorridorVertical/Layer_Design.csv";
    public const string CorridorVerticalSpiderweb = "TiledData/Corridor/CorridorVertical/Layer_Spiderweb.csv";
    public const string CorridorVerticalCollision = "TiledData/Corridor/CorridorVertical/Layer_Collision.csv";
    
    // VERTICAL
    public const string CorridorHorizontalBackground = "TiledData/Corridor/CorridorHorizontal/Layer_Background.csv";
    public const string CorridorHorizontalCarpet = "TiledData/Corridor/CorridorHorizontal/Layer_Carpet.csv";
    public const string CorridorHorizontalWall = "TiledData/Corridor/CorridorHorizontal/Layer_Wall.csv";
    public const string CorridorHorizontalDesign = "TiledData/Corridor/CorridorHorizontal/Layer_Design.csv";
    public const string CorridorHorizontalSpiderweb = "TiledData/Corridor/CorridorHorizontal/Layer_Spiderweb.csv";
    public const string CorridorHorizontalCollision = "TiledData/Corridor/CorridorHorizontal/Layer_Collision.csv";

    // BREAKABLE WALL
    public const string BreakableWallBackground = "TiledData/BreakableWall/Layer_Background.csv";
    public const string BreakableWallWalls = "TiledData/BreakableWall/Layer_Walls.csv";
    public const string BreakableWallDesign = "TiledData/BreakableWall/Layer_Design.csv";
    public const string BreakableWallSpiderweb = "TiledData/BreakableWall/Layer_Spiderweb.csv";
    public const string BreakableWallCollision = "TiledData/BreakableWall/Layer_Collision.csv";
    
    // MAP TEXTURE ATLAS
    public const string MainMapTextureAtlas = "TiledData/TextureAtlas/MainAtlas";
    public const string SpiderwebTextureAtlas = "TiledData/TextureAtlas/SpiderwebAtlas";
    public const string DesignTextureAtlas = "TiledData/TextureAtlas/DesignAtlas";

    //WINNING SCREEN
    public const string WinningScreen = "WinningScreen";

    //GAME OVER SCREEN
    public const string GameOverScreen = "GameOverScreen";
    public const string RetryButton = "RetryButton";
    
    // Shop
    public const string ShopBackground = "Shop/BackgroundShop";
    public const string ShopBackground6Fields = "Shop/BackgroundShop6Fields";
    public const string ShopUpgradeButton = "Shop/UpgradeButton";
    public const string ShopBuyButton = "Shop/BuyButton";
    public const string ShopSoldButton = "Shop/SoldButton";
    public const string ShopRefillButton = "Shop/RefillButton";
    public const string ShopNextButton =  "Shop/NextButton";
    public const string ShopPreviousButton = "Shop/PreviousButton";
    public const string ShopResumeButton = "Shop/ResumeButton";
    public const string ShopUnavailableButton = "Shop/UnavailableButton";
    public const string PetIcon = "Shop/pet";

    public const string KnightSwordLore = "Shop/KnightSwordLore";
    public const string BattleAxeLore = "Shop/BattleAxeLore";
    public const string WyvernSlayerLore = "Shop/WyvernSlayerLore";
    public const string FlailLore = "Shop/FlailLore";
    public const string DaggerLore = "Shop/DaggerLore";
    
    public const string HolySwordsLore = "Shop/HolySwordsLore";
    public const string FirebirdLore = "Shop/FirebirdLore";
    public const string HealingPotionLore = "Shop/HealingPotionLore";
    public const string ManaPotionLore = "Shop/ManaPotionLore";
    public const string BombLore= "Shop/BombLore";
    
    public const string PotionOfLifeLore = "Shop/PotionOfLifeLore";
    public const string IceShardLore = "Shop/IceSpikesLore";
    public const string SpeedRingLore = "Shop/SpeedRingLore";
    public const string HealthNecklaceLore = "Shop/HealthNecklaceLore";
    public const string ManaBraceletLore = "Shop/ManaBraceletLore";
    public const string PetLore = "Shop/PetLore";
    
}