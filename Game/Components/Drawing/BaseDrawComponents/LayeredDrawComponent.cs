using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;

public abstract class LayeredDrawComponent : GameObjectComponent
{
    public string CurrentAnimation { get; set; }
    [JsonInclude] private double ElapsedTime { get; set; }
    [JsonInclude] private double TimeToUpdate { get; set; }

    [JsonInclude] private Vector2 _scale;
    [JsonInclude] private Dictionary<string, FileBackedTexture2D> _animationTextures;
    [JsonInclude] private Dictionary<string, Rectangle[,]> _animationDictionary;
    [JsonInclude] private float _rotationAngle;
    public SpriteEffects SpriteEffect { get; set; }
    protected int RowIndex;
    protected int ColIndex;
    protected Vector2 ForwardDirection = new Vector2(1, 0);
    protected const float RotationThreshold = -0.5f;

    protected int FramesPerSecond
    {
        set { TimeToUpdate = 1f / value; }
    }

    [JsonConstructor]
    public LayeredDrawComponent()
    {
    }

    public void SetSpriteRotationAngle(float angle)
    {
        _rotationAngle = angle;
    }
    
    protected LayeredDrawComponent(Dictionary<string, FileBackedTexture2D> textures, Vector2 scale)
    {
        _type = GameObjectComponentType.DrawComponent;
        _animationTextures = textures;
        _scale = scale;
        _animationDictionary = new Dictionary<string, Rectangle[,]>();
        ElapsedTime = 0.0f;
        _rotationAngle = 0.0f;
    }

    protected void AddAnimationMatrix(string name, int rows, int cols, int yStartFrame, int xStartFrame, int width,
        int height)
    {
        Rectangle[,] frames = new Rectangle[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                frames[i, j] = new Rectangle(
                    (i + xStartFrame) * width,
                    (j + yStartFrame) * height,
                    width,
                    height
                );
            }
        }

        _animationDictionary.Add(name, frames);
    }

    protected void PlayAnimation(string name)
    {
        if (CurrentAnimation != name)
        {
            CurrentAnimation = name;
            RowIndex = 0;
            ColIndex = 0;
        }
    }

    protected virtual void AnimationDone(string name)
    {
    }

    protected virtual void OnNextAnimationFrame(GameTime gameTime)
    {
    }

    public override void Update(GameTime gameTime, [CallerMemberName] string memberName = "")
    {
        ElapsedTime += gameTime.ElapsedGameTime.TotalSeconds;
        if (ElapsedTime > TimeToUpdate)
        {
            int rowLength = _animationDictionary[CurrentAnimation].GetLength(0) - 1;
            int colLength = _animationDictionary[CurrentAnimation].GetLength(1) - 1;
            ElapsedTime -= TimeToUpdate;

            if (RowIndex == rowLength && ColIndex == colLength)
            {
                AnimationDone(CurrentAnimation);
                RowIndex = 0;
                ColIndex = 0;
            }
            else
            {
                OnNextAnimationFrame(gameTime);
                RowIndex = (RowIndex < rowLength) ? ++RowIndex : 0;
                ColIndex = (ColIndex < colLength) ? ++ColIndex : 0;
            }
        }
    }

    public override void Draw(GameTime gameTime)
    {
        GameGlobals._spriteBatch.Draw(
            _animationTextures[CurrentAnimation].GetTexture(),
            GameGlobals._gameObjectManager.GetGameObjectById(owner_id)._position,
            _animationDictionary[CurrentAnimation][RowIndex, ColIndex],
            Color.White,
            0f,
            Vector2.Zero,
            _scale,
            SpriteEffect,
            0
        );
        OnDraw(gameTime);
    }
    
    protected virtual void OnDraw(GameTime gameTime)
    {
        // Can be overridden in derived classes
    }
    
    public override void Initialize()
    {
    }
    
    
    
}