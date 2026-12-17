using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// First-time hints, shown until the player finishes their first pattern:
// one for single-finger stages and one for the first two-finger stage.
// Pulsing rings mark where to put the finger(s); a line of text explains the goal.
public class TutorialOverlay : MonoBehaviour
{
    PatternGameBase game;
    string tutorialId;
    bool dual;

    Text hint;
    readonly List<Transform> rings = new List<Transform>();
    Sprite ringSprite;
    float doneTimer = -1f;

    public static void AttachIfNeeded(PatternGameBase game)
    {
        if (game == null) return;
        bool dual = game is PatternDualScript;
        string id = dual ? "Dual" : "Single";
        if (GameSettings.IsTutorialSeen(id)) return;

        TutorialOverlay overlay = game.gameObject.AddComponent<TutorialOverlay>();
        overlay.game = game;
        overlay.tutorialId = id;
        overlay.dual = dual;
    }

    void Start()
    {
        Canvas canvas = UiKit.CreateOverlayCanvas("TutorialCanvas", 120, transform);
        canvas.GetComponent<GraphicRaycaster>().enabled = false; // never blocks touches
        RectTransform safe = UiKit.CreateSafeArea(canvas.transform);

        Image back = UiKit.CreateImage("HintBackground", safe, new Color(0, 0, 0, 0.6f), true);
        back.raycastTarget = false;
        // Between the food (upper third) and the pattern (lower half)
        UiKit.Place(back.rectTransform, new Vector2(0.5f, 0.595f), Vector2.zero, new Vector2(1000, 250));
        hint = UiKit.CreateText("Hint", back.transform, "", 50, Color.white, TextAnchor.MiddleCenter, true);
        UiKit.Stretch(hint.rectTransform);
        hint.rectTransform.offsetMin = new Vector2(30, 10);
        hint.rectTransform.offsetMax = new Vector2(-30, -10);

        ringSprite = CreateRingSprite();
        for (int i = 0; i < (dual ? 2 : 1); i++)
        {
            GameObject ring = new GameObject("TutorialRing", typeof(SpriteRenderer));
            SpriteRenderer sr = ring.GetComponent<SpriteRenderer>();
            sr.sprite = ringSprite;
            sr.color = UiKit.Accent;
            // Draw above everything in the world, whatever sorting layer the patterns use
            SortingLayer[] layers = SortingLayer.layers;
            if (layers.Length > 0) sr.sortingLayerID = layers[layers.Length - 1].id;
            sr.sortingOrder = 32000;
            rings.Add(ring.transform);
        }
    }

    void Update()
    {
        if (game == null || game.IsFinished)
        {
            DestroyOverlay();
            Destroy(this);
            return;
        }

        bool hidden = game.IsPaused;
        hint.transform.parent.gameObject.SetActive(!hidden);

        if (doneTimer >= 0f)
        {
            doneTimer -= Time.unscaledDeltaTime;
            SetRingsActive(false);
            if (doneTimer < 0f) { DestroyOverlay(); Destroy(this); }
            return;
        }

        if (game.PatternsCompleted > 0)
        {
            GameSettings.MarkTutorialSeen(tutorialId);
            hint.text = "Great! Eat as much as you can\nbefore the time runs out!";
            doneTimer = 2.5f;
            return;
        }

        if (game.PlayerIsTracing)
        {
            hint.text = dual
                ? "Keep BOTH fingers on the paths\nall the way to the end!"
                : "Keep going! Follow the path\nto the end without leaving it.";
            SetRingsActive(false);
        }
        else
        {
            hint.text = dual
                ? "Use TWO fingers!\nPress both circles and trace\nboth paths at the same time."
                : "Press the glowing circle and\ntrace the path to eat the food!";
            PlaceRings();
        }
    }

    void PlaceRings()
    {
        GameObject pattern = game.CurrentPattern;
        if (pattern == null || game.IsPaused) { SetRingsActive(false); return; }

        float pulse = 0.9f + 0.25f * Mathf.Sin(Time.unscaledTime * 6f);
        for (int i = 0; i < rings.Count; i++)
        {
            Transform start = FindStart(pattern.transform, dual ? "fdcc_" + (i + 1) : "fdcc");
            bool show = start != null;
            rings[i].gameObject.SetActive(show);
            if (!show) continue;
            Vector3 p = start.position;
            p.z = -5f;
            rings[i].position = p;
            rings[i].localScale = Vector3.one * pulse;
        }
    }

    // The start circle: "<fdcc>/start", else the fdcc object, else the first child (single-finger layout)
    static Transform FindStart(Transform pattern, string fdcc)
    {
        Transform t = pattern.Find(fdcc + "/start");
        if (t == null) t = pattern.Find(fdcc);
        if (t == null && fdcc == "fdcc" && pattern.childCount > 0) t = pattern.GetChild(0);
        return t;
    }

    void SetRingsActive(bool active)
    {
        foreach (Transform r in rings) if (r != null) r.gameObject.SetActive(active);
    }

    void DestroyOverlay()
    {
        foreach (Transform r in rings) if (r != null) Destroy(r.gameObject);
        rings.Clear();
        if (hint != null) Destroy(hint.canvas.rootCanvas.gameObject);
    }

    // Ring about 1.2 world units across
    static Sprite CreateRingSprite()
    {
        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color32[] pixels = new Color32[size * size];
        float c = (size - 1) / 2f, outer = size * 0.48f, inner = size * 0.38f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                float a = Mathf.Clamp01(outer - r + 0.5f) * Mathf.Clamp01(r - inner + 0.5f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size / 1.2f);
    }
}
