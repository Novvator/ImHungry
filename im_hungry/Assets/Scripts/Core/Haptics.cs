using UnityEngine;

// Short vibrations for game feedback. Respects GameSettings.VibrationOn.
// Handheld.Vibrate (about half a second) is only a fallback; its presence in the code also makes
// Unity add the VIBRATE permission to the Android manifest.
public static class Haptics
{
    public static void Light() { Vibrate(15); }
    public static void Medium() { Vibrate(35); }
    public static void Heavy() { Vibrate(70); }

#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject vibrator;
    static int sdkInt = -1;
    static bool failed;

    static void Vibrate(long milliseconds)
    {
        if (!GameSettings.VibrationOn || failed) return;
        try
        {
            if (vibrator == null)
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
                using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    sdkInt = version.GetStatic<int>("SDK_INT");
                }
            }
            if (vibrator == null) { failed = true; return; }

            if (sdkInt >= 26)
            {
                using (var effectClass = new AndroidJavaClass("android.os.VibrationEffect"))
                using (var effect = effectClass.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, -1))
                {
                    vibrator.Call("vibrate", effect);
                }
            }
            else
            {
                vibrator.Call("vibrate", milliseconds);
            }
        }
        catch (System.Exception e)
        {
            failed = true;
            Debug.LogWarning("Haptics: vibration unavailable, using fallback. " + e.Message);
            Handheld.Vibrate();
        }
    }
#elif UNITY_IOS && !UNITY_EDITOR
    static void Vibrate(long milliseconds)
    {
        if (GameSettings.VibrationOn && milliseconds >= 50) Handheld.Vibrate();
    }
#else
    static void Vibrate(long milliseconds) { }
#endif
}
