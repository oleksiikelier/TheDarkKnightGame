using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheDarkKnight.Managers;

public class FpsManager
{
    private double _frames;
    private double _elapsed;
    private double _last;
    private double _now;
    private readonly double _msgFrequency = 0.25; 
    private string _msg = "";

    /// <summary>
    /// The msgFrequency here is the reporting time to update the message.
    /// </summary>
    public void Update(GameTime gameTime)
    {
        _now = gameTime.TotalGameTime.TotalSeconds;
        _elapsed = (_now - _last);
        if (_elapsed > _msgFrequency)
        {
            _msg = " Fps: " + ((int)(_frames / _elapsed)).ToString();
            _elapsed = 0;
            _frames = 0;
            _last = _now;
        }
    }

    public void DrawFps(SpriteBatch spriteBatch, SpriteFont font, Vector2 fpsDisplayPosition, Color fpsTextColor)
    {
        spriteBatch.DrawString(font, _msg, fpsDisplayPosition, fpsTextColor);
        _frames++;
    }
}