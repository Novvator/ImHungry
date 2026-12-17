using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Settings window (sound, vibration, privacy policy, reset progress), built in code.
// Opened from the gear button that GameBootstrap shows on the main menu and the pause screen.
public class SettingsPanel : MonoBehaviour
{
    public const string PrivacyPolicyUrl = "https://novvator.github.io/ImHungry/privacy.html";

    static SettingsPanel instance;
    public static bool IsOpen => instance != null;

    Text soundLabel;
    Text vibrationLabel;
    Text resetLabel;
    bool resetArmed;

    public static void Open()
    {
        if (instance != null) return;
        UiKit.EnsureEventSystem();
        Canvas canvas = UiKit.CreateOverlayCanvas("SettingsPanel", 200);
        instance = canvas.gameObject.AddComponent<SettingsPanel>();
        instance.Build(canvas.transform);
    }

    public static void Close()
    {
        if (instance == null) return;
        Destroy(instance.gameObject);
        instance = null;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    void Build(Transform root)
    {
        // Dimmed background; tapping it closes the window
        Image dim = UiKit.CreateImage("Dim", root, new Color(0, 0, 0, 0.7f));
        UiKit.Stretch(dim.rectTransform);
        dim.gameObject.AddComponent<Button>().onClick.AddListener(Close);

        bool showVibration = Application.isMobilePlatform;
        float height = showVibration ? 1380 : 1200;

        Image panel = UiKit.CreateImage("Panel", root, UiKit.Panel, true);
        UiKit.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880, height));
        Transform p = panel.transform;

        float y = height / 2 - 120;
        Text title = UiKit.CreateText("Title", p, "SETTINGS", 96, UiKit.Accent, TextAnchor.MiddleCenter, true);
        UiKit.Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(800, 140));
        y -= 200;

        soundLabel = Row(p, ref y, () => { GameSettings.SoundOn = !GameSettings.SoundOn; Refresh(); });
        if (showVibration)
        {
            vibrationLabel = Row(p, ref y, () =>
            {
                GameSettings.VibrationOn = !GameSettings.VibrationOn;
                Haptics.Medium();
                Refresh();
            });
        }
        Row(p, ref y, () => Application.OpenURL(PrivacyPolicyUrl)).text = "PRIVACY POLICY";
        resetLabel = Row(p, ref y, OnReset, new Color(0.75f, 0.2f, 0.2f));
        resetLabel.color = Color.white;

        Button close = UiKit.CreateButton("Close", p, "CLOSE", UiKit.Accent, Color.black, 64, Close);
        UiKit.Place((RectTransform)close.transform, new Vector2(0.5f, 0.5f), new Vector2(0, y - 20), new Vector2(560, 150));

        Text version = UiKit.CreateText("Version", p, "v" + Application.version, 40, new Color(1, 1, 1, 0.5f));
        UiKit.Place(version.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 45), new Vector2(600, 60));

        Refresh();
    }

    Text Row(Transform parent, ref float y, UnityEngine.Events.UnityAction onClick, Color? color = null)
    {
        Button b = UiKit.CreateButton("Row", parent, "", color ?? new Color(1, 1, 1, 0.12f), Color.white, 60, onClick);
        UiKit.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(760, 150));
        y -= 185;
        return b.GetComponentInChildren<Text>();
    }

    void Refresh()
    {
        soundLabel.text = "SOUND: " + (GameSettings.SoundOn ? "ON" : "OFF");
        if (vibrationLabel != null) vibrationLabel.text = "VIBRATION: " + (GameSettings.VibrationOn ? "ON" : "OFF");
        resetLabel.text = resetArmed ? "TAP AGAIN TO ERASE" : "RESET PROGRESS";
    }

    void OnReset()
    {
        if (!resetArmed)
        {
            resetArmed = true;
            Refresh();
            return;
        }

        GameSettings.ResetProgress();
        Close();
        // Reload so menus re-read the locks; a stage goes back to its level menu
        string scene = SceneManager.GetActiveScene().name;
        Time.timeScale = 1f;
        SceneManager.LoadScene(PatternGameBase.Current != null ? "Main Menu" : scene);
    }
}
