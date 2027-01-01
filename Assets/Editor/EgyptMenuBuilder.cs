#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public static class EgyptMenuBuilder
{
    [MenuItem("Egypt Life/Create Main Menu and Loading Scenes")]
    public static void CreateScenes()
    {
        EnsureFolder("Assets/Scenes");
        CreateMenu();
        CreateLoading();
        AddBuildScene("Assets/Scenes/MainMenu.unity");
        AddBuildScene("Assets/Scenes/Loading.unity");
        AddBuildScene("Assets/Scenes/Prototype_Egypt.unity");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        Debug.Log("Egypt Life: MainMenu and Loading scenes created. Ensure Prototype_Egypt exists before play.");
    }

    private static void CreateMenu()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        SetupCamera(new Color(0.035f, 0.045f, 0.055f));
        var flow = new GameObject("EgyptSceneFlow").AddComponent<EgyptSceneFlow>();
        var canvas = CreateCanvas("MainMenuCanvas");
        Panel(canvas.transform, "CinematicShade", new Color(0.018f, 0.025f, 0.032f, 0.90f), Vector2.zero, new Vector2(1920,1080), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));
        Panel(canvas.transform, "MenuRail", new Color(0.025f, 0.032f, 0.040f, 0.94f), new Vector2(-560,0), new Vector2(800,1080), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));
        Text(canvas.transform, "WorldTag", "EGYPT  •  OPEN WORLD", 18, new Color(0.95f,0.58f,0.22f), new Vector2(0.78f,0.86f), new Vector2(500,45));
        Text(canvas.transform, "WorldPreview", "القاهرة  |  الإسكندرية  |  الصعيد", 25, new Color(0.83f,0.85f,0.87f), new Vector2(0.78f,0.80f), new Vector2(700,55));
        Text(canvas.transform, "Eyebrow", "محاكاة عالم مفتوح", 23, new Color(0.95f,0.58f,0.22f), new Vector2(0.24f,0.78f), new Vector2(560,55));
        Text(canvas.transform, "GameTitle", "EGYPT LIFE", 76, Color.white, new Vector2(0.24f,0.68f), new Vector2(620,120));
        Text(canvas.transform, "Subtitle", "اصنع حياتك. قد سيارتك. اكتشف مصر.", 25, new Color(0.76f,0.79f,0.82f), new Vector2(0.24f,0.58f), new Vector2(620,60));
        Button(canvas.transform, "StartButton", "ابدأ لعبة جديدة", new Vector2(0.24f,0.42f), new Vector2(520,78), new Color(0.88f,0.38f,0.12f), flow.StartNewGame);
        Button(canvas.transform, "ContinueButton", "متابعة", new Vector2(0.24f,0.31f), new Vector2(520,68), new Color(0.10f,0.13f,0.16f), flow.ContinueGame);
        Button(canvas.transform, "SettingsButton", "الإعدادات", new Vector2(0.24f,0.21f), new Vector2(520,64), new Color(0.10f,0.13f,0.16f), flow.OpenSettings);
        var settings = Panel(canvas.transform, "SettingsPanel", new Color(0.035f,0.075f,0.09f,0.98f), new Vector2(0.5f,0.5f), new Vector2(680,430), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));
        Text(settings.transform, "SettingsTitle", "الإعدادات", 42, Color.white, new Vector2(0.5f,0.82f), new Vector2(500,70));
        Text(settings.transform, "QualityHint", "جودة الرسومات من إعدادات الجهاز حالياً", 24, Color.white, new Vector2(0.5f,0.57f), new Vector2(580,60));
        Button(settings.transform, "CloseSettings", "إغلاق", new Vector2(0.5f,0.25f), new Vector2(300,64), new Color(0.67f,0.43f,0.19f), flow.CloseSettings);
        settings.SetActive(false);
        if (!Object.FindObjectOfType<EventSystem>()) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    private static void CreateLoading()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        SetupCamera(new Color(0.025f,0.035f,0.045f));
        var canvas = CreateCanvas("LoadingCanvas");
        Panel(canvas.transform, "Backdrop", new Color(0.025f,0.035f,0.045f,1f), Vector2.zero, new Vector2(1920,1080), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));
        Text(canvas.transform, "LoadingBrand", "EGYPT LIFE  /  OPEN WORLD", 20, new Color(0.95f,0.48f,0.18f), new Vector2(0.5f,0.70f), new Vector2(800,45));
        Text(canvas.transform, "LoadingTitle", "جاري تجهيز عالم مصر", 58, Color.white, new Vector2(0.5f,0.60f), new Vector2(1000,100));
        Text(canvas.transform, "LoadingTip", "استعد لاستكشاف عالمك المصري", 27, new Color(0.75f,0.78f,0.82f), new Vector2(0.5f,0.42f), new Vector2(1100,70)).name = "TipText";
        var sliderGO = new GameObject("ProgressBar", typeof(RectTransform), typeof(Slider), typeof(Image));
        sliderGO.transform.SetParent(canvas.transform, false);
        var rect = sliderGO.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f,0.32f); rect.sizeDelta = new Vector2(760,24);
        var bg = sliderGO.GetComponent<Image>(); bg.color = new Color(1,1,1,0.15f);
        var slider = sliderGO.GetComponent<Slider>(); slider.minValue = 0; slider.maxValue = 1;
        var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(sliderGO.transform, false);
        fill.GetComponent<Image>().color = new Color(0.78f,0.53f,0.25f);
        var fr = fill.GetComponent<RectTransform>(); fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.offsetMin = Vector2.zero; fr.offsetMax = Vector2.zero;
        slider.fillRect = fr; slider.targetGraphic = bg;
        var percent = Text(canvas.transform, "PercentText", "0%", 26, Color.white, new Vector2(0.5f,0.25f), new Vector2(200,50));
        var loader = new GameObject("LoadingController").AddComponent<EgyptLoadingScreen>();
        loader.SetReferences(slider, percent, canvas.transform.Find("TipText").GetComponent<Text>());
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Loading.unity");
    }

    private static void SetupCamera(Color color)
    {
        var cam = Camera.main;
        if (cam) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = color; cam.transform.position = new Vector3(0,0,-10); }
    }
    private static Canvas CreateCanvas(string name)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay;
        var s = go.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920,1080); s.matchWidthOrHeight = 0.5f;
        return c;
    }
    private static GameObject Panel(Transform parent, string name, Color color, Vector2 pos, Vector2 size, Vector2 min, Vector2 max)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>(); r.anchorMin=min; r.anchorMax=max; r.anchoredPosition=pos; r.sizeDelta=size;
        go.GetComponent<Image>().color=color; return go;
    }
    private static Text Text(Transform parent,string name,string value,int size,Color color,Vector2 anchor,Vector2 dimensions)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Text)); go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>(); r.anchorMin=r.anchorMax=anchor; r.anchoredPosition=Vector2.zero; r.sizeDelta=dimensions;
        var t=go.GetComponent<Text>(); t.text=value; t.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize=size; t.color=color; t.alignment=TextAnchor.MiddleCenter; return t;
    }
    private static void Button(Transform parent,string name,string label,Vector2 anchor,Vector2 size,Color color,UnityEngine.Events.UnityAction action)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button)); go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>(); r.anchorMin=r.anchorMax=anchor; r.anchoredPosition=Vector2.zero; r.sizeDelta=size;
        go.GetComponent<Image>().color=color; var b=go.GetComponent<Button>(); b.onClick.AddListener(action);
        var t=Text(go.transform,"Label",label,30,Color.white,new Vector2(0.5f,0.5f),size- new Vector2(20,10)); t.raycastTarget=false;
    }
    private static void EnsureFolder(string path) { if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets","Scenes"); }
    private static void AddBuildScene(string path)
    {
        var list=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!list.Exists(x=>x.path==path)) list.Add(new EditorBuildSettingsScene(path,true));
        EditorBuildSettings.scenes=list.ToArray();
    }
}
#endif