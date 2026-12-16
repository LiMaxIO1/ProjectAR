using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;

// Общие элементы интерфейса: бирюзовая тема на тёмно-синем фоне.
public static class AquaUI {
    public static readonly Color
        Ink    = new Color32(12, 24, 34, 255),    // фон
        Panel  = new Color32(22, 41, 56, 244),    // карточки и панели
        Raised = new Color32(31, 57, 76, 250),    // вторичные кнопки
        Aqua   = new Color32(46, 196, 182, 255),  // акцент
        Coral  = new Color32(255, 122, 102, 255), // второй акцент
        Light  = new Color32(232, 246, 245, 255), // основной текст
        Muted  = new Color32(140, 178, 189, 255); // второстепенный текст
    static Font font;

    public static RectTransform Root(bool menu) {
        var root = new GameObject("Aqua UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(720, 1600);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0;
        if (!EventSystem.current) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        if (menu) { var bg = root.AddComponent<Image>(); bg.color = Ink; bg.raycastTarget = false; }
        var safe = Box(root.transform, "Safe area", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var a = Screen.safeArea;
        safe.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height);
        safe.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height);
        return safe;
    }

    public static RectTransform Box(Transform p, string name, Vector2 amin, Vector2 amax, Vector2 min, Vector2 max) {
        var go = new GameObject(name, typeof(RectTransform)); var r = go.GetComponent<RectTransform>();
        r.SetParent(p, false); r.anchorMin = amin; r.anchorMax = amax; r.offsetMin = min; r.offsetMax = max; return r;
    }
    public static RectTransform Top(Transform p, string name, float x, float y, float width, float height) {
        return Box(p, name, new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, -y - height), new Vector2(x + width, -y));
    }
    public static RectTransform Stretch(Transform p, string name, float y, float h, float margin = 28) {
        return Box(p, name, new Vector2(0, 1), new Vector2(1, 1), new Vector2(margin, -y - h), new Vector2(-margin, -y));
    }
    public static Image Fill(RectTransform r, Color color) { var i = r.gameObject.AddComponent<Image>(); i.color = color; return i; }

    // Тонкая акцентная рамка вокруг элемента.
    public static void Border(RectTransform r, Color color, float width = 2) {
        var o = r.gameObject.AddComponent<Outline>(); o.effectColor = color; o.effectDistance = new Vector2(width, -width);
    }
    // Цветная полоса-маркер слева у карточки.
    public static void Stripe(RectTransform r, Color color, float width = 8) {
        var s = Box(r, "Stripe", Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(width, 0));
        Fill(s, color).raycastTarget = false;
    }

    public static Text Text(RectTransform r, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = false) {
        if (!font) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var t = r.gameObject.AddComponent<Text>();
        t.font = font; t.text = text; t.fontSize = size; t.color = color; t.alignment = anchor;
        t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate; t.lineSpacing = 1.1f;
        return t;
    }

    public static Button Button(RectTransform r, string text, Action action, bool primary = false, int size = 27) {
        Fill(r, primary ? Aqua : Raised);
        if (!primary) Border(r, new Color(Aqua.r, Aqua.g, Aqua.b, .55f));
        var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = r.GetComponent<Image>();
        var c = b.colors; c.highlightedColor = new Color32(190, 240, 234, 255); c.pressedColor = new Color32(120, 200, 192, 255); b.colors = c;
        Text(Box(r, "Label", Vector2.zero, Vector2.one, new Vector2(12, 4), new Vector2(-12, -4)), text, size, primary ? Ink : Light, TextAnchor.MiddleCenter, true);
        b.onClick.AddListener(() => action());
        return b;
    }
    // Переключение вида кнопки между основной и вторичной (для выбранного варианта).
    public static void SetPrimary(Button b, bool primary) {
        if (!b) return;
        ((Image)b.targetGraphic).color = primary ? Aqua : Raised;
        var label = b.GetComponentInChildren<Text>(); if (label) label.color = primary ? Ink : Light;
    }
    public static void SetLabel(Button b, string text) { var label = b ? b.GetComponentInChildren<Text>() : null; if (label) label.text = text; }

    public static void Back() { SceneManager.LoadScene("Menu"); }
}
