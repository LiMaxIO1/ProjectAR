using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Контроллер AR-режимов ПР2–ПР8. Работает с реальными менеджерами AR Foundation на сцене.
public class AquaARMode : MonoBehaviour {
    public int mode;
    public Camera arCamera;
    public ARSession session;
    public ARPlaneManager planes;
    public ARRaycastManager raycasts;
    public ARTrackedImageManager images;
    public ARFaceManager faces;
    [FormerlySerializedAs("cube")] public GameObject modelA;     // префаб «A» — куб
    [FormerlySerializedAs("sphere")] public GameObject modelB;   // префаб «B» — цилиндр
    public GameObject faceObject;                                // метка на лице
    // Индексы вершин сетки лица ARCore: кончик носа, лоб, левая и правая скулы.
    public int[] faceVertexIndices = { 1, 10, 234, 454 };
    public float spinSpeed = 25f;                                // град/с для объекта ПР2
    const int MaxObjects = 10;

    readonly List<GameObject> placed = new List<GameObject>();
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    readonly Dictionary<TrackableId, GameObject> imageObjects = new Dictionary<TrackableId, GameObject>();
    readonly Dictionary<TrackableId, GameObject[]> faceObjects = new Dictionary<TrackableId, GameObject[]>();
    GameObject selected; Text state; Button chooseA, chooseB, planeToggle;
    bool basicPlaced, showPlanes = true; string notice = ""; float noticeUntil;

    static readonly string[] Titles = { "", "", "Базовая AR-сцена", "Маркер A", "Поверхности", "Маркеры A и B", "Выбор объектов", "Отслеживание лица", "Объекты на лице" };
    static readonly string[] Help = { "", "",
        "Медленно ведите телефон по сторонам. Когда отслеживание запустится, перед вами появится вращающийся куб.",
        "Наведите заднюю камеру на маркер A — на нём появится куб.",
        "Найдите плоскость (подсветится бирюзовой сеткой). Касание ставит куб, повторное — переносит его.",
        "Наведите камеру на маркеры A и B: на A появится куб, на B — цилиндр.",
        "Выберите модель и касайтесь найденных плоскостей. Не больше 10 объектов, последний можно отменить.",
        "Держите лицо в центре кадра. Работает фронтальная камера, сетка лица подсвечивается.",
        "Держите лицо в центре кадра. Четыре метки следуют за носом, лбом и скулами." };

    void Start() {
        selected = modelA;
        var r = AquaUI.Root(false);

        var top = AquaUI.Stretch(r, "Header", 16, 100, 16); AquaUI.Fill(top, AquaUI.Panel);
        AquaUI.Button(AquaUI.Top(top, "Back", 10, 10, 80, 80), "‹", AquaUI.Back, true, 44);
        AquaUI.Text(AquaUI.Box(top, "Title", Vector2.zero, Vector2.one, new Vector2(108, 8), new Vector2(-12, -8)), mode.ToString("00") + "  ·  " + Titles[mode], 31, AquaUI.Light, TextAnchor.MiddleLeft, true);

        var info = AquaUI.Stretch(r, "Help", 128, 130, 16); AquaUI.Fill(info, AquaUI.Panel); AquaUI.Stripe(info, AquaUI.Aqua);
        AquaUI.Text(AquaUI.Box(info, "Instructions", Vector2.zero, Vector2.one, new Vector2(28, 10), new Vector2(-16, -10)), Help[mode], 24, AquaUI.Light, TextAnchor.MiddleLeft);

        var pill = AquaUI.Stretch(r, "Status", 270, 58, 16); AquaUI.Fill(pill, new Color(AquaUI.Ink.r, AquaUI.Ink.g, AquaUI.Ink.b, .82f)); AquaUI.Border(pill, AquaUI.Aqua, 2);
        state = AquaUI.Text(AquaUI.Box(pill, "State", Vector2.zero, Vector2.one, new Vector2(18, 4), new Vector2(-18, -4)), "Запуск AR…", 24, AquaUI.Aqua, TextAnchor.MiddleCenter, true);

        bool choice = mode == 6;
        var bottom = AquaUI.Box(r, "Controls", Vector2.zero, new Vector2(1, 0), new Vector2(16, 18), new Vector2(-16, choice ? 206 : 110)); AquaUI.Fill(bottom, AquaUI.Panel);
        if (choice) {
            chooseA = AquaUI.Button(Cell(bottom, "Cube", 0, 2, 108, 190), "Куб", () => Choose(modelA, "куб"), true);
            chooseB = AquaUI.Button(Cell(bottom, "Cylinder", 1, 2, 108, 190), "Цилиндр", () => Choose(modelB, "цилиндр"));
            AquaUI.Button(Cell(bottom, "Undo", 0, 3, 14, 92), "Отменить", Undo, false, 23);
            AquaUI.Button(Cell(bottom, "Reset", 1, 3, 14, 92), "Сброс", ResetContent, false, 23);
            planeToggle = AquaUI.Button(Cell(bottom, "Planes", 2, 3, 14, 92), PlaneLabel(), TogglePlanes, false, 23);
        } else {
            AquaUI.Button(Cell(bottom, "Reset", 0, 2, 14, 92), "Сброс", ResetContent);
            if (planes) planeToggle = AquaUI.Button(Cell(bottom, "Planes", 1, 2, 14, 92), PlaneLabel(), TogglePlanes);
            else AquaUI.Button(Cell(bottom, "Menu", 1, 2, 14, 92), "В меню", AquaUI.Back);
        }
        if (images) images.trackedImagesChanged += ImagesChanged;
        if (faces) faces.facesChanged += FacesChanged;
    }

    // Ячейка в строке нижней панели: index из count, по вертикали от y0 до y1 снизу.
    static RectTransform Cell(RectTransform parent, string name, int index, int count, float y0, float y1) {
        float a = (float)index / count, b = (float)(index + 1) / count;
        return AquaUI.Box(parent, name, new Vector2(a, 0), new Vector2(b, 0), new Vector2(index == 0 ? 12 : 6, y0), new Vector2(index == count - 1 ? -12 : -6, y1));
    }

    string PlaneLabel() { return showPlanes ? "Плоскости: вкл" : "Плоскости: выкл"; }
    void TogglePlanes() { showPlanes = !showPlanes; AquaUI.SetLabel(planeToggle, PlaneLabel()); if (planes) ApplyPlaneVisibility(); }

    void Choose(GameObject model, string name) {
        selected = model;
        AquaUI.SetPrimary(chooseA, model == modelA); AquaUI.SetPrimary(chooseB, model == modelB);
        Notify("Выбрано: " + name);
    }
    void Notify(string msg) { notice = msg; noticeUntil = Time.unscaledTime + 2.5f; }

    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) { AquaUI.Back(); return; }
        if (state) state.text = Time.unscaledTime < noticeUntil ? notice : StatusText();
        if (planes) ApplyPlaneVisibility();
        if (ARSession.state != ARSessionState.SessionTracking) return;

        if (mode == 2) {
            if (!basicPlaced) {
                var pos = arCamera.transform.position + arCamera.transform.forward * 1f;
                placed.Add(Instantiate(modelA, pos, Quaternion.identity)); basicPlaced = true;
            }
            foreach (var g in placed) if (g) g.transform.Rotate(0, spinSpeed * Time.deltaTime, 0, Space.World);
        }

        if ((mode == 4 || mode == 6) && Input.touchCount > 0) {
            var touch = Input.GetTouch(0);
            if (touch.phase != TouchPhase.Began || EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return;
            if (!raycasts.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon)) { Notify("Поверхность пока не найдена"); return; }
            var pose = hits[0].pose; var rotation = FacingCamera(pose);
            if (mode == 4 && placed.Count > 0) placed[0].transform.SetPositionAndRotation(pose.position, rotation);
            else if (placed.Count < MaxObjects) placed.Add(Instantiate(mode == 4 ? modelA : selected, pose.position, rotation));
            else Notify("Достигнут лимит: " + MaxObjects + " объектов");
        }
    }

    string StatusText() {
        string s;
        switch (ARSession.state) {
            case ARSessionState.Unsupported: s = "ARCore недоступен на устройстве"; break;
            case ARSessionState.NeedsInstall: s = "Установите Google Play Services for AR"; break;
            case ARSessionState.Installing: s = "Установка ARCore…"; break;
            case ARSessionState.SessionTracking: s = "Отслеживание активно"; break;
            case ARSessionState.SessionInitializing: s = "Инициализация: двигайте телефон"; break;
            default: s = "Запуск AR / проверка камеры"; break;
        }
        if (ARSession.state == ARSessionState.SessionTracking) {
            if (planes) s += "  ·  плоскостей " + planes.trackables.count;
            if (images) s += "  ·  маркеров " + imageObjects.Count;
            if (faces) s += "  ·  лиц " + faces.trackables.count;
            if (mode == 6) s += "  ·  " + placed.Count + "/" + MaxObjects;
        }
        return s;
    }

    // На горизонтальной плоскости объект разворачивается к пользователю, на вертикальной — по позе плоскости.
    Quaternion FacingCamera(Pose pose) {
        if (Vector3.Dot(pose.up, Vector3.up) < .9f) return pose.rotation;
        var dir = arCamera.transform.position - pose.position; dir.y = 0;
        return dir.sqrMagnitude > 1e-4f ? Quaternion.LookRotation(dir, Vector3.up) : pose.rotation;
    }

    void ApplyPlaneVisibility() {
        foreach (var p in planes.trackables) {
            var renderer = p.GetComponent<MeshRenderer>();
            if (renderer) renderer.enabled = showPlanes && p.trackingState == TrackingState.Tracking;
        }
    }

    void ImagesChanged(ARTrackedImagesChangedEventArgs args) {
        foreach (var image in args.added) UpdateImage(image);
        foreach (var image in args.updated) UpdateImage(image);
        foreach (var image in args.removed) {
            if (imageObjects.TryGetValue(image.trackableId, out var g)) Destroy(g);
            imageObjects.Remove(image.trackableId);
        }
    }

    // Префаб выбирается по имени изображения в библиотеке: A → модель A, B → модель B.
    void UpdateImage(ARTrackedImage image) {
        string name = image.referenceImage.name;
        if (mode == 3 && name != "A") return;
        if (!imageObjects.TryGetValue(image.trackableId, out var obj)) {
            obj = Instantiate(name == "B" ? modelB : modelA, image.transform);
            obj.transform.localPosition = Vector3.zero; obj.transform.localRotation = Quaternion.identity;
            imageObjects.Add(image.trackableId, obj);
        }
        obj.SetActive(image.trackingState == TrackingState.Tracking);
    }

    void FacesChanged(ARFacesChangedEventArgs args) {
        foreach (var face in args.added) UpdateFace(face);
        foreach (var face in args.updated) UpdateFace(face);
        foreach (var face in args.removed) {
            if (faceObjects.TryGetValue(face.trackableId, out var items)) foreach (var o in items) if (o) Destroy(o);
            faceObjects.Remove(face.trackableId);
        }
    }

    void UpdateFace(ARFace face) {
        var r = face.GetComponent<MeshRenderer>();
        if (r) r.enabled = mode == 7 && face.trackingState == TrackingState.Tracking;
        if (mode != 8) return;
        if (!faceObjects.TryGetValue(face.trackableId, out var objects)) {
            objects = new GameObject[faceVertexIndices.Length];
            for (int i = 0; i < objects.Length; i++) objects[i] = Instantiate(faceObject, face.transform);
            faceObjects.Add(face.trackableId, objects);
        }
        var vertices = face.vertices;
        for (int i = 0; i < objects.Length; i++) {
            int index = faceVertexIndices[i];
            bool tracked = face.trackingState == TrackingState.Tracking && index >= 0 && index < vertices.Length;
            objects[i].SetActive(tracked);
            if (tracked) objects[i].transform.localPosition = vertices[index];
        }
    }

    void Undo() {
        if (placed.Count == 0) { Notify("Нечего отменять"); return; }
        var last = placed[placed.Count - 1]; placed.RemoveAt(placed.Count - 1);
        if (last) Destroy(last); Notify("Последний объект удалён");
    }

    void ResetContent() {
        foreach (var g in placed) Destroy(g); placed.Clear();
        foreach (var g in imageObjects.Values) Destroy(g); imageObjects.Clear();
        foreach (var objects in faceObjects.Values) foreach (var g in objects) Destroy(g); faceObjects.Clear();
        basicPlaced = false; if (session) session.Reset(); Notify("Сессия сброшена");
    }

    void OnDestroy() {
        if (images) images.trackedImagesChanged -= ImagesChanged;
        if (faces) faces.facesChanged -= FacesChanged;
    }
}
