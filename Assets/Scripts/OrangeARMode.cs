using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class OrangeARMode : MonoBehaviour {
    public int mode;
    public Camera arCamera;
    public ARSession session;
    public ARPlaneManager planes;
    public ARRaycastManager raycasts;
    public ARTrackedImageManager images;
    public ARFaceManager faces;
    public GameObject cube,sphere,faceObject;
    public int[] faceVertexIndices={1,33,263};
    const int MaxObjects=12;
    readonly List<GameObject> placed=new List<GameObject>();
    readonly List<ARRaycastHit> hits=new List<ARRaycastHit>();
    readonly Dictionary<TrackableId,GameObject> imageObjects=new Dictionary<TrackableId,GameObject>();
    readonly Dictionary<TrackableId,GameObject[]> faceObjects=new Dictionary<TrackableId,GameObject[]>();
    GameObject selected; Text state; bool basicPlaced; bool showPlanes=true; string notice="";float noticeUntil;
    static readonly string[] Titles={"","","Базовая AR-сцена","Один маркер","Поверхности","Два маркера","Выбор объектов","Отслеживание лица","Объекты на лице"};
    static readonly string[] Help={"","","Медленно перемещайте телефон. Объект появится перед вами после запуска отслеживания.","Наведите камеру на маркер A.","Найдите плоскость. Коснитесь её, чтобы поставить или переместить куб.","Наведите камеру на маркеры A и B. Каждому соответствует своя модель.","Выберите модель. Коснитесь найденной плоскости. Максимум 12 объектов.","Расположите лицо в центре кадра. Используется фронтальная камера.","Расположите лицо в центре кадра. Три объекта следуют за вершинами сетки."};
    void Start(){ selected=cube;var r=OrangeUI.Root(false);var top=OrangeUI.Stretch(r,"Header",16,106,16);OrangeUI.Fill(top,OrangeUI.Panel);OrangeUI.Button(OrangeUI.Top(top,"Back",8,12,100,82),"‹",OrangeUI.Back,true,42);OrangeUI.Text(OrangeUI.Box(top,"Title",new Vector2(0,0),Vector2.one,new Vector2(122,8),new Vector2(-8,-8)),mode.ToString("00")+" / "+Titles[mode],32,OrangeUI.Cream,TextAnchor.MiddleLeft,true);
        var info=OrangeUI.Stretch(r,"Help",136,150,16);OrangeUI.Fill(info,OrangeUI.Panel);OrangeUI.Text(OrangeUI.Box(info,"Instructions",Vector2.zero,Vector2.one,new Vector2(18,10),new Vector2(-18,-10)),Help[mode],25,OrangeUI.Cream,TextAnchor.MiddleLeft);
        var bottom=OrangeUI.Box(r,"Controls",Vector2.zero,new Vector2(1,0),new Vector2(16,18),new Vector2(-16,mode==6?260:180));OrangeUI.Fill(bottom,OrangeUI.Panel);state=OrangeUI.Text(OrangeUI.Stretch(bottom,"State",8,64,16),"Запуск AR…",26,OrangeUI.Orange,TextAnchor.MiddleLeft,true);
        if(mode==6){OrangeUI.Button(OrangeUI.Box(bottom,"Cube",new Vector2(0,1),new Vector2(.5f,1),new Vector2(12,-148),new Vector2(-6,-76)),"Куб",()=>Choose(cube,"Куб"),true);OrangeUI.Button(OrangeUI.Box(bottom,"Sphere",new Vector2(.5f,1),new Vector2(1,1),new Vector2(6,-148),new Vector2(-12,-76)),"Сфера",()=>Choose(sphere,"Сфера"),true);}
        OrangeUI.Button(OrangeUI.Box(bottom,"Reset",Vector2.zero,new Vector2(.5f,0),new Vector2(12,12),new Vector2(-6,88)),"Сброс",ResetContent);
        OrangeUI.Button(OrangeUI.Box(bottom,"Second",new Vector2(.5f,0),new Vector2(1,0),new Vector2(6,12),new Vector2(-12,88)),planes?"Сетка плоскостей":"В меню",()=>{if(planes){showPlanes=!showPlanes;ApplyPlaneVisibility();}else OrangeUI.Back();});
        if(images)images.trackedImagesChanged+=ImagesChanged;
        if(faces)faces.facesChanged+=FacesChanged;
    }
    void Choose(GameObject model,string name){selected=model;Notify("Выбрано: "+name);}
    void Notify(string msg){notice=msg;noticeUntil=Time.unscaledTime+2.5f;}
    void Update(){if(Input.GetKeyDown(KeyCode.Escape)){OrangeUI.Back();return;}
        if(state){string s;switch(ARSession.state){case ARSessionState.Unsupported:s="ARCore недоступен";break;case ARSessionState.NeedsInstall:s="Установите Google Play Services for AR";break;case ARSessionState.Installing:s="Установка ARCore…";break;case ARSessionState.SessionTracking:s="AR: отслеживание активно";break;case ARSessionState.SessionInitializing:s="AR: перемещайте телефон медленно";break;default:s="AR: запуск / проверка камеры";break;}
            if(ARSession.state==ARSessionState.SessionTracking){if(planes)s+=" · плоскости: "+planes.trackables.count;if(images)s+=" · маркеры: "+imageObjects.Count;if(faces)s+=" · лица: "+faces.trackables.count;if(mode==6)s+=" · "+placed.Count+"/"+MaxObjects;}state.text=Time.unscaledTime<noticeUntil?notice:s;}
        if(planes)ApplyPlaneVisibility();
        if(ARSession.state!=ARSessionState.SessionTracking)return;
        if(mode==2&&!basicPlaced){var pos=arCamera.transform.position+arCamera.transform.forward*.8f;placed.Add(Instantiate(cube,pos,Quaternion.identity));basicPlaced=true;}
        if((mode==4||mode==6)&&Input.touchCount>0){var touch=Input.GetTouch(0);if(touch.phase!=TouchPhase.Began||EventSystem.current.IsPointerOverGameObject(touch.fingerId))return; if(!raycasts.Raycast(touch.position,hits,TrackableType.PlaneWithinPolygon)){Notify("Поверхность пока не найдена");return;}var pose=hits[0].pose; if(mode==4&&placed.Count>0)placed[0].transform.SetPositionAndRotation(pose.position,pose.rotation);else if(placed.Count<MaxObjects)placed.Add(Instantiate(selected,pose.position,pose.rotation));else Notify("Достигнут лимит объектов");}
    }
    void ApplyPlaneVisibility(){foreach(var p in planes.trackables){var renderer=p.GetComponent<MeshRenderer>();if(renderer)renderer.enabled=showPlanes&&p.trackingState==TrackingState.Tracking;}}
    void ImagesChanged(ARTrackedImagesChangedEventArgs args){foreach(var image in args.added)UpdateImage(image);foreach(var image in args.updated)UpdateImage(image);foreach(var image in args.removed){if(imageObjects.TryGetValue(image.trackableId,out var g))Destroy(g);imageObjects.Remove(image.trackableId);}}
    void UpdateImage(ARTrackedImage image){if(mode==3&&image.referenceImage.name!="A")return;if(!imageObjects.TryGetValue(image.trackableId,out var obj)){obj=Instantiate(image.referenceImage.name=="B"?sphere:cube,image.transform);obj.transform.localPosition=Vector3.zero;obj.transform.localRotation=Quaternion.identity;imageObjects.Add(image.trackableId,obj);}obj.SetActive(image.trackingState==TrackingState.Tracking);}
    void FacesChanged(ARFacesChangedEventArgs args){foreach(var face in args.added)UpdateFace(face);foreach(var face in args.updated)UpdateFace(face);foreach(var face in args.removed){if(faceObjects.TryGetValue(face.trackableId,out var items))foreach(var o in items)if(o)Destroy(o);faceObjects.Remove(face.trackableId);}}
    void UpdateFace(ARFace face){var r=face.GetComponent<MeshRenderer>();if(r)r.enabled=mode==7&&face.trackingState==TrackingState.Tracking;if(mode!=8)return;if(!faceObjects.TryGetValue(face.trackableId,out var objects)){objects=new GameObject[faceVertexIndices.Length];for(int i=0;i<objects.Length;i++)objects[i]=Instantiate(faceObject,face.transform);faceObjects.Add(face.trackableId,objects);}var vertices=face.vertices;for(int i=0;i<objects.Length;i++){int index=faceVertexIndices[i];bool tracked=face.trackingState==TrackingState.Tracking&&index>=0&&index<vertices.Length;objects[i].SetActive(tracked);if(tracked)objects[i].transform.localPosition=vertices[index];}}
    void ResetContent(){foreach(var g in placed)Destroy(g);placed.Clear();foreach(var g in imageObjects.Values)Destroy(g);imageObjects.Clear();foreach(var objects in faceObjects.Values)foreach(var g in objects)Destroy(g);faceObjects.Clear();basicPlaced=false;if(session)session.Reset();Notify("Сессия сброшена");}
    void OnDestroy(){if(images)images.trackedImagesChanged-=ImagesChanged;if(faces)faces.facesChanged-=FacesChanged;}
}
