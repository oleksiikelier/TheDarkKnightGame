using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.StationaryObjectDrawComponents;

public class BreakableWallDrawComponent : LayeredDrawComponent
{

    public BreakableWallDrawComponent(Texture2D texture)
    {
        _type = GameObjectComponentType.DrawComponent;

        AddAnimationMatrix("breakableWall", 1, 1, 0, 0, texture.Width, texture.Height);
    }

   
    public override void Initialize()
    {
        
    }

    public override void Draw(GameTime gameTime)
    {
        base.Draw(gameTime);
    }
}