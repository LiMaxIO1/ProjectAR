using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;

public static class OrangeUI {
    public static readonly Color Ink = new Color32(27,20,17,255), Panel = new Color32(51,35,27,246), Orange = new Color32(255,132,48,255), Cream = new Color32(255,240,222,255), Muted = new Color32(224,176,139,255);
    static Font font;
    public static RectTransform Root(bool menu) {
        var root = new GameObject("Orange UI", typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=root.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(720,1600); scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; scaler.matchWidthOrHeight=0;
        if(!EventSystem.current) new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        if(menu) { var bg= root.AddComponent<Image>(); bg.color=Ink; bg.raycastTarget=false; }
        var safe=Box(root.transform,"Safe area",Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        var a=Screen.safeArea; safe.anchorMin=new Vector2(a.xMin/Screen.width,a.yMin/Screen.height); safe.anchorMax=new Vector2(a.xMax/Screen.width,a.yMax/Screen.height);
        return safe;
    }
    public static RectTransform Box(Transform p,string name,Vector2 amin,Vector2 amax,Vector2 min,Vector2 max) {
        var go=new GameObject(name,typeof(RectTransform)); var r=go.GetComponent<RectTransform>(); r.SetParent(p,false); r.anchorMin=amin;r.anchorMax=amax;r.offsetMin=min;r.offsetMax=max; return r;
    }
    public static RectTransform Top(Transform p,string name,float x,float y,float width,float height) { return Box(p,name,new Vector2(0,1),new Vector2(0,1),new Vector2(x,-y-height),new Vector2(x+width,-y)); }
    public static RectTransform Stretch(Transform p,string name,float y,float h,float margin=28) { return Box(p,name,new Vector2(0,1),new Vector2(1,1),new Vector2(margin,-y-h),new Vector2(-margin,-y)); }
    public static void Fill(RectTransform r,Color color) { r.gameObject.AddComponent<Image>().color=color; }
    public static Text Text(RectTransform r,string text,int size,Color color,TextAnchor anchor=TextAnchor.MiddleLeft,bool bold=false) {
        if(!font)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var t=r.gameObject.AddComponent<Text>();t.font=font;t.text=text;t.fontSize=size;t.color=color;t.alignment=anchor;t.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;
    }
    public static Button Button(RectTransform r,string text,Action action,bool primary=false,int size=27) {
        Fill(r,primary?Orange:Panel);var b=r.gameObject.AddComponent<Button>(); b.targetGraphic=r.GetComponent<Image>();var c=b.colors;c.highlightedColor=new Color32(255,202,157,255); c.pressedColor=new Color32(235,143,80,255);b.colors=c;
        Text(Box(r,"Label",Vector2.zero,Vector2.one,new Vector2(12,4),new Vector2(-12,-4)),text,size,primary?Ink:Cream,TextAnchor.MiddleCenter,true);b.onClick.AddListener(()=>action());return b;
    }
    public static void Back() { SceneManager.LoadScene("Menu"); }
}
