using System;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework.Graphics;

namespace TheDarkKnight.Objects;

/// <summary>
/// File Backed Texture, to use whenever a Texture has to be Persistent across saves.
/// </summary>
public class FileBackedTexture2D {
    [JsonInclude]
    private string path;
    private Texture2D texture;
    public FileBackedTexture2D(String path) {
        this.path = path;
    }

    public Texture2D GetTexture(){
        if (texture is null) {
            texture = GameGlobals._contentManager.Load<Texture2D>(path);
        }
        return texture;
    }
}