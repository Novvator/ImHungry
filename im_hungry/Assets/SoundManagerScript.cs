using System.Collections.Generic;
using UnityEngine;

// Plays the game's sound effects by name. Scenes may carry this component with an AudioSource;
// if none is present (or it was not started yet) a persistent source is created on first use.
// Muting is global through GameSettings (AudioListener.volume).
public class SoundManagerScript : MonoBehaviour
{
    // Effect name -> Resources clip names (one is picked at random for variety)
    static readonly Dictionary<string, string[]> clipNames = new Dictionary<string, string[]>
    {
        { "eating1", new[] { "eating1", "eating2", "eating3" } },
        { "okpattern", new[] { "okpattern" } },
        { "end", new[] { "end" } },
        { "fail", new[] { "fail3" } },
        { "win", new[] { "win" } },
        { "ending", new[] { "ending" } },
        { "ending2", new[] { "ending2" } },
        { "cloud", new[] { "cloud" } },
    };

    static readonly Dictionary<string, AudioClip[]> clips = new Dictionary<string, AudioClip[]>();
    static AudioSource audioSrc;

    void Awake()
    {
        AudioSource own = GetComponent<AudioSource>();
        if (own != null) audioSrc = own;
    }

    public static void PlaySound(string name)
    {
        AudioClip clip = GetClip(name);
        if (clip == null) return;

        AudioSource source = GetSource();
        if (source != null) source.PlayOneShot(clip);
    }

    static AudioClip GetClip(string name)
    {
        if (!clips.TryGetValue(name, out AudioClip[] loaded))
        {
            if (!clipNames.TryGetValue(name, out string[] names))
            {
                Debug.LogWarning("SoundManagerScript: unknown sound " + name);
                return null;
            }
            loaded = new AudioClip[names.Length];
            for (int i = 0; i < names.Length; i++) loaded[i] = Resources.Load<AudioClip>(names[i]);
            clips[name] = loaded;
        }

        if (loaded.Length == 0) return null;
        return loaded[Random.Range(0, loaded.Length)];
    }

    static AudioSource GetSource()
    {
        if (audioSrc != null) return audioSrc;
        GameObject go = new GameObject("SoundManager");
        DontDestroyOnLoad(go);
        audioSrc = go.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;
        return audioSrc;
    }
}
