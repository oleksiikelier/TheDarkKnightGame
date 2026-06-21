using System.Collections.Generic;
using TheDarkKnight.Objects;
using TheDarkKnight.Screens;

namespace TheDarkKnight.Data;

/// <summary>
/// Save Data of a Singular Room.
/// </summary>
public class RoomSaveData {
    public RoomState roomState;
    // All GameObjects which belong to the Room
    // But not the Pet, Ally, Player, Darknight
    public List<GameObject> gameObjects;
}