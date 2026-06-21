using System.IO;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers.Pathfinding;
using Path = TheDarkKnight.Managers.Pathfinding.Path;
using System;
using System.Collections.Generic;

namespace TheDarkKnight.Game.Components.Movement;

public class CharacterPathfindingComponent : GameObjectComponent
{
    private Path _currentPath = new Path();
    private int _currentPathIndex = 0;
    private readonly float _radius;
    public bool ImmobilizeFlag { get; set; }
    
    private float _timeSinceLastPathfindingRequest = 10000f;
    
    private const float TimeBetweenPathfinding = 800f;
    public CharacterPathfindingComponent(float radius)
    {
        _type = GameObjectComponentType.MoveTowardsPlayerSimpleComponent;
        ImmobilizeFlag = false;
        _radius = radius;
    }

    public override void Initialize()
    {
    }

    public override void Draw(GameTime gameTime)
    {
        if (_currentPath.isSolution)
        {
            _currentPath.Draw();
        }
    }

    public override void Update(GameTime gameTime, string memberName = "")
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);

        if (ImmobilizeFlag)
        {
            owner._velocity = Vector2.Zero;
            return;
        }

        var playerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._playerObjectId)
            .GetSpriteMidPoint();
        var ownerMidPoint = GameGlobals._gameObjectManager.GetGameObjectById(owner_id)
            .GetSpriteMidPoint();

        var points = new List<Vector2>();

        for (int i = 0; i < 8; i++)
        {
            var point = new Vector2(
                playerMidPoint.X + _radius *
                (float)(Math.Cos((2 * Math.PI * i) / 8)),
                playerMidPoint.Y + _radius *
                (float)(Math.Sin((2 * Math.PI * i) / 8))
            );
            points.Add(point);
        }

        var closestPoint = points[0];
        foreach (var point in points)
        {
            if ((ownerMidPoint - point).LengthSquared() < (ownerMidPoint - closestPoint).LengthSquared())
            {
                closestPoint = point;
            }
        }
        
        


        _timeSinceLastPathfindingRequest += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
        if (_timeSinceLastPathfindingRequest >= TimeBetweenPathfinding)
        {
            GameGlobals._pathfinderManager.findPathFromTo(owner_id, ownerMidPoint, closestPoint, path =>
            {
                _currentPath = path;

                _currentPathIndex = 1;
            });
            _timeSinceLastPathfindingRequest = 0;
        }

        Console.WriteLine("Path");
        if (_currentPath.isSolution)
        {
            if (_currentPathIndex >= _currentPath.travelPoints.Count - 1) {
                owner._velocity = Vector2.Zero;
                // Immediately request a new Path if we are at the end
                _timeSinceLastPathfindingRequest = 100000f;
                return;
            }
            Console.WriteLine("Solution");
            var distanceToCurrentIndex = (ownerMidPoint - _currentPath.travelPoints[_currentPathIndex]).LengthSquared();
            if (distanceToCurrentIndex <= 2f)
            {
                _currentPathIndex += 1;
            }

            var differenceToNextPointVector = _currentPath.travelPoints[_currentPathIndex] - ownerMidPoint;
            differenceToNextPointVector.Normalize();
            owner._velocity = differenceToNextPointVector;
        }
    }
}