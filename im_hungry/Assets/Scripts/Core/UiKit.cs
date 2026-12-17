using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Helpers for UI that is built in code (settings, tutorial hints), so it needs no new prefabs
// or scene edits. Layout units are for a 1080x2400 portrait screen; the canvas scales to fit.
public static class UiKit
{
    public static readonly Vector2 ReferenceResolution = new Vector2(1080, 2400);
    public static readonly Color Accent = new Color(1f, 0.72f, 0f);
    public static readonly Color Panel = new Color(0.12f, 0.1f, 0.1f, 0.96f);

    static Font cachedFont;
    static Sprite roundedSprite;

    // The game's HUD font (Resources/Fonts), else the first legacy Text font in the scene
    public static Font GameFont
    {
        get
        {
            if (cachedFont != null) return cachedFont;
            cachedFont = Resources.Load<Font>("Fonts/CHERI___");
            if (cachedFont != null) return cachedFont;
            foreach (Text t in Object.FindObjectsOfType<Text>(true))
            {
                if (t.font != null) { cachedFont = t.font; return cachedFont; }
            }
            cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return cachedFont;
        }
    }

    public static Canvas CreateOverlayCanvas(string name, int sortingOrder, Transform parent = null)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        if (parent != null) go.transform.SetParent(parent, false);
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        return canvas;
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null || Object.FindObjectOfType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    // A child that covers the device safe area (away from notches and rounded corners)
    public static RectTransform CreateSafeArea(Transform canvas)
    {
        RectTransform rt = CreateRect("SafeArea", canvas);
        Rect safe = Screen.safeArea;
        rt.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
        rt.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    public static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    public static void Place(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    public static Image CreateImage(string name, Transform parent, Color color, bool rounded = false)
    {
        RectTransform rt = CreateRect(name, parent);
        Image image = rt.gameObject.AddComponent<Image>();
        image.color = color;
        if (rounded)
        {
            image.sprite = RoundedSprite;
            image.type = Image.Type.Sliced;
        }
        return image;
    }

    public static Text CreateText(string name, Transform parent, string content, int fontSize, Color color,
        TextAnchor alignment = TextAnchor.MiddleCenter, bool outline = false)
    {
        RectTransform rt = CreateRect(name, parent);
        Text t = rt.gameObject.AddComponent<Text>();
        t.font = GameFont;
        t.fontSize = fontSize;
        t.alignment = alignment;
        t.color = color;
        t.text = content;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        if (outline)
        {
            Outline o = rt.gameObject.AddComponent<Outline>();
            o.effectColor = Color.black;
            o.effectDistance = new Vector2(4, -4);
        }
        return t;
    }

    public static Button CreateButton(string name, Transform parent, string label, Color background,
        Color labelColor, int fontSize, UnityEngine.Events.UnityAction onClick)
    {
        Image image = CreateImage(name, parent, background, true);
        Button button = image.gameObject.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.pressedColor = new Color(0.75f, 0.75f, 0.75f);
        button.colors = colors;
        if (onClick != null) button.onClick.AddListener(onClick);
        if (label != null)
        {
            Text t = CreateText("Label", image.transform, label, fontSize, labelColor);
            Stretch(t.rectTransform);
        }
        return button;
    }

    // White rounded rectangle, made once in code and 9-sliced
    public static Sprite RoundedSprite
    {
        get
        {
            if (roundedSprite != null) return roundedSprite;
            const int size = 64, radius = 24;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0, Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius)));
                    float dy = Mathf.Max(0, Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius)));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    byte a = (byte)(Mathf.Clamp01(radius - d + 0.5f) * 255);
                    pixels[y * size + x] = new Color32(255, 255, 255, a);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            roundedSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100,
                0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
            return roundedSprite;
        }
    }

    // Gear icon for the settings button, drawn in code
    public static Sprite CreateGearSprite(int size = 128)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color32[] pixels = new Color32[size * size];
        float c = (size - 1) / 2f;
        float outer = size * 0.46f, body = size * 0.34f, hole = size * 0.15f;
        const int teeth = 8;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c, dy = y - c;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx);
                // Teeth: square-ish wave around the body
                float wave = Mathf.Cos(angle * teeth);
                float edge = wave > 0.2f ? outer : body;
                float alpha = Mathf.Clamp01(edge - r + 0.5f) * Mathf.Clamp01(r - hole + 0.5f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
