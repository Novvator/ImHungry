using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Created automatically before the first scene loads and kept for the whole session.
// Handles app-wide behaviour that no single scene owns: frame rate, saved settings, the
// settings (gear) button, screen sleep, and the Android back button.
public class GameBootstrap : MonoBehaviour
{
    const string MainMenu = "Main Menu";
    const string WorldMenu = "World Menu";

    static GameBootstrap instance;
    GameObject gearButton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        if (instance != null) return;
        GameObject go = new GameObject("GameBootstrap");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<GameBootstrap>();
    }

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        Input.multiTouchEnabled = true;
        GameSettings.Apply();
        BuildGearButton();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UiKit.EnsureEventSystem();
        SettingsPanel.Close();
        TutorialOverlay.AttachIfNeeded(PatternGameBase.Current);
        FitBackgrounds();
    }

    // Backgrounds were made for a 9:20 phone. On wider screens (16:9 phones, tablets) the camera
    // shows more to the sides, so grow full-height background sprites until they cover the view.
    static void FitBackgrounds()
    {
        Camera cam = Camera.main;
        if (cam == null || !cam.orthographic) return;
        float viewHeight = cam.orthographicSize * 2f;
        float viewWidth = viewHeight * cam.aspect;

        foreach (SpriteRenderer sr in FindObjectsOfType<SpriteRenderer>())
        {
            if (sr.sprite == null || sr.transform.childCount > 0) continue;
            Bounds b = sr.bounds;
            bool fullHeight = b.size.y >= viewHeight * 0.9f;
            bool centred = Mathf.Abs(b.center.x - cam.transform.position.x) < viewWidth * 0.1f;
            if (!fullHeight || !centred || b.size.x >= viewWidth) continue;

            float grow = viewWidth / b.size.x * 1.02f;
            sr.transform.localScale *= grow;
        }
    }

    void BuildGearButton()
    {
        Canvas canvas = UiKit.CreateOverlayCanvas("SettingsButtonCanvas", 150, transform);
        RectTransform safe = UiKit.CreateSafeArea(canvas.transform);

        Image bg = UiKit.CreateImage("SettingsButton", safe, new Color(0, 0, 0, 0.45f), true);
        RectTransform rt = bg.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(-30, -30);
        rt.sizeDelta = new Vector2(150, 150);
        bg.gameObject.AddComponent<Button>().onClick.AddListener(SettingsPanel.Open);

        Image icon = UiKit.CreateImage("Icon", bg.transform, Color.white);
        icon.sprite = UiKit.CreateGearSprite();
        icon.raycastTarget = false;
        UiKit.Stretch(icon.rectTransform);
        icon.rectTransform.offsetMin = new Vector2(22, 22);
        icon.rectTransform.offsetMax = new Vector2(-22, -22);

        gearButton = bg.gameObject;
        gearButton.SetActive(false);
    }

    void Update()
    {
        PatternGameBase game = PatternGameBase.Current;
        string scene = SceneManager.GetActiveScene().name;

        // Gear: main menu, and the pause screen of a stage
        bool showGear = !SettingsPanel.IsOpen && (scene == MainMenu || (game != null && game.IsPaused));
        if (gearButton.activeSelf != showGear) gearButton.SetActive(showGear);
        if (showGear) PlaceGear(game != null);

        // Keep the screen on while a stage is being played
        int sleep = game != null && !game.IsFinished ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
        if (Screen.sleepTimeout != sleep) Screen.sleepTimeout = sleep;

        // Android back button (Escape on keyboards)
        if (Input.GetKeyDown(KeyCode.Escape)) OnBack(scene, game);
    }

    // Top-right corner on the main menu; on the pause screen the HUD timer is there, so the
    // gear sits under the resume button instead
    void PlaceGear(bool pauseScreen)
    {
        RectTransform rt = (RectTransform)gearButton.transform;
        Vector2 anchor = pauseScreen ? new Vector2(0.5f, 0.2f) : new Vector2(1, 1);
        if (rt.anchorMin == anchor) return;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pauseScreen ? new Vector2(0.5f, 0.5f) : new Vector2(1, 1);
        rt.anchoredPosition = pauseScreen ? Vector2.zero : new Vector2(-30, -30);
    }

    void OnBack(string scene, PatternGameBase game)
    {
        if (SettingsPanel.IsOpen)
        {
            SettingsPanel.Close();
            return;
        }

        if (game != null)
        {
            if (game.IsFinished) Load("Level Menu");
            else if (game.IsPaused) game.Resume();
            else game.Pause();
            return;
        }

        if (scene == MainMenu)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Application.Quit();
#endif
            return;
        }

        if (scene.StartsWith("Level Menu")) Load(WorldMenu);
        else Load(MainMenu);
    }

    // Goes through the scene's LevelChanger when there is one, so the fade transition plays
    static void Load(string target)
    {
        Time.timeScale = 1f;
        LevelChanger changer = FindObjectOfType<LevelChanger>();
        if (changer != null && changer.animator != null) changer.LoadLevel(target);
        else SceneManager.LoadScene(target == "Level Menu" ? WorldMenu : target);
    }
}
