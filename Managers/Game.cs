using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Game.Statistiken;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;
using TheDarkKnight.Game.Items;
using System.IO;
using TheDarkKnight.Data;

namespace TheDarkKnight.Managers;

/// <summary>
/// Represents the Game
/// </summary>
public class Game
{
    public GameObjectManager GameObjectManager {get;}
    private readonly ContentManager _contentManager;
    public int PlayerObjectId { get; private set; }

    private RoomManager roomManager { get; set; }

    public Texture2D _background { get; private set; }
    public RunStatistics _runStatistics { get; private set; } = new();
    public OverallStatistics _overallStatistics { get; private set; } = new();
    public Achievements _achievements { get; private set; } = new();
    
    private uint _frameCounter = 0;

    /// <summary>
    /// Initializes the Game
    /// </summary>
    /// <param name="content">Content Pipeline needed to load GameObjects and the Map</param>
    /// <param name="managerSaveData">Manager Save Data to continue previous game</param>
    /// <param name="setGameState"></param>
    public Game(ContentManager content, Action<GameState> setGameState, ManagerData managerSaveData = null)
    {
        GameGlobals._game = this;
        GameObjectManager = managerSaveData is null ? new GameObjectManager() : new GameObjectManager(managerSaveData);
        _contentManager = content;
        
        GameGlobals._gameObjectManager = GameObjectManager;
        GameGlobals._contentManager = _contentManager;
        GameGlobals._spriteFont = _contentManager.Load<SpriteFont>(Paths.Font);
        GameGlobals._pathfinderManager = new Pathfinding.PathfinderManager();
        GameGlobals._fpsManager = new FpsManager();
    
        LoadTileMaps(managerSaveData);
        if (managerSaveData is null) {
            LoadCharacters(setGameState);
            LoadStationaryObjects();
            GameGlobals.roomManager.EnterFirstRoom();
            if (GameGlobals._gameType == GameType.TechDemo)
            {
                
                LoadEnemies(); // needs Game.Globals  to be initialized
                LoadTestItems();
                GameObjectsSpawnerManager.SpawnEnemiesForTechDemo();
            }
            GameGlobals.IsGameOver = false;
        } else {
            LoadGame();
            
            
            
        }

        LoadDebugConsoleCommands();

        // Load persistent data here, since this constructor is called by the ScreenManager before switching to the
        // AchievementScreen, but the game is not loaded -> Game.Load() is not executed
        if (File.Exists(Path.Combine(Paths.SavesFolder, Paths.PersistentSaveFile)))
        {
            var persistentData = FileManager.ReadAndDeserialize<PersistentData>(
                            Path.Combine(Paths.SavesFolder, Paths.PersistentSaveFile));
            _overallStatistics = persistentData.overallStatistics;
            _achievements = persistentData.achievements;
        }
        _achievements.AddDebugOptions();
        
        SaveGame();
    }
    
    /// <summary>
    /// Called by ScreenManager to update the Game
    /// </summary>
    /// <param name="gameTime">Most updates will be time-sensitive</param>
    public void UpdateGame(GameTime gameTime)
    {
        _runStatistics.UpdateTimeSpent((float)gameTime.ElapsedGameTime.TotalSeconds);
        // Only update illegal map for spawning and pathfinding every few Frames
        GameObjectManager.UpdateAllObjects(gameTime);
        if (_frameCounter % 13 == 0)
        {
            GameGlobals._pathfinderManager.Update();
        }

        if (_frameCounter % 17 == 0)
        {
            GameObjectsSpawnerManager.UpdateRoomData();
        }
        GameGlobals._gameTime = gameTime;
        GameGlobals._fpsManager.Update(gameTime);

        _frameCounter += 1;
    }

    /// <summary>
    /// Called by ScreenManager to save the Game
    /// </summary>
    public void SaveGame()
    {
        _overallStatistics.Update(_runStatistics);
        _achievements.Update(_overallStatistics, _runStatistics);

        var runSpecificData = new RunSpecificData
        {
            coreGameObjects = GameGlobals._gameObjectManager.GetAllCoreGameObjects(),
            runStatistics = _runStatistics,
        };

        FileManager.WriteAndSerialize(
            Path.Combine(Paths.SavesFolder, Paths.CurrentSaveFile),
            runSpecificData
        );

        // Also save the current room
        roomManager.SaveCurrentLocation();

        var managerData = new ManagerData();
        managerData.gameType = GameGlobals._gameType;
        GameGlobals._gameObjectManager.PopulateManagerSaveData(managerData);
        GameGlobals.roomManager.PopulateManagerSaveData(managerData);
        FileManager.WriteAndSerialize(
            Path.Combine(Paths.SavesFolder, Paths.CurrentSaveFileManagers),
            managerData
        );

        var persistentData = new PersistentData
        {
            achievements = _achievements,
            overallStatistics = _overallStatistics
        };

        FileManager.WriteAndSerialize(
            Path.Combine(Paths.SavesFolder, Paths.PersistentSaveFile),
            persistentData
        );
    }

    /// <summary>
    /// Called by ScreenManager to load a previously saved Game
    /// </summary>
    public void LoadGame()
    {        
        var runSpecificData = FileManager.ReadAndDeserialize<RunSpecificData>(Path.Combine(path1: Paths.SavesFolder,Paths.CurrentSaveFile));
        GameGlobals._gameObjectManager.ImportGameObjects(runSpecificData.coreGameObjects);

        _runStatistics = runSpecificData.runStatistics;
        
        // Also set the Game Globals
        foreach (var obj in GameGlobals._gameObjectManager.GetAllObjects()) {
            if (obj.obj is PlayerCharacter) {
                GameGlobals._playerObjectId = obj.ID;
                Console.WriteLine("Found Player on Load with ID: {0}", obj.ID);
            }
            if (obj.obj is Pet) {
                GameGlobals._petObjectId = obj.ID;
                Console.WriteLine("Found Pet on Load with ID: {0}", obj.ID);
            }
            if (obj.obj is Ally) {
                GameGlobals._allyObjectId = obj.ID;
                Console.WriteLine("Found Ally on Load with ID: {0}", obj.ID);
            }
            if (obj.obj is DarkKnightEnemy) {
                GameGlobals._darkKnightObjectId = obj.ID;
                Console.WriteLine("Found DarkKnight on Load with ID: {0}", obj.ID);
            }
        }
    }

    /// <summary>
    /// Helper Function used to Load the Map during Initialization of the Game
    /// </summary>
    private void LoadTileMaps(ManagerData managerSaveData)
    {
        
        // Here all rooms are created and loaded inside the linked list. At this point in time we only have 1 room.
        roomManager = managerSaveData is null ? new RoomManager(RoomSize.Size.X, RoomSize.Size.Y) : new RoomManager(managerSaveData);        
        GameGlobals.roomManager = roomManager;
        GameObjectsSpawnerManager.UpdateRoomData();
        
        var background = _contentManager.Load<Texture2D>("BetaBackground");
        _background = background;
    }

    /// <summary>
    /// Helper Method to Load Characters like the Player, Ally, Merchant, (Dark Knight?)
    /// </summary>
    private void LoadCharacters(Action<GameState> setGameState)
    {
        // Build the PlayerCharacter Object out of its Components and add it to the GameObjectManager
        var playerObjectTemp = new PlayerCharacter(setGameState);
        playerObjectTemp.SetGameObjectInitialPosition(GameGlobals.roomManager.GetCurrentRoomObject().SpawnPosition);
        PlayerObjectId = GameObjectManager.AddGameObject(playerObjectTemp);
        GameGlobals._playerObjectId = PlayerObjectId;

        
        var allyObjectTemp = new Ally(GameGlobals.roomManager.GetCurrentRoomObject().SpawnPosition + new Vector2(250, 50));
        GameGlobals._allyObjectId = GameObjectManager.AddGameObject(allyObjectTemp);
        
        var petObjectTemp = new Pet(GameGlobals.roomManager.GetCurrentRoomObject().SpawnPosition + new Vector2(250, 100));
        
        // pet has to be bought first
        if (GameGlobals._gameType == GameType.NormalGame)
        {
            petObjectTemp._isActive = false;
        }
        
        GameGlobals._petObjectId = GameObjectManager.AddGameObject(petObjectTemp);
        
        var darkKnightObjectTemp = new DarkKnightEnemy(Vector2.Zero);
        darkKnightObjectTemp.ChooseRandomSpawnPoint();
        GameGlobals._darkKnightObjectId = GameObjectManager.AddGameObject(darkKnightObjectTemp);

        if (GameGlobals._gameType == GameType.TechDemo)
        {
            var merchant = new Merchant();
            merchant.SetGameObjectInitialPosition(new Vector2(1700, 1900));
            GameGlobals._merchantObjectId = GameObjectManager.AddGameObject(merchant);
        }
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
            .PlayerInventory.AddItem(GameGlobals._itemManager._items[ItemSubType.HealingPotion1]);
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
            .PlayerInventory.AddItem(GameGlobals._itemManager._items[ItemSubType.ManaPotion1]);
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
            .PlayerInventory.AddItem(GameGlobals._itemManager._items[ItemSubType.KnightSword]);
        ((PlayerCharacter)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)).State
            .PlayerInventory.AddItem(GameGlobals._itemManager._items[ItemSubType.PotionOfLife]);
        var ally = (Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId);
        ally.AllyInventory.AddToInventory(GameGlobals._itemManager._items[ItemSubType.IceSpikes]);
        ally.AllyInventory.AddToInventory(GameGlobals._itemManager._items[ItemSubType.Healing]);
    }

    /// <summary>
    /// Helper Method to Load Stationary Objects like chests and traps
    /// </summary>
    private void LoadStationaryObjects()
    {
    }

    /// <summary>
    /// Helper Method to Load all Enemies
    /// </summary>
    private void LoadEnemies()
    { 
        //GameObjectsSpawnerManager.SpawnRandomEnemies(250, 300);
    }

    /// <summary>
    /// Spawns a few Items for test purposes, to be removed later.
    /// </summary>
    private void LoadTestItems()
    {

        var techDemoSize = GameGlobals.roomManager.GetCurrentRoomObject().RoomSize;
        // SPREAD GOLD
        for (int x = ((techDemoSize.X + techDemoSize.Width) * 32) / 2; x < (techDemoSize.X + techDemoSize.Width) * 32; x += 128)
        {
            for (int y = ((techDemoSize.Y + techDemoSize.Height) * 32) / 2; y < (techDemoSize.Y + techDemoSize.Height) * 32; y += 128)
            {
                var coinItem = ItemSpawner.CreateGold(new Vector2(x, y));
                GameObjectManager.AddGameObject(coinItem);
            }
        }

        // -------------------------------------------------------------------
        // SPAWN MANA STUFF
        var healPotion1 = ItemSpawner.CreateHealingPotion1(new Vector2(100, 1000));
        GameObjectManager.AddGameObject(healPotion1);
        
        var healPotion2 = ItemSpawner.CreateHealingPotion2(new Vector2(100, 1100));
        GameObjectManager.AddGameObject(healPotion2);
        
        var manaPotion1 = ItemSpawner.CreateManaPotion1(new Vector2(200, 1000));
        GameObjectManager.AddGameObject(manaPotion1);
        
        var manaPotion2 = ItemSpawner.CreateManaPotion2(new Vector2(200, 1100));
        GameObjectManager.AddGameObject(manaPotion2);

        for (int x = 100; x <= 1100; x += 100)
        {
            var mysticalFlower = ItemSpawner.CreateMysticalFlower(new Vector2(x, 1200));
            GameObjectManager.AddGameObject(mysticalFlower);
            
            var potionOfLife = ItemSpawner.CreatePotionOfLife(new Vector2(x, 1300));
            GameObjectManager.AddGameObject(potionOfLife);
            
            var rune1 = ItemSpawner.CreateSpiritRune(new Vector2(x, 1400));
            GameObjectManager.AddGameObject(rune1);
            
            var rune2 = ItemSpawner.CreateFrostRune(new Vector2(x, 1450));
            GameObjectManager.AddGameObject(rune2);
            
            var rune3 = ItemSpawner.CreateWindRune(new Vector2(x, 1500));
            GameObjectManager.AddGameObject(rune3);
            
            var rune4 = ItemSpawner.CreateArcaneRune(new Vector2(x, 1550));
            GameObjectManager.AddGameObject(rune4);
            
            var rune5 = ItemSpawner.CreateVitalityRune(new Vector2(x, 1600));
            GameObjectManager.AddGameObject(rune5);
        }

        var bloddyKey = ItemSpawner.CreateBloddyKey(new Vector2(300, 1000));
        GameObjectManager.AddGameObject(bloddyKey);
        
        var bomb = ItemSpawner.CreateBomb(new Vector2(300 - 30, 1100 - 30));
        GameObjectManager.AddGameObject(bomb);
        
        
        
        // -------------------------------------------------------------------
        // SPAWN SWORDS
        var swordItem = ItemSpawner.CreateWyvernSlayer(new Vector2(2000, 2200));
        GameObjectManager.AddGameObject(swordItem);
        
        var swordItem2 = ItemSpawner.CreateKnightSword(new Vector2(2100, 2200));
        GameObjectManager.AddGameObject(swordItem2);
        
        var dagger = ItemSpawner.CreateDagger(new Vector2(2200, 2200));
        GameObjectManager.AddGameObject(dagger);
        
        var flail = ItemSpawner.CreateFlail(new Vector2(2300, 2200));
        GameObjectManager.AddGameObject(flail);
        
        var battleAxe = ItemSpawner.CreateBattleAxe(new Vector2(2400, 2200));
        GameObjectManager.AddGameObject(battleAxe);

        
        
        // -------------------------------------------------------------------
        // SPAWN PERMANENT ITEMS
        var permanentItem1 = ItemSpawner.CreateSpeedRing(new Vector2(500, 1000));
        GameObjectManager.AddGameObject(permanentItem1);
        
        var permanentItem2 = ItemSpawner.CreateIceShard(new Vector2(600, 1000));
        GameObjectManager.AddGameObject(permanentItem2);
        
        var permanentItem3 = ItemSpawner.CreateHealthNecklace(new Vector2(600, 1100));
        GameObjectManager.AddGameObject(permanentItem3);
        
        var manaBracelet = ItemSpawner.CreateManaBracelet(new Vector2(500, 1100));
        GameObjectManager.AddGameObject(manaBracelet);
        
        
        // -------------------------------------------------------------------
        // SPAWN SPELLS
        var fireSpell = ItemSpawner.CreateFirebird(new Vector2(1000, 1000));
        GameObjectManager.AddGameObject(fireSpell);

        var iceSpell = ItemSpawner.CreateIceSpikes(new Vector2(1000, 1100));
        GameObjectManager.AddGameObject(iceSpell);

        var swordSpell = ItemSpawner.CreateHolySwords(new Vector2(1100, 1000));
        GameObjectManager.AddGameObject(swordSpell);
        
        var healSpell = ItemSpawner.CreateHealing(new Vector2(1100, 1100));
        GameObjectManager.AddGameObject(healSpell);
        
        // -------------------------------------------------------------------
    }

    private void LoadDebugConsoleCommands() {
        GameGlobals._debugConsole.Add(
            "killall","kills all enemies and deactivates them", () => {
                foreach (var enemy in GameGlobals._gameObjectManager.GetEnemies()) 
                {
                    enemy.TakeDamage(1000);
                    enemy.SetActive(false);
                    GameGlobals._runStatistics.AddEnemyKilled();
                } 
                GameGlobals._enemyWave.OnAllWavesCleared();
            }
            );
        
        GameGlobals._debugConsole.Add(
            "killallregular","kills all enemies except for the dark knight and deactivates them", () => 
            {
                foreach (var enemy in GameGlobals._gameObjectManager.GetEnemiesWithoutDarkKnight()) {
                    enemy.TakeDamage(1000);
                    enemy.SetActive(false);
                }
            }
            );

        GameGlobals._debugConsole.Add(
            "spawn1k", "Spawns 1000 random enemies for the tech demo in rectangular shape.", 
            GameObjectsSpawnerManager.SpawnEnemiesForTechDemo
            );
        
        GameGlobals._debugConsole.Add(
            "killally", "Kills our ally",
            () =>
            {
                var ally = (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId) as Ally);
                ally!.TakeDamage(1000);
                ally.TriggerDamageAnimation(GameGlobals._gameTime);
            });
        
        GameGlobals._debugConsole.Add(
            "killpet", "Kills our pet",
            () =>
            {
                var pet = (GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId) as Pet);
                pet!.TakeDamage(1000);
                pet.TriggerDamageAnimation(GameGlobals._gameTime);
            });

    }
}