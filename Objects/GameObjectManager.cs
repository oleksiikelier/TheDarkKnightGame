using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Data;
using TheDarkKnight.Game.Character;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.Interfaces;
using TheDarkKnight.Managers.Pathfinding;

namespace TheDarkKnight.Objects
{
    public class GameObjectManager
    {
        private int _objectIdCounter = 0;
        private Dictionary<int, GameObject> _objects; // Store objects with their IDs

        // All Objects which should be deleted at the end of Frame
        private List<int> _toBeDeletedAtEndOfUpdate = [];
        private SpatialHash spatialHash;
        private Path[] debugpaths = [new Path(), new Path(), new Path()];

        public GameObjectManager()
        {
            _objects = [];
            spatialHash = new SpatialHash();
        }

        public GameObjectManager(ManagerData managerData) {
            Console.WriteLine("Rebuilding GameObjectManager from existing data");
            _objectIdCounter = managerData.gameObjectManagerId;
            _objects = [];
            spatialHash = new SpatialHash();
        }

        /// <summary>
        /// Adds a GameObject to the QuadTree and assigns it a unique ID.
        /// </summary>
        /// <param name="obj">The GameObject to add.</param>
        /// <returns>The ID assigned to the GameObject.</returns>
        public int AddGameObject(GameObject obj)
        {
            int id = ++_objectIdCounter;
            obj._id = id;
            _objects.Add(id, obj);
            obj.UpdateOwnerId();
            obj.Initialize();
            spatialHash.AddGameObject(obj);
            return id;
        }
        
        /// <summary>
        /// Retrieves a GameObject by its unique ID.
        /// </summary>
        /// <param name="id">The ID of the GameObject to retrieve.</param>
        /// <returns>The GameObject with the given ID.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if the GameObject is not found.</exception>
        public GameObject GetGameObjectById(int id)
        {
            if (_objects.TryGetValue(id, out var gameObject))
            {
                return gameObject;
            }
            else
            {
                throw new KeyNotFoundException($"GameObject with ID {id} not found. @GameObjectByID in GameObjectManager.cs");
            }
        }


        /// <summary>
        /// Returns true if the given ID exists as Key in the _objects dictionary, otherwise false
        /// </summary>
        /// <param name="id">id which will be checked</param>
        /// <returns></returns>
        public bool ExistsObjectWithId(int id)
        {
            return _objects.ContainsKey(id);
        }
        
        /// <summary>
        /// Removes a GameObject from the GamObjectManager and deactivates it.
        /// </summary>
        /// <param name="gameObject">The GameObject to remove.</param>
        public void RemoveGameObject(GameObject gameObject)
        {
            if (gameObject != null)
            {
                _toBeDeletedAtEndOfUpdate.Add(gameObject._id);
                gameObject._isActive = false; // Deaktiviert das Objekt
            }
        }


        /// <summary>
        /// Retrieves all GameObjects of a specific type that exist.
        /// </summary>
        /// <param name="objectType">The type of GameObjects to retrieve.</param>
        /// <returns>A list of GameObjects matching the given type.</returns>
        public List<GameObject> GetGameObjectsByType(GameObjectType objectType)
        {
            List<GameObject> resultList = new List<GameObject>();

            foreach ((int id, GameObject obj) in _objects)
            {
                if (obj._objectType == objectType && obj._isActive)
                {
                    resultList.Add(obj);
                }
            }

            return resultList;
        }

        /// <summary>
        /// Retrieves all enemies within the world bounds.
        /// </summary>
        /// <returns>A list of Enemy objects.</returns>
        public List<Enemy> GetEnemies()
        {
            List<Enemy> enemies = new List<Enemy>();

            foreach ((int id, GameObject obj) in _objects)
            {
                if (obj is Enemy enemy)
                {
                    enemies.Add(enemy);
                }
            }

            return enemies;
        }
        
        

        public List<Enemy> GetEnemiesWithoutDarkKnight()
        {
            List<Enemy> enemies = new List<Enemy>();

            foreach ((int id, GameObject obj) in _objects)
            {
                if (obj is Enemy enemy and not DarkKnightEnemy)
                {
                    enemies.Add(enemy);
                }
            }

            return enemies;
        }

        /// <summary>
        /// Returns a list of all buffed enemies except for the dark knight.
        /// </summary>
        /// <returns></returns>
        public List<Enemy> GetAllBuffedEnemies()
        {
            List<Enemy> enemies = new List<Enemy>();

            foreach ((int id, GameObject obj) in _objects)
            {
                if (obj is Enemy { IsAttackBuffed: true, IsSpeedBuffed: true} enemy and not DarkKnightEnemy)
                {
                    enemies.Add(enemy);
                }
            }
            return enemies;
        }

        /// <summary>
        /// Returns a list of all buffed enemies except for the dark knight.
        /// </summary>
        /// <returns></returns>
        public List<Enemy> GetAllEnemiesWithoutDarkKnight()
        {
            List<Enemy> enemies = new List<Enemy>();

            foreach ((int id, GameObject obj) in _objects)
            {
                if (obj is Enemy enemy and not DarkKnightEnemy)
                {
                    enemies.Add(enemy);
                }
            }
            return enemies;
        }

        
        /// <summary>
        /// Updates all active GameObjects
        /// </summary>
        /// <param name="gameTime">The current GameTime instance.</param>
        public void UpdateAllObjects(GameTime gameTime)
        {
            // We need the ToList, as we may modify _objects during the update!
            // Causing C# to throw an error as it does not want that, so we fix the list during this update cycle
            // and only process changes in the next.
            foreach ((int id, GameObject obj) in _objects.ToList())
            {
                if (obj._isActive)
                {
                    obj.Update(gameTime);
                    // Ensure the objects position is updated in the Spatial Hash
                    spatialHash.UpdateGameObject(obj);
                }
            }
            
            foreach (var id in _toBeDeletedAtEndOfUpdate){
                spatialHash.RemoveGameObject(_objects[id]);
                _objects.Remove(id);
            }
            _toBeDeletedAtEndOfUpdate = [];
        }

        /// <summary>
        /// Draws all GameObjects with a DrawComponent within the world bounds.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch for rendering.</param>
        /// <param name="gameTime">The current GameTime instance.</param>
        public void DrawAllObjects(SpriteBatch spriteBatch, GameTime gameTime)
        {
            foreach ((int id, GameObject obj) in _objects)
            {   
                // Only Draw GameObjects, if they are Active.
                if (obj._isActive)
                {
                    obj.Draw(gameTime);
                }
            }
            spatialHash.DrawDebugInformation();

            // Temporary Debug, to see the pathfinder in action.
            foreach (var path in debugpaths) {
                path.Draw();
            }
        }

        /// <summary>
        /// Gets all GameObjects within the Radius of the position
        /// </summary>
        /// <param name="position"></param>
        /// <param name="radius"></param>
        /// <returns></returns>
        public List<GameObject> GetObjectsInRadius(Vector2 position, float radius) {
            var idList = spatialHash.GetAllGameObjectsInRadius(position, radius);
            List<GameObject> result = new List<GameObject>(idList.Count);
            foreach (int id in idList){
                result.Add(_objects[ id]);
            }
            return result;
        }
        
        public List<(int ID, GameObject obj)> GetAllObjects()
        {
            List<(int, GameObject)> resultList = new List<(int, GameObject)>(_objects.Count);

            foreach ((int id, GameObject obj) in _objects)
            {
                resultList.Add((id,obj));
            }
            return resultList;
        }
        

        public void ImportGameObjects(List<GameObject> gameObjects) {
            foreach (var obj in gameObjects) {
                
                if (ExistsObjectWithId(obj._id))
                {
                    Console.WriteLine(
                        "This log is written inside GameObjectManager.cs by the ImportGameObjects function\n" +
                        "The object that is currently added to the _objects dictionary has the same key as an object that is already inside the dict\n" +
                        "This will result in a crash due to Argument Exceptions.\n" +
                        "This problem points towards some kind of error during saving or loading. Values are:\n" +
                        $"ID that is faulty: {obj._id},\n" +
                        $"obj which would be added under an already used key: {obj._objectType},\n" +
                        $"obj which already uses this key: {_objects[obj._id]._objectType}\n" +
                        "If your game crashes and this message is printed please add this message and the crash log to issue #355"
                    );
                    Console.WriteLine($"WARNING: Handling by removing previous Object!");
                    spatialHash.RemoveGameObject(_objects[obj._id]);
                    _objects.Remove(obj._id);
                }
                
                _objects.Add(obj._id, obj);
                spatialHash.AddGameObject(obj);
            }

            foreach (var obj in gameObjects){ 
                obj.CallOnReload();
            }
        }

        public List<GameObject> GetAllNonCoreObjects()
        {
            return _objects.Keys.Except(GetAllCoreGameObjectIds()).Select(id => _objects[id]).ToList();
        }
        
        public List<GameObject> RemoveAllFromRoom() {
            List<GameObject> gameObjectsFromRoom = [];
            var roomObjectIds = _objects.Keys.Except(GetAllCoreGameObjectIds()).ToList();

            foreach (var id in roomObjectIds) {
                gameObjectsFromRoom.Add(_objects[id]);
                spatialHash.RemoveGameObject(_objects[id]);
                _objects.Remove(id);
            }

            return gameObjectsFromRoom;
        }

        public List<int> GetAllCoreGameObjectIds() {
            List<int> resultIds = [];

            // Add Player
            resultIds.Add(GameGlobals._playerObjectId);
            Console.WriteLine($"_playerObjectId: {GameGlobals._playerObjectId}");

            // Add Ally
            resultIds.Add(GameGlobals._allyObjectId);
            Console.WriteLine($"_allyObjectId: {GameGlobals._allyObjectId}");
            var allyObj = (Ally)GetGameObjectById(GameGlobals._allyObjectId);
            foreach (var spell in allyObj.Spells) {
                resultIds.Add(spell.Value);
                Console.WriteLine($"Ally Spell: Name: {spell.Key}, Id: {spell.Value}");
                // Also save their effects, if they are one:
                if (GetGameObjectById(spell.Value) is not ISpellEffect){
                    continue;
                }
                foreach (var effect in ((ISpellEffect)GetGameObjectById(spell.Value)).Effects) {
                    resultIds.Add(effect.Value);
                    Console.WriteLine($"Ally Spell Effect: Name: {effect.Key}, Id: {effect.Value}");
                }
            }

            // Add Pet
            resultIds.Add(GameGlobals._petObjectId);
            Console.WriteLine($"_petObjectId: {GameGlobals._petObjectId}");
            var petObj = (Pet)GetGameObjectById(GameGlobals._petObjectId);
            foreach (var spell in petObj.Spells) {
                resultIds.Add(spell.Value);
                Console.WriteLine($"Pet Spell: Name: {spell.Key}, Id: {spell.Value}");
            }
            
            // Add TheDarkKnight
            resultIds.Add(GameGlobals._darkKnightObjectId);
            Console.WriteLine($"_darkKnightObjectId: {GameGlobals._darkKnightObjectId}");
            DarkKnightEnemy darkKnightObj = (DarkKnightEnemy)GetGameObjectById(GameGlobals._darkKnightObjectId);
            foreach (var spell in darkKnightObj.Spells) {
                resultIds.Add(spell.Value);
                Console.WriteLine($"Darkknight Spell: Name: {spell.Key}, Id: {spell.Value}");
            }

            return resultIds;
        }

        public List<GameObject> GetAllCoreGameObjects() {
            return GetAllCoreGameObjectIds().Select(id => _objects[id]).ToList();
        }
        
        public void PopulateManagerSaveData(ManagerData managerData){
            managerData.gameObjectManagerId = _objectIdCounter;
        }
    }
}