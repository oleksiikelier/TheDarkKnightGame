using System;
using Microsoft.Xna.Framework;
using TheDarkKnight.Game.Components.Behavior;
using TheDarkKnight.Objects;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Components.Collision;


namespace TheDarkKnight.Game.Environment;

internal static class BreakableWallData
{
    public static Rectangle Hitbox = new Rectangle(0, 700, 32 * 2, 32 * 6);
    public static bool IsBroken = false;
    public static bool IsEntered = false;
    public static Vector2 SpawnPoint = new Vector2(1000, 1000);

    public const float MinimalDistanceToBomb = 100.0f;
}
public class BreakableWall : GameObject
{
    [JsonConstructor]
    public BreakableWall() {}


    public Point Position;
    public BreakableWall(int spawnrate)
    {
        _objectType = GameObjectType.BreakableWall;
        
        // logic of the breakable wall
        AddComponent(new BreakableWallBehaviorComponent(spawnrate));
    }

    public void OnBombExplosion(float distance)
    {
        // If bomb if close enough, make the wall change the texture and skake the camera.
        Console.WriteLine("Distance from bomb to BW: " + distance);
        if (distance > BreakableWallData.MinimalDistanceToBomb)
        {
            return;
        }
        
        BreakableWallData.IsBroken = true;
        ((BreakableWallBehaviorComponent)GetComponentByType(GameObjectComponentType.BreakableWallBehaivorComponent))
            ._isBroken = true;
        GameGlobals._cameraManager.CameraShake(GameGlobals._gameTime, 2);
    }
}