using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace TheDarkKnight.Managers.Sound;

// This class will represent a general sound item.
// For now, I've decided to do this in order 
// to avoid sound and songs separation, since
// we can represent both as a SoundEffect.
public class SoundItem
{
    private readonly SoundEffect _mSound;

    // Instance is a bit more advanced class,
    // which allows pauses, replays, looped behaviour and so on.
    public SoundEffectInstance Instance { get; private set; }
    

    // SoundItem instances will be stored in a dictionary,
    // so giving them a name makes sense for now.
    public string Name { get; private set; }
    private float _volume;
    public float Volume
    {
        get => _volume;
        set
        {
            _volume = MathHelper.Clamp(value, 0f, 1f); // Begrenzen auf Werte zwischen 0 und 1
            UpdateVolume();
        }
    }


    public SoundItem(string name, SoundEffect sound, float volume)
    {
        Name = name;
        Volume = volume;
        _mSound = sound;
        CreateInstance();
    }

    public void CreateInstance()
    {
        Instance = _mSound.CreateInstance();
        Instance.Volume = Volume; // Stellt sicher, dass neue Instanzen das gespeicherte Volume übernehmen
    }
    
    private void UpdateVolume()
    {
        if (Instance != null)
        {
            Instance.Volume = _volume;
        }
    }
}