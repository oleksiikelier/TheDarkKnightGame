using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace TheDarkKnight.Managers.Sound;

/// <summary>
///     This class will be responsible for controlling the sounds.
///     Since we need to play sounds based on different scenarios this class is now static.
/// </summary>
static class SoundControl
{
    private static SoundItem _mCurrentMusic;
    private static SoundItem _mCurrentSound;

    private static string _previusPlayedSoundName;


    private static IDictionary<string, SoundItem> _mMusic = new Dictionary<string, SoundItem>();

    // Since most of the sounds consists of several parts, we will need an index
    // in order to play the next part of the sound.
    private static int _mSoundIndex;

    private static Dictionary<string, SoundItem[]> _mSounds = new Dictionary<string, SoundItem[]>();

    public static void LoadSoundsAndMusic(ContentManager content)
    {
        
        AddSoundItem(
            "player_running", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.PlayerWalkingSoundsFolder)
            );
        
        AddSoundItem(
            "player_attacking", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.PlayerSwordAttackSoundFolder)
            );
        
        AddSoundItem(
            "chest_opening", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.ChestOpeningSoundFolder)
            );
        
        AddSoundItem(
            "wooden_object_destruction", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.WoodenObjectDestructionSoundFolder)
            );
        
        AddSoundItem(
            "fire_trap", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.FireTrapSoundFolder)
            );

        AddSoundItem(
            "skeleton_attacking", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.EnemySkeletonAttackSoundFolder)
            );
        
        AddSoundItem(
            "skeleton_dying", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.EnemySkeletonDyingSoundFolder)
            );

        AddSoundItem(
            "mushroom_attacking",  
            FileManager.LoadFiles<SoundEffect>(content, Paths.EnemyMushroomAttackSoundFolder)
            );
        
        AddSoundItem(
            "mushroom_dying", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.EnemyMushroomDeathSoundFolder)
            );
        
        AddSoundItem(
            "player_dying", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.PlayerDyingSoundFolder)
            );
        
        AddSoundItem(
            "pressure_plate_triggered", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.PressurePlateSoundFolder)
            );
        
        AddSoundItem(
            "bomb_explosion", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.BombExplosionSoundFolder)
            );
        
        AddSoundItem(
            "spike_trap_activated", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.SpikeTrapSoundFolder)
            );
        
        AddSoundItem(
            "healing_potion_sound", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.HealingPotionSoundFolder)
            );
        
        AddSoundItem(
            "mimic_attack_sound", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.MimicAttackSoundFolder)
            );
        
        AddSoundItem(
            "mimic_death_sound", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.MimicDeathSoundFolder)
            );
        
        AddSoundItem(
            "flying_eye_death_sound", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.FlyingEyeDeathSoundFolder)
            );
        
        AddSoundItem(
            "flying_eye_attack_sound", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.FlyingEyeAttackSoundFolder)
            );
        
        AddSoundItem(
            "bod_death_sound", 
            FileManager.LoadFiles<SoundEffect>(content, Paths.BodDeathSoundFolder)
            );
        
        var backgroundMusic = content.Load<SoundEffect>(Paths.BackgroundMusicFolder);
        AddMusicItem("backgroundMusic", backgroundMusic);
        PlayMusic("backgroundMusic");
    }
    
    /// <summary>
    ///     Adds new sound to the music dictionary.
    /// </summary>
    /// <param name="name"> Music name.</param>
    /// <param name="soundEffect">Sound effect loaded by the ContentManager.</param>
    public static void AddMusicItem(string name, SoundEffect soundEffect)
    {
        _mMusic.Add(name, new SoundItem(name, soundEffect, 0.0f));
    }

    /// <summary>
    ///     Adds new list of sounds to the sound dictionary.
    /// </summary>
    /// <param name="name"> Name of the list of sounds. The name should describe sounds in the list properly.</param>
    /// <param name="soundEffects">Array of sound effects.</param>
    public static void AddSoundItem(string name, SoundEffect[] soundEffects)
    {
        SoundItem[] soundItems = new SoundItem[soundEffects.Length];
        for (var i = 0; i < soundEffects.Length; i++)
        {
            soundItems[i] = new SoundItem(
                soundEffects[i].Name,
                soundEffects[i],
                0.1f
            );
        }

        _mSounds.Add(name, soundItems);
    }
    
    public static void PlaySoundWithoutPause(string name)
    {
        try
        {
            if (_previusPlayedSoundName != name)
            {
                _mSoundIndex = 0;
            }

            _mCurrentSound = _mSounds[name][_mSoundIndex];
            _mCurrentSound.CreateInstance();
            _mCurrentSound.Instance.Play();

            _mSoundIndex = (_mSoundIndex + 1) % _mSounds[name].Length;
            _previusPlayedSoundName = name;
        }
        catch (Exception keyNotFoundException)
        {
            Console.WriteLine(keyNotFoundException);
            throw;
        }

    }

    /// <summary>
    ///     Plays music.
    /// </summary>
    /// <param name="name">Name of the music to be played.</param>
    /// <exception cref="keyNotFoundException">
    ///     If there is no music with the given name
    ///     then this exception will be thrown.
    /// </exception>
    public static void PlayMusic(string name)
    {
        try
        {
            _mCurrentMusic = _mMusic[name];
            _mCurrentMusic.CreateInstance();
            _mCurrentMusic.Instance.IsLooped = true;
            _mCurrentMusic.Instance.Play();
        }
        catch (Exception keyNotFoundException)
        {
            Console.WriteLine(keyNotFoundException);
            throw;
        }
    }
    
    public static void SetMusicVolume(float volume)
    {
        if (_mCurrentMusic != null && _mCurrentMusic.Instance != null)
        {
            _mCurrentMusic.Instance.Volume = Math.Clamp(volume, 0f, 1f);
        }
    }

    public static void SetSoundEffectVolume(float volume)
    {
        foreach (var soundArray in _mSounds.Values)
        {
            foreach (var sound in soundArray)
            {
                if (sound == null)
                {
                    Console.WriteLine("Fehler: sound ist null!");
                    continue; // Überspringe fehlerhafte Einträge
                }

                // Falls die Instanz bereits existiert, ändere das Volume
                if (sound.Instance != null)
                {
                    sound.Instance.Volume = Math.Clamp(volume, 0f, 1f);
                }
                else
                {
                    // Falls die Instanz nicht existiert, erstelle eine neue
                    sound.CreateInstance();
                    sound.Instance.Volume = Math.Clamp(volume, 0f, 1f);
                    Console.WriteLine($"Fehler: {sound.Name} hat eine null-Instance! Neue Instanz erstellt.");
                }

                // Setze das Volume im SoundItem-Objekt für zukünftige Instanzen
                sound.Volume = Math.Clamp(volume, 0f, 1f);
            }
        }
    }

}