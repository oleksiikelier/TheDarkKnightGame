using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheDarkKnight.Objects;

namespace TheDarkKnight.Game.Components.Drawing.BaseDrawComponents;

public abstract class AnimatedDrawComponent : GameObjectComponent
{ 
    public Rectangle[] Rectangles { get; set; }
    public float LayerDepth { get; set; }
    [JsonInclude]
    private double ElapsedTime { get; set; }
    [JsonInclude]
    private double TimeToUpdate { get; set; }

    [JsonInclude]
    private Dictionary<string, Rectangle[]> Animations { get; set; }
    [JsonInclude]
    private FileBackedTexture2D _texture;
    [JsonInclude]
    private Vector2 _scaling;
    
    [JsonInclude]
    protected int FrameIndex { get; set; }    
    [JsonInclude]
    protected SpriteEffects SpriteEffect { get; set; }
    [JsonInclude]
    protected string CurrentAnimation { get; set; }
    protected Vector2 ForwardDirection = new Vector2(1, 0);
    protected int FramesPerSecond
    {
        set { TimeToUpdate = 1f / value; }
    }
    
    [JsonConstructor]
    public AnimatedDrawComponent() {}

    protected AnimatedDrawComponent(FileBackedTexture2D texture, Vector2 scaling){
        _texture = texture;
        _scaling = scaling;
        _type = GameObjectComponentType.DrawComponent;
        Animations = new Dictionary<string, Rectangle[]>();
        ElapsedTime = 0.0f;
        LayerDepth = 1;
    }
    /// <summary>
    /// Updates FrameIndex in order to move to the next sprite in current animation.
    /// <param name="gameTime">Time (in seconds) since the start of the game.</param>
    /// </summary>
    public override void Update(GameTime gameTime, [CallerMemberName] string memberName="")
    {
        ElapsedTime += gameTime.ElapsedGameTime.TotalSeconds;
        if (ElapsedTime > TimeToUpdate)
        {
            ElapsedTime -= TimeToUpdate;
            if (FrameIndex < Animations[CurrentAnimation].Length - 1)
            {
                OnNextAnimationFrame(gameTime);
                FrameIndex++;   
            
            }
            else
            {
                AnimationDone(CurrentAnimation);
                FrameIndex = 0;
            }
        }        
    }

    
    
    /// <summary>
    /// Is Called when the CurrentAnimation switches to the next Frame
    /// Virtual Method, so to be overriden by the Actual Component to add Behaviour
    /// </summary>
    protected virtual void OnNextAnimationFrame(GameTime gameTime){

    }

    protected void AddAnimation(int frames, int yPos, int xStartFrame, string name, int width, int height)
    {
        Rectangle[] rectangles = new Rectangle[frames];
        
        // Add rectangles for each sprite in animation.
        for (int i = 0; i < frames; i++)
        {
            rectangles[i] = new Rectangle(
                (i + xStartFrame) * width,
                yPos,
                width,
                height
            );
        }
        
        Animations.Add(name, rectangles);
    }
    
    /// <summary>
    /// Sets CurrentAnimation to name and resets the FrameIndex.
    /// <param name="name"></param>
    /// </summary>
    protected void PlayAnimation(string name)
    {
        // This condition is needed in order to prevent the start of the new
        // animation in the middle of the previous animation.
        if (CurrentAnimation != name) // && CurrentDirection == Directions.None)
        {
            CurrentAnimation = name;
            FrameIndex = 0;
        }
    }

    /// <summary>
    /// Stops animation. Right now it's used in order to stop attack animation.
    /// <param name="animation">Animation which needs to be stopped.</param>
    /// </summary>
    protected virtual void AnimationDone(string animation)
    {

    }

    /// <summary>
    ///     Draws the game Object to the Field and calculates the sizes
    /// </summary>
    public override void Draw(GameTime gameTime)
    {
        var owner = GameGlobals._gameObjectManager.GetGameObjectById(owner_id);
        if (GameGlobals._spriteBatch is null){
            Console.WriteLine("WARNING: Uninitialized SpriteBatch");
            return;
        }

        GameGlobals._spriteBatch.Draw(
            _texture.GetTexture(),
            owner._position,
            Animations[CurrentAnimation][FrameIndex],
            Color.White,
            0f,
            Vector2.Zero,
            _scaling,
            SpriteEffect,
            0
        );
}
}