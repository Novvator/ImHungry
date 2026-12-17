using UnityEngine;

// Player options, saved in PlayerPrefs. Read these instead of PlayerPrefs keys directly.
public static class GameSettings
{
    const string SoundKey = "Setting Sound";
    const string VibrationKey = "Setting Vibration";
    const string TutorialPrefix = "Tutorial Seen ";

    public static event System.Action Changed;

    public static bool SoundOn
    {
        get { return PlayerPrefs.GetInt(SoundKey, 1) == 1; }
        set
        {
            PlayerPrefs.SetInt(SoundKey, value ? 1 : 0);
            PlayerPrefs.Save();
            Apply();
        }
    }

    public static bool VibrationOn
    {
        get { return PlayerPrefs.GetInt(VibrationKey, 1) == 1; }
        set
        {
            PlayerPrefs.SetInt(VibrationKey, value ? 1 : 0);
            PlayerPrefs.Save();
            Apply();
        }
    }

    public static bool IsTutorialSeen(string id)
    {
        return PlayerPrefs.GetInt(TutorialPrefix + id, 0) == 1;
    }

    public static void MarkTutorialSeen(string id)
    {
        PlayerPrefs.SetInt(TutorialPrefix + id, 1);
        PlayerPrefs.Save();
    }

    // Pushes the saved options into the engine (called on startup and on every change)
    public static void Apply()
    {
        AudioListener.volume = SoundOn ? 1f : 0f;
        Changed?.Invoke();
    }

    // Clears stage/world progress, best scores, trails and tutorials, but keeps sound/vibration
    public static void ResetProgress()
    {
        bool sound = SoundOn;
        bool vibration = VibrationOn;
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt(SoundKey, sound ? 1 : 0);
        PlayerPrefs.SetInt(VibrationKey, vibration ? 1 : 0);
        PlayerPrefs.Save();
        Apply();
    }
}
