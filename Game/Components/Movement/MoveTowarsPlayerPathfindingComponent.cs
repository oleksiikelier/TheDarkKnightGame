using System;
using Microsoft.Xna.Framework;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using TheDarkKnight.Managers.Pathfinding;
using TheDarkKnight.Objects;
using TheDarkKnight.Game.Character;
using System.Collections.Generic;

namespace TheDarkKnight.Game.Components.Movement;


public class MoveTowardsPlayerPathfindingComponent : GameObjectComponent
{
    private const int PufferForEnemyWalking = 0;
    public bool ImmobilizeFlag { get; set; }

    [JsonInclude]
    private Path currentPathToFollow = new Path();
    [JsonInclude]
    private int currentPathIndex = 0;
    [JsonInclude]
    private float timeSinceLastPathfindingRequest = 100000f;

    // in ms
    const float timeBetweenPathfindingRequests = 800.0f;
    const float HowNearToGetToPathPoint = 4.0f;
    

    /// <param name="speed">Bewegungsgeschwindigkeit des Gegners.</param>
    public MoveTowardsPlayerPathfindingComponent()
    {
        _type = GameObjectComponentType.MoveTowardsPlayerSimpleComponent;
        ImmobilizeFlag = false;
    }
    public override void Initialize()
    {

    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {   
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);

        Vector2 targetPosition;
        if (owner._objectType == GameObjectType.Ally)
        {
            targetPosition = GetCharacterPosition(owner.GetSpriteMidPoint(), 50f);
        }
        else if (owner._objectType == GameObjectType.Pet)
        {
            targetPosition = GetCharacterPosition(owner.GetSpriteMidPoint(), 200f);
        }
        else {
            targetPosition = GetTargetPosition(owner.GetSpriteMidPoint());
        }

        var ownPosition = owner.GetSpriteMidPoint();

        timeSinceLastPathfindingRequest += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
        if (timeSinceLastPathfindingRequest >= timeBetweenPathfindingRequests) {
            GameGlobals._pathfinderManager.findPathFromTo(owner_id, ownPosition, targetPosition, resultPath => {
                currentPathToFollow = resultPath;
                currentPathIndex = 1;
                var minDistance = float.MaxValue;
                if (resultPath.isSolution && resultPath.travelPoints.Count > 2)
                {
                    var ownerPosition = owner.GetSpriteMidPoint();
                    for (int i = 1; i < int.Min(32, resultPath.travelPoints.Count); i++)
                    {
                        if ((ownerPosition - resultPath.travelPoints[i]).LengthSquared() < minDistance)
                        {
                            currentPathIndex = i;
                            minDistance = (ownerPosition - resultPath.travelPoints[i]).LengthSquared();
                        }
                    }
                    
                }
            });
            timeSinceLastPathfindingRequest = 0;
        }


        if (!ImmobilizeFlag)
        {
            if (currentPathToFollow.isSolution)
            {
                if (currentPathIndex >= currentPathToFollow.travelPoints.Count - 1)
                {
                    owner._velocity = Vector2.Zero;
                    // Immediately request a new Path if we are at the end
                    timeSinceLastPathfindingRequest = 100000f;
                    return;
                }

                ;
                var distanceToCurrentIndex =
                    (ownPosition - currentPathToFollow.travelPoints[currentPathIndex]).LengthSquared();
                if (distanceToCurrentIndex <= HowNearToGetToPathPoint)
                {
                    currentPathIndex += 1;
                }

                var differenceToNextPointVector = currentPathToFollow.travelPoints[currentPathIndex] - ownPosition;
                differenceToNextPointVector.Normalize();
                owner._velocity = differenceToNextPointVector;
            }
        }
        else
        {
            owner._velocity = Vector2.Zero;
        }
    }

    public override void Draw(GameTime gameTime) { }

    public static Vector2 GetTargetPosition(Vector2 ownerPosition)
    {
        var playerPos = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId).GetSpriteMidPoint();
        var allyPos = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId).GetSpriteMidPoint();
        var petPos = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId).GetSpriteMidPoint();
        
        var playerOwner = (ownerPosition - playerPos).LengthSquared();

        float allyOwner;
        if (((Ally)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._allyObjectId)).State.Health.IsDead())
        { 
            allyOwner = float.PositiveInfinity;
        }
        else
        {
            allyOwner = (allyPos - ownerPosition).LengthSquared();
        }

        float petOwner;
        if (((Pet)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId)).State.IsDead() || !
                ((Pet)GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._petObjectId))._isActive)
        {
            petOwner = float.PositiveInfinity;
        }
        else
        {
            petOwner = (petPos - ownerPosition).LengthSquared();
        }
        

        if (playerOwner <= petOwner && playerOwner <= allyOwner)
        {
            return playerPos;
        }
        else if (petOwner <= playerOwner && petOwner <= allyOwner)
        {
            return petPos;
        }
        else
        {
            return allyPos;
        }
    }

    private Vector2 GetCharacterPosition(Vector2 ownerPosition, float radius)
    {
        var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)
            .GetSpriteMidPoint();
        
        var points = new List<Vector2>();

        for (int i = 0; i < 8; i++)
        {
            var point = new Vector2(
                playerMidPoint.X + radius *
                (float)(Math.Cos((2 * Math.PI * i) / 8)),
                playerMidPoint.Y + radius *
                (float)(Math.Sin((2 * Math.PI * i) / 8))
            );
            points.Add(point);
        }

        var closestPoint = points[0];
        if (GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._objectType == GameObjectType.Ally)
        {
            // TODO: In case of performance Issues reduce radius.
            var enemies = GameGlobals._gameObjectManager.GetObjectsInRadius(ownerPosition, 300f);
            var closestEnemy = Vector2.Zero;
            if (enemies.Count > 0)
            {
                foreach (var enemy in enemies)
                {
                    if (enemy._objectType == GameObjectType.Enemy && enemy._isActive)
                    {
                        if ((ownerPosition - enemy.GetSpriteMidPoint()).LengthSquared() < (ownerPosition - closestEnemy).LengthSquared())
                        {
                            closestEnemy = enemy.GetSpriteMidPoint();
                        }
                    }
                }
            }
            foreach (var point in points)
            {
                if (closestEnemy == Vector2.Zero)
                {
                    if ((ownerPosition - point).LengthSquared() < (ownerPosition - closestPoint).LengthSquared())
                    {
                        closestPoint = point;
                    }
                }
                else
                {
                    if ((closestPoint - closestEnemy).LengthSquared() < (point - closestEnemy).LengthSquared())
                    {
                        closestPoint = point;
                    }
                }
            }
        }
        else if (GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._objectType == GameObjectType.Pet)
        {
            // TODO: In case of performance Issues reduce radius.
            var enemies = GameGlobals._gameObjectManager.GetObjectsInRadius(ownerPosition, 300f);
            var closestEnemy = Vector2.Zero;
            if (enemies.Count > 0)
            {
                foreach (var enemy in enemies)
                {
                    if (enemy._objectType == GameObjectType.Enemy && enemy._isActive && enemy._id != GameGlobals._darkKnightObjectId)
                    {
                        if ((ownerPosition - enemy.GetSpriteMidPoint()).LengthSquared() < (ownerPosition - closestEnemy).LengthSquared())
                        {
                            closestEnemy = enemy.GetSpriteMidPoint();
                        }
                    }
                }
            }
            foreach (var point in points)
            {
                if (closestEnemy == Vector2.Zero)
                {
                    if ((ownerPosition - point).LengthSquared() < (ownerPosition - closestPoint).LengthSquared())
                    {
                        closestPoint = point;
                    }
                }
                else
                {
                    closestPoint = closestEnemy;
                }
            }
        }
        return closestPoint;

    }
}