using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OrangeMenu : MonoBehaviour {
    public Texture2D markerA, markerB;
    static readonly string[] Titles={"Среда AR Foundation","Базовая AR-сцена","Один маркер","Поверхности","Два маркера","Выбор объектов","Отслеживание лица","Объекты на лице"};
    static readonly string[] Descriptions={"Компоненты и проверка AR-сессии","Объёмный объект в реальном мире","Объект на изображении A","Поиск плоскости и перемещение","Разные модели для A и B","Куб, сфера и несколько объектов","Сетка лица с фронтальной камеры","Три объекта на вершинах сетки"};
    RectTransform root;
    void Start(){ Application.targetFrameRate=60; Screen.sleepTimeout=SleepTimeout.NeverSleep; Show(); }
    void Show(){ if(root) Destroy(root.parent.gameObject); root=OrangeUI.Root(true);
        OrangeUI.Text(OrangeUI.Stretch(root,"Brand",24,42),"O R A N G E   /   A R",25,OrangeUI.Orange,TextAnchor.MiddleLeft,true);
        OrangeUI.Text(OrangeUI.Stretch(root,"Heading",72,82),"Лаборатория AR",57,OrangeUI.Cream,TextAnchor.MiddleLeft,true);
        OrangeUI.Text(OrangeUI.Stretch(root,"Subtitle",154,62),"8 практических работ  •  Unity / ARCore",27,OrangeUI.Muted);
        var viewport=OrangeUI.Box(root,"Modes scroll",Vector2.zero,Vector2.one,new Vector2(28,110),new Vector2(-28,-240)); OrangeUI.Fill(viewport,new Color(0,0,0,0));viewport.gameObject.AddComponent<RectMask2D>();
        var content=OrangeUI.Box(viewport,"Content",new Vector2(0,1),new Vector2(1,1),new Vector2(0,-8*130),Vector2.zero); content.pivot=new Vector2(.5f,1);content.anchoredPosition=Vector2.zero;content.sizeDelta=new Vector2(0,8*130);
        var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.content=content;scroll.viewport=viewport;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;
        for(int i=0;i<8;i++){int mode=i+1;var card=OrangeUI.Stretch(content,"PR "+mode,i*130,116,0);OrangeUI.Fill(card,OrangeUI.Panel);var b=card.gameObject.AddComponent<Button>();b.targetGraphic=card.GetComponent<Image>();b.onClick.AddListener(()=>Open(mode));
            OrangeUI.Text(OrangeUI.Top(card,"No",18,12,76,88),mode.ToString("00"),42,OrangeUI.Orange,TextAnchor.MiddleCenter,true);
            OrangeUI.Text(OrangeUI.Box(card,"Title",new Vector2(0,1),new Vector2(1,1),new Vector2(110,-55),new Vector2(-24,-8)),Titles[i],29,OrangeUI.Cream,TextAnchor.MiddleLeft,true);
            OrangeUI.Text(OrangeUI.Box(card,"Desc",new Vector2(0,0),new Vector2(1,0),new Vector2(110,8),new Vector2(-20,58)),Descriptions[i],22,OrangeUI.Muted);
        }
        OrangeUI.Button(OrangeUI.Box(root,"Markers",Vector2.zero,new Vector2(1,0),new Vector2(28,22),new Vector2(-28,92)),"Маркерные изображения",Markers,true);
    }
    void Open(int i){if(i==1){Info();return;}SceneManager.LoadScene("PR"+i);}
    void Info(){Destroy(root.parent.gameObject);root=OrangeUI.Root(true);OrangeUI.Text(OrangeUI.Stretch(root,"Title",28,88),"01 / Среда AR",46,OrangeUI.Cream,TextAnchor.MiddleLeft,true);
        OrangeUI.Text(OrangeUI.Stretch(root,"Info",136,650),"AR Session — управление сеансом.\n\nXR Origin — система координат.\n\nAR Camera — видеопоток и поза устройства.\n\nAR Plane / Image / Face Manager — обнаружение поверхностей, изображений и лиц.\n\nAR Raycast Manager — пересечение луча с поверхностью.\n\nДля проверки запустите базовую сцену.",29,OrangeUI.Cream,TextAnchor.UpperLeft);
        OrangeUI.Button(OrangeUI.Stretch(root,"Launch",820,86),"Проверить AR-сессию",()=>SceneManager.LoadScene("PR2"),true); OrangeUI.Button(OrangeUI.Stretch(root,"Back",924,76),"Назад",Show);
    }
    void Markers(){Destroy(root.parent.gameObject);root=OrangeUI.Root(true);OrangeUI.Text(OrangeUI.Stretch(root,"Title",24,82),"Маркеры A / B",45,OrangeUI.Cream,TextAnchor.MiddleLeft,true);OrangeUI.Text(OrangeUI.Stretch(root,"Instructions",114,116),"Откройте PNG на другом экране или распечатайте шириной 12 см. Наведите камеру в режиме 03 или 05.",26,OrangeUI.Muted,TextAnchor.UpperLeft);
        for(int i=0;i<2;i++){var r=OrangeUI.Stretch(root,"Marker",245+i*432,380,170);var image=r.gameObject.AddComponent<RawImage>();image.texture=i==0?markerA:markerB;image.raycastTarget=false;OrangeUI.Text(OrangeUI.Stretch(root,"Name",625+i*432,40),i==0?"A — куб":"B — сфера",25,OrangeUI.Orange,TextAnchor.MiddleCenter,true);}
        OrangeUI.Button(OrangeUI.Box(root,"Back",Vector2.zero,new Vector2(1,0),new Vector2(28,20),new Vector2(-28,88)),"Назад",Show,true);
    }
}
