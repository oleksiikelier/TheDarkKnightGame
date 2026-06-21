using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheDarkKnight.Managers;

public class CameraManager
{
    private float _zoom = 1.0f;
    private const float _maxzoom = 1.5f;
    private const float _minzoom = 0.5f;
    private const int _screenMiddleFactor = 2;
    
    // SCREEN SHAKE
    private float shakeX = 0.0f;
    private float shakeY = 0.0f;
    private double _timeStampShake = 0.0;
    private bool _isShaking = false;
    private const float Magnitude = 1.5f;
    private const int OffsetBottom = -5;
    private const int OffsetTop = 5;
    
    // FOCUS EFFECT
    private int _durationShake = 0;
    private int _durationFokus = 0;
    private bool _isFokus = false;
    private double _timeStampFokus = 0.0;
    
    // Internal Values
    private Vector2 _cameraPosition = new Vector2(0, 0);
    private float _zoomChange = 0.0f;
    private Texture2D _texture;
    
    /// <summary>
    /// Helper Function used to calculate the zoom (Scaling) for the Translation Matrix
    /// </summary>
    /// <param name="zoomChange"> zoomChange between -0.1f and 0.1f</param>
    /// <returns></returns>
    private float _AdjustZoom(float zoomChange)
    {
        _zoom = Math.Clamp(_zoom + zoomChange, _minzoom, _maxzoom); // Enforce zoom between 0.5 and 1.5
        return _zoom;
    }
    
    /// <summary>
    ///     Returns the matrix to shift and scale all objects to be rendered under the Camera
    /// </summary>
    public Matrix CreateTranslationMatrix(Vector2 cameraPosition, Vector2 viewportSize, float zoomChange, float windowScale, GameTime gameTime)
    {
        UpdateCamera(gameTime);

        // only use internal values, so take over the camera.
        if (_isFokus)
        {
            zoomChange = _zoomChange;
            cameraPosition = _cameraPosition;
        }
        // A translation matrix, that allows for scaling and shifting of objects
        // Center (0,0) so we have easier placement of the camera
        return Matrix.CreateTranslation(new Vector3(-cameraPosition.X + shakeX, -cameraPosition.Y + shakeY, 0.0f)) *
               Matrix.CreateScale(_AdjustZoom(zoomChange) * windowScale) *
               Matrix.CreateTranslation(new Vector3(viewportSize.X / _screenMiddleFactor, viewportSize.Y / _screenMiddleFactor, 0.0f));
    }

    public void CameraShake(GameTime gameTime, int duration)
    {
        _durationShake = duration;
        _timeStampShake = gameTime.TotalGameTime.TotalSeconds;
        _isShaking = true;
    }

    public void FocusEffect(GameTime gameTime, int duration)
    {
        _durationFokus = duration;
        _isFokus = true;
        _timeStampFokus = gameTime.TotalGameTime.TotalSeconds;
        _zoomChange = 0.001f;
        _texture = GameGlobals._contentManager.Load<Texture2D>(Paths.HudGoldCoin);
    }

    public void UpdateCamera(GameTime gameTime)
    {

        if (_isShaking)
        {
            var random = new Random();

            if (gameTime.TotalGameTime.TotalSeconds - _timeStampShake <= _durationShake)
            {
                shakeX = random.Next(OffsetBottom, OffsetTop) * Magnitude;
                shakeY = random.Next(OffsetBottom, OffsetTop) * Magnitude;
            }
            else
            {
                _isShaking = false;
                shakeX = 0.0f;
                shakeY = 0.0f;
            }
        }

        if (_isFokus)
        {
            if (gameTime.TotalGameTime.TotalSeconds - _timeStampFokus <= _durationFokus)
            {
                // TODO: set camera position to dark knight
                _cameraPosition = GameGlobals._gameObjectManager.GetGameObjectById(GameGlobals._darkKnightObjectId)
                    .GetSpriteMidPoint();
                
                // TODO: automatic zoom in.
                // _zoomChange += (float)gameTime.ElapsedGameTime.TotalSeconds;
                
                // TODO: black bar from bottom and top
                
            }
            else
            {
                _isFokus = false;
            }
        }
    }
}