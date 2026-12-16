using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Главное меню: сетка 2×4 карточек практических работ, обзор среды (ПР1) и просмотр маркеров.
public class AquaMenu : MonoBehaviour {
    public Texture2D markerA, markerB;
    static readonly string[] Titles = {
        "Среда AR Foundation", "Базовая AR-сцена", "Маркер A", "Поверхности",
        "Маркеры A и B", "Выбор объектов", "Отслеживание лица", "Объекты на лице" };
    static readonly string[] Descriptions = {
        "Компоненты сцены и примеры", "Вращающийся объект в мире", "Куб на изображении A", "Касание ставит и двигает куб",
        "Куб на A, цилиндр на B", "Куб или цилиндр, до 10 штук", "Сетка лица, фронтальная камера", "Четыре метки на точках сетки" };
    const float TileHeight = 230, Gap = 16;
    RectTransform root;

    void Start() { Application.targetFrameRate = 60; Screen.sleepTimeout = SleepTimeout.NeverSleep; Show(); }

    RectTransform NewScreen() { if (root) Destroy(root.parent.gameObject); root = AquaUI.Root(true); return root; }

    void Header(string brand, string heading, string subtitle) {
        AquaUI.Text(AquaUI.Stretch(root, "Brand", 24, 40), brand, 24, AquaUI.Aqua, TextAnchor.MiddleLeft, true);
        AquaUI.Text(AquaUI.Stretch(root, "Heading", 66, 80), heading, 52, AquaUI.Light, TextAnchor.MiddleLeft, true);
        if (subtitle != null) AquaUI.Text(AquaUI.Stretch(root, "Subtitle", 146, 52), subtitle, 25, AquaUI.Muted);
        AquaUI.Fill(AquaUI.Top(root, "Rule", 28, subtitle != null ? 206 : 154, 120, 5), AquaUI.Coral).raycastTarget = false;
    }

    void Show() {
        NewScreen();
        Header("A Q U A   ·   A R", "AR-практикум", "Unity  ·  AR Foundation  ·  ARCore");
        var viewport = AquaUI.Box(root, "Modes scroll", Vector2.zero, Vector2.one, new Vector2(28, 122), new Vector2(-28, -236));
        AquaUI.Fill(viewport, new Color(0, 0, 0, 0)); viewport.gameObject.AddComponent<RectMask2D>();
        float height = 4 * TileHeight + 3 * Gap;
        var content = AquaUI.Box(viewport, "Content", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -height), Vector2.zero);
        content.pivot = new Vector2(.5f, 1); content.anchoredPosition = Vector2.zero; content.sizeDelta = new Vector2(0, height);
        var scroll = viewport.gameObject.AddComponent<ScrollRect>();
        scroll.content = content; scroll.viewport = viewport; scroll.horizontal = false; scroll.movementType = ScrollRect.MovementType.Clamped;
        for (int i = 0; i < 8; i++) Tile(content, i);
        AquaUI.Button(AquaUI.Box(root, "Markers", Vector2.zero, new Vector2(.64f, 0), new Vector2(28, 24), new Vector2(-8, 98)), "Маркеры A / B", Markers, true);
        AquaUI.Button(AquaUI.Box(root, "Exit", new Vector2(.64f, 0), new Vector2(1, 0), new Vector2(8, 24), new Vector2(-28, 98)), "Выход", Application.Quit);
    }

    void Tile(RectTransform content, int i) {
        int mode = i + 1, row = i / 2, col = i % 2;
        float top = row * (TileHeight + Gap);
        var tile = AquaUI.Box(content, "PR " + mode, new Vector2(col * .5f, 1), new Vector2(col * .5f + .5f, 1),
            new Vector2(col == 0 ? 0 : Gap / 2, -top - TileHeight), new Vector2(col == 0 ? -Gap / 2 : 0, -top));
        AquaUI.Fill(tile, AquaUI.Panel);
        var b = tile.gameObject.AddComponent<Button>(); b.targetGraphic = tile.GetComponent<Image>(); b.onClick.AddListener(() => Open(mode));
        AquaUI.Fill(AquaUI.Box(tile, "Bar", new Vector2(0, 1), Vector2.one, new Vector2(0, -6), Vector2.zero), mode == 1 ? AquaUI.Coral : AquaUI.Aqua).raycastTarget = false;
        AquaUI.Text(AquaUI.Top(tile, "No", 20, 20, 110, 60), mode.ToString("00"), 46, AquaUI.Aqua, TextAnchor.MiddleLeft, true);
        AquaUI.Text(AquaUI.Box(tile, "Tag", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-96, -66), new Vector2(-16, -24)), "ПР", 22, AquaUI.Muted, TextAnchor.MiddleRight, true);
        AquaUI.Text(AquaUI.Box(tile, "Title", new Vector2(0, 1), Vector2.one, new Vector2(20, -160), new Vector2(-14, -86)), Titles[i], 27, AquaUI.Light, TextAnchor.UpperLeft, true);
        AquaUI.Text(AquaUI.Box(tile, "Desc", Vector2.zero, new Vector2(1, 0), new Vector2(20, 12), new Vector2(-14, 72)), Descriptions[i], 20, AquaUI.Muted, TextAnchor.UpperLeft);
    }

    void Open(int i) { if (i == 1) { Info(); return; } SceneManager.LoadScene("PR" + i); }

    // ПР1: состав AR Foundation и примеры применения сцен-образцов.
    void Info() {
        NewScreen();
        Header("ПРАКТИЧЕСКАЯ РАБОТА 01", "Среда AR Foundation", null);
        var viewport = AquaUI.Box(root, "Info scroll", Vector2.zero, Vector2.one, new Vector2(28, 210), new Vector2(-28, -180));
        AquaUI.Fill(viewport, AquaUI.Panel); viewport.gameObject.AddComponent<RectMask2D>(); AquaUI.Stripe(viewport, AquaUI.Aqua);
        var content = AquaUI.Box(viewport, "Content", new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero);
        content.pivot = new Vector2(.5f, 1); content.anchoredPosition = Vector2.zero;
        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(32, 20, 26, 26); layout.childControlWidth = true; layout.childControlHeight = true;
        layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
        var fitter = content.gameObject.AddComponent<ContentSizeFitter>(); fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var body = AquaUI.Box(content, "Body", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var text = AquaUI.Text(body, InfoText, 25, AquaUI.Light, TextAnchor.UpperLeft);
        text.supportRichText = true; text.verticalOverflow = VerticalWrapMode.Overflow;
        var scroll = viewport.gameObject.AddComponent<ScrollRect>();
        scroll.content = content; scroll.viewport = viewport; scroll.horizontal = false; scroll.movementType = ScrollRect.MovementType.Clamped;
        AquaUI.Button(AquaUI.Box(root, "Launch", Vector2.zero, new Vector2(1, 0), new Vector2(28, 114), new Vector2(-28, 190)), "Проверить AR-сессию", () => SceneManager.LoadScene("PR2"), true);
        AquaUI.Button(AquaUI.Box(root, "Back", Vector2.zero, new Vector2(1, 0), new Vector2(28, 24), new Vector2(-28, 96)), "Назад", Show);
    }

    const string InfoText =
        "<color=#2EC4B6><b>ОБЪЕКТЫ СЦЕНЫ</b></color>\n\n" +
        "<b>AR Session</b> — жизненный цикл AR-сеанса и связь с подсистемами устройства.\n\n" +
        "<b>XR Origin</b> — система координат сцены; внутри находится AR Camera.\n\n" +
        "<b>AR Camera</b> — видеопоток камеры и положение устройства.\n\n" +
        "<b>AR Plane / Tracked Image / Face Manager</b> — поверхности, изображения и лица.\n\n" +
        "<b>AR Raycast Manager</b> — луч из точки касания до найденной поверхности.\n\n" +
        "<b>EventSystem</b> — обработка касаний интерфейса.\n\n" +
        "<color=#2EC4B6><b>СЦЕНЫ-ПРИМЕРЫ И ПРИМЕНЕНИЕ</b></color>\n\n" +
        "<b>Simple AR</b> — поставить куб на пол касанием.\n" +
        "<b>Plane Detection</b> — найти пол или стол для мебели.\n" +
        "<b>Image Tracking</b> — модель поверх рекламного плаката.\n" +
        "<b>Face Tracking</b> — маски и очки на лице.\n" +
        "<b>Anchors</b> — объект закреплён в комнате.\n" +
        "<b>Occlusion</b> — объект прячется за реальным столом.\n" +
        "<b>Environment Probes</b> — отражения и освещение.\n" +
        "<b>Check Support</b> — поддерживает ли устройство AR.\n\n" +
        "<color=#2EC4B6><b>В ЭТОМ ПРИЛОЖЕНИИ</b></color>\n\n" +
        "02 — базовая сцена,  03 и 05 — изображения,\n04 и 06 — поверхности,  07 и 08 — лицо.";

    void Markers() {
        NewScreen();
        Header("МАРКЕРНЫЕ ИЗОБРАЖЕНИЯ", "Маркеры A и B", null);
        AquaUI.Text(AquaUI.Stretch(root, "Instructions", 180, 110), "Откройте PNG на другом экране или распечатайте шириной 12 см без полей. Используются в режимах 03 и 05.", 25, AquaUI.Muted, TextAnchor.UpperLeft);
        for (int i = 0; i < 2; i++) {
            var frame = AquaUI.Box(root, "Marker " + (i == 0 ? "A" : "B"), new Vector2(i * .5f, 1), new Vector2(i * .5f + .5f, 1),
                new Vector2(i == 0 ? 28 : 8, -650), new Vector2(i == 0 ? -8 : -28, -310));
            AquaUI.Fill(frame, AquaUI.Panel); AquaUI.Border(frame, i == 0 ? AquaUI.Aqua : AquaUI.Coral, 3);
            var inner = AquaUI.Box(frame, "Image", Vector2.zero, Vector2.one, new Vector2(10, 10), new Vector2(-10, -10));
            var image = inner.gameObject.AddComponent<RawImage>(); image.texture = i == 0 ? markerA : markerB; image.raycastTarget = false;
            var fit = inner.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = 1;
            AquaUI.Text(AquaUI.Box(root, "Caption", new Vector2(i * .5f, 1), new Vector2(i * .5f + .5f, 1),
                new Vector2(i == 0 ? 28 : 8, -710), new Vector2(i == 0 ? -8 : -28, -660)), i == 0 ? "A → куб" : "B → цилиндр", 27, i == 0 ? AquaUI.Aqua : AquaUI.Coral, TextAnchor.MiddleCenter, true);
        }
        var tip = AquaUI.Stretch(root, "Tip", 750, 150); AquaUI.Fill(tip, AquaUI.Panel); AquaUI.Stripe(tip, AquaUI.Coral);
        AquaUI.Text(AquaUI.Box(tip, "Text", Vector2.zero, Vector2.one, new Vector2(28, 12), new Vector2(-16, -12)),
            "Не наводите камеру на экран этого же телефона. Избегайте бликов и слабого освещения.", 24, AquaUI.Light, TextAnchor.MiddleLeft);
        AquaUI.Button(AquaUI.Box(root, "Back", Vector2.zero, new Vector2(1, 0), new Vector2(28, 24), new Vector2(-28, 96)), "Назад", Show, true);
    }
}
