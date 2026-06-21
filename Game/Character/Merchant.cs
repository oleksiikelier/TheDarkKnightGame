using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheDarkKnight.Objects;
using TheDarkKnight.Managers;
using TheDarkKnight.Game.Components.Collision;
using TheDarkKnight.Game.Components.Drawing.MerchantDrawComponent;

namespace TheDarkKnight.Game.Character;

internal static class MerchantData
{
    public static Vector2 SpawnPosition = new Vector2(600, 700);
    public static Vector2 ScalingVector = new Vector2(1.7f, 1.7f);
    public static Dictionary<string, FileBackedTexture2D> LayeredTextures = new Dictionary<string, FileBackedTexture2D>(
        FileManager.LoadLayeredTextures(GameGlobals._contentManager, Paths.MerchantLayeredTextures)
        );

    public static Rectangle Hitbox = new Rectangle(0, 0, 64, 72);
    public static Rectangle AttackHitbox = Rectangle.Empty;
    public static Point Offset = new Point(15, 15);
    
}

public enum Sale
{
    buyable,
    upgradable,
    sold
}

public class Merchant: GameObject
{
    public Merchant()
    {
        _objectType = GameObjectType.Merchant;
        
        AddComponent(
            new MerchantDrawComponent(
                MerchantData.LayeredTextures,
                MerchantData.ScalingVector 
                )
            );
        
        AddComponent(
            new CollisionComponent(
                MerchantData.Hitbox,
                MerchantData.AttackHitbox,
                MerchantData.Offset
                )
            );
    }
}