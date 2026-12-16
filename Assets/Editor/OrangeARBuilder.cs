using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.ARSubsystems;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SpatialTracking;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Management;
using Unity.XR.CoreUtils;

public static class OrangeARBuilder {
    const string Dir="Assets/Generated";
    const string SettingsPath="Assets/XR/Orange XR Settings.asset";
    static Material orange,amber,planeMat,faceMat;
    static GameObject cube,sphere,faceDot,planePrefab,facePrefab;
    static XRReferenceImageLibrary library;
    static string[] Paths => new[]{Dir+"/Menu.unity"}.Concat(Enumerable.Range(2,7).Select(i=>Dir+"/PR"+i+".unity")).ToArray();
    [MenuItem("Orange AR/1. Generate project")]
    public static void Generate(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play mode first.");
        Directory.CreateDirectory(Dir);Directory.CreateDirectory("Assets/XR");AssetDatabase.Refresh();
        Configure();
        orange=MakeMaterial("Orange",new Color32(255,116,29,255),false);amber=MakeMaterial("Amber",new Color32(255,190,67,255),false);
        planeMat=MakeMaterial("Surface",new Color(1f,.42f,.08f,.32f),true);faceMat=MakeMaterial("Face mesh",new Color(1f,.39f,.08f,.38f),true);
        cube=Primitive("A",PrimitiveType.Cube,.14f,orange,true);sphere=Primitive("B",PrimitiveType.Sphere,.16f,amber,true);faceDot=Primitive("Face dot",PrimitiveType.Sphere,.027f,amber,false);
        planePrefab=MakePlane();facePrefab=MakeFace();library=MakeLibrary();
        MakeMenu();for(int i=2;i<=8;i++)MakeMode(i);
        EditorBuildSettings.scenes=Paths.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(Paths[0]);
        Debug.Log("Orange AR: 8 modes generated. Use Orange AR > Build APK.");
    }
    static void Configure(){
        PlayerSettings.companyName="Orange Lab";PlayerSettings.productName="Orange AR";PlayerSettings.bundleVersion="1.0.0";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.orangelab.arpractice");
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.bundleVersionCode=1;PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
        PlayerSettings.colorSpace=ColorSpace.Linear;EditorUserBuildSettings.buildAppBundle=false;
        PlayerSettings.Android.useCustomKeystore=false;
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Markers/Icon.png");if(icon){var sizes=PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Android);if(sizes.Length>0)PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android,sizes.Select(_=>icon).ToArray());}
        var settings=XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
        if(settings==null){
            XRGeneralSettingsPerBuildTarget container; if(!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey,out container))container=AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(SettingsPath);
            if(!container){container=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();AssetDatabase.CreateAsset(container,SettingsPath);}
            settings=ScriptableObject.CreateInstance<XRGeneralSettings>();settings.name="Android XR General Settings";AssetDatabase.AddObjectToAsset(settings,container);
            container.SetSettingsForBuildTarget(BuildTargetGroup.Android,settings);EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey,container,true);EditorUtility.SetDirty(container);
        }
        if(!settings.Manager){var manager=ScriptableObject.CreateInstance<XRManagerSettings>();manager.name="Android XR Manager";AssetDatabase.AddObjectToAsset(manager,settings);settings.Manager=manager;}
        var serialized = new SerializedObject(settings); var init = serialized.FindProperty("m_InitManagerOnStart"); if(init!=null){init.boolValue=true;serialized.ApplyModifiedPropertiesWithoutUndo();}
        if(!settings.Manager.activeLoaders.Any(l=>l&&l.GetType().FullName=="UnityEngine.XR.ARCore.ARCoreLoader")){
            if(!XRPackageMetadataStore.AssignLoader(settings.Manager,"UnityEngine.XR.ARCore.ARCoreLoader",BuildTargetGroup.Android))throw new InvalidOperationException("ARCore loader assignment failed. Enable it in Project Settings > XR Plug-in Management > Android.");
        }
        EditorUtility.SetDirty(settings.Manager);EditorUtility.SetDirty(settings);AssetDatabase.SaveAssets();
    }
    static Material MakeMaterial(string name,Color color,bool transparent){
        string path=Dir+"/"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(mat,path);}mat.color=color;mat.SetFloat("_Glossiness",.25f);mat.SetFloat("_Metallic",.08f);
        if(transparent){mat.SetFloat("_Mode",3);mat.SetOverrideTag("RenderType","Transparent");mat.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);mat.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);mat.SetInt("_ZWrite",0);mat.DisableKeyword("_ALPHATEST_ON");mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");mat.EnableKeyword("_ALPHABLEND_ON");mat.renderQueue=(int)RenderQueue.Transparent;}
        EditorUtility.SetDirty(mat);return mat;
    }
    static GameObject SavePrefab(GameObject g,string name){var p=PrefabUtility.SaveAsPrefabAsset(g,Dir+"/"+name+".prefab");UnityEngine.Object.DestroyImmediate(g);return p;}
    static GameObject Primitive(string name,PrimitiveType type,float scale,Material mat,bool lift){var root=new GameObject(name);var g=GameObject.CreatePrimitive(type);g.name="Mesh";g.transform.SetParent(root.transform,false);g.transform.localScale=Vector3.one*scale;g.transform.localPosition=lift?Vector3.up*scale*.5f:Vector3.zero;g.GetComponent<Renderer>().sharedMaterial=mat;var c=g.GetComponent<Collider>();if(c)UnityEngine.Object.DestroyImmediate(c);return SavePrefab(root,name);}
    static GameObject MakePlane(){var g=new GameObject("AR Default Plane");g.AddComponent<ARPlane>();g.AddComponent<MeshFilter>();g.AddComponent<MeshRenderer>().sharedMaterial=planeMat;g.AddComponent<ARPlaneMeshVisualizer>();return SavePrefab(g,"Plane");}
    static GameObject MakeFace(){var g=new GameObject("AR Default Face");g.AddComponent<ARFace>();g.AddComponent<MeshFilter>();g.AddComponent<MeshRenderer>().sharedMaterial=faceMat;g.AddComponent<ARFaceMeshVisualizer>();return SavePrefab(g,"Face");}
    static XRReferenceImageLibrary MakeLibrary(){string path=Dir+"/ReferenceImages.asset";var lib=AssetDatabase.LoadAssetAtPath<XRReferenceImageLibrary>(path);if(!lib){lib=ScriptableObject.CreateInstance<XRReferenceImageLibrary>();AssetDatabase.CreateAsset(lib,path);for(int i=0;i<2;i++){var name=i==0?"A":"B";var t=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Markers/"+name+".png");lib.Add();lib.SetTexture(i,t,false);lib.SetName(i,name);lib.SetSpecifySize(i,true);lib.SetSize(i,new Vector2(.12f,.12f));}EditorUtility.SetDirty(lib);}return lib;}
    static void MakeMenu(){var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var menu=new GameObject("Orange AR menu").AddComponent<OrangeMenu>();menu.markerA=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Markers/A.png");menu.markerB=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Markers/B.png");EditorSceneManager.SaveScene(s,Paths[0]);}
    static void MakeMode(int mode){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);bool front=mode>=7;
        var sessionGO=new GameObject("AR Session");var session=sessionGO.AddComponent<ARSession>();session.attemptUpdate=true;sessionGO.AddComponent<ARInputManager>();
        var origin=new GameObject("XR Origin");var xr=origin.AddComponent<XROrigin>();var offset=new GameObject("Camera Offset");offset.transform.SetParent(origin.transform,false);xr.CameraFloorOffsetObject=offset;
        var cg=new GameObject("AR Camera");cg.transform.SetParent(offset.transform,false);cg.tag="MainCamera";var camera=cg.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.nearClipPlane=.05f;camera.farClipPlane=50;xr.Camera=camera;
        var cm=cg.AddComponent<ARCameraManager>();cm.requestedFacingDirection=front?CameraFacingDirection.User:CameraFacingDirection.World;cg.AddComponent<ARCameraBackground>();
        var pose=cg.AddComponent<TrackedPoseDriver>();pose.SetPoseSource(TrackedPoseDriver.DeviceType.GenericXRDevice,TrackedPoseDriver.TrackedPose.ColorCamera);
        var light=new GameObject("Directional Light");light.transform.rotation=Quaternion.Euler(40,-35,0);var l=light.AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.1f;RenderSettings.ambientLight=new Color(.65f,.65f,.65f);
        var controller=new GameObject("PR "+mode+" controller").AddComponent<OrangeARMode>();controller.mode=mode;controller.arCamera=camera;controller.session=session;controller.cube=cube;controller.sphere=sphere;controller.faceObject=faceDot;
        if(mode==4||mode==6){controller.planes=origin.AddComponent<ARPlaneManager>();controller.planes.planePrefab=planePrefab;controller.planes.requestedDetectionMode=PlaneDetectionMode.Horizontal|PlaneDetectionMode.Vertical;controller.raycasts=origin.AddComponent<ARRaycastManager>();}
        if(mode==3||mode==5){controller.images=origin.AddComponent<ARTrackedImageManager>();controller.images.referenceLibrary=library;controller.images.requestedMaxNumberOfMovingImages=2;}
        if(front){controller.faces=origin.AddComponent<ARFaceManager>();controller.faces.facePrefab=facePrefab;controller.faces.requestedMaximumFaceCount=1;}
        EditorSceneManager.SaveScene(scene,Dir+"/PR"+mode+".unity");
    }
    [MenuItem("Orange AR/2. Build APK")]
    public static void Build(){
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)throw new BuildFailedException("Switch to Android (File > Build Settings > Android > Switch Platform), then run Build APK again.");
        Generate();Directory.CreateDirectory("Builds");string outPath=Path.GetFullPath("Builds/OrangeAR-Honor200.apk");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=Paths,locationPathName=outPath,target=BuildTarget.Android,options=BuildOptions.None});
        if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("APK build failed. See Unity Console / build.log.");Debug.Log("APK: "+outPath);
    }
}
