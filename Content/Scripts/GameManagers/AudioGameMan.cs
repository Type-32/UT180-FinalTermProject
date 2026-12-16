using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Common;
using Microsoft.Xna.Framework.Audio;
using NeoGameLib.Common;

namespace FinalTermProject.Content.Scripts.GameManagers;

public class AudioGameMan : NeoSingleton<AudioGameMan>
{
    private static readonly TimeSpan Repeat = TimeSpan.FromMilliseconds(40); // a Dash or a Cleave would stack the same sound into one loud blip otherwise

    private readonly Dictionary<string, SoundEffect> _sounds = new();
    private readonly Dictionary<string, DateTime> _lastPlayed = new();
    private readonly Random _rng = new();

    public float Volume { get; set; } = 0.8f;
    public bool Muted { get; set; }

    public void Play(string name, float volume = 1f, float pitchJitter = 0.05f)
    {
        if (DevScript.Active) Console.WriteLine($"sfx {name}");
        if (Muted) return;

        DateTime now = DateTime.UtcNow;
        if (_lastPlayed.TryGetValue(name, out DateTime last) && now - last < Repeat) 
            return;
        
        _lastPlayed[name] = now;

        if (!_sounds.TryGetValue(name, out SoundEffect sound))
            _sounds[name] = sound = FinalProject.Singleton.Assets.Load<SoundEffect>($"Audio/{name}");

        float pitch = (pitchJitter > 0f) ? (((float)_rng.NextDouble() * 2f - 1f) * pitchJitter) : 0f;
        sound.Play(Math.Clamp(volume * Volume, 0f, 1f), pitch, 0f);
    }
}
