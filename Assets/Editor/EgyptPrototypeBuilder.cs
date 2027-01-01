#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class EgyptPrototypeBuilder
{
    [MenuItem("Egypt Life/Create Egypt Prototype Scene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.62f, 0.65f, 0.68f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.72f, 0.68f, 0.58f);
        RenderSettings.fogDensity = 0.0025f;

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Egypt_Test_Ground";
        ground.transform.localScale = new Vector3(12f, 1f, 12f);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.72f, 0.62f, 0.43f));

        CreateRoad(new Vector3(0f, 0.02f, 0f), new Vector3(10f, 0.1f, 120f));
        // Generate a more detailed Egyptian street blockout at runtime.

        GameObject car = GameObject.CreatePrimitive(PrimitiveType.Cube);
        car.name = "PlayerCar_Prototype";
        car.transform.position = new Vector3(0f, 1.1f, -18f);
        car.transform.localScale = new Vector3(1.9f, 1.1f, 4.1f);
        car.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.08f, 0.22f, 0.34f));
        car.AddComponent<Rigidbody>();
        car.AddComponent<VehicleController>();

        var inputObject = new GameObject("MobileInput");
        var mobileInput = inputObject.AddComponent<MobileInput>();

        var camera = Camera.main;
        if (camera)
        {
            camera.transform.position = new Vector3(0f, 5f, -26f);
            var follow = camera.gameObject.AddComponent<CameraFollow>();
            follow.SetTarget(car.transform);
        }

        var manager = new GameObject("GameManager");
        manager.AddComponent<QualityBootstrap>();
        manager.AddComponent<EgyptStreetGenerator>();
        var atmosphere = manager.AddComponent<EgyptWorldAtmosphere>();
        atmosphere.sun = Object.FindObjectOfType<Light>();

        var canvasObject = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        if (!Object.FindObjectOfType<EventSystem>())
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var speed = CreateText(canvasObject.transform, "SpeedText", "000 km/h", new Vector2(0.82f, 0.12f), new Vector2(260, 70), 32);
        var speedUI = speed.gameObject.AddComponent<SpeedometerUI>();
        speedUI.SetPrivateField("vehicle", car.GetComponent<VehicleController>());
        speedUI.SetPrivateField("speedText", speed);

        CreateHoldButton(canvasObject.transform, "▲", new Vector2(0.88f, 0.78f), HoldDriveButton.InputKind.Forward, mobileInput);
        CreateHoldButton(canvasObject.transform, "▼", new Vector2(0.88f, 0.60f), HoldDriveButton.InputKind.Reverse, mobileInput);
        CreateSteeringWheel(canvasObject.transform, mobileInput);
        CreateHoldButton(canvasObject.transform, "BRAKE", new Vector2(0.75f, 0.18f), HoldDriveButton.InputKind.Brake, mobileInput);

        CreateSteeringModeButton(canvasObject.transform, "أزرار", new Vector2(0.12f, 0.48f), 0, mobileInput);
        CreateSteeringModeButton(canvasObject.transform, "تحريك الهاتف", new Vector2(0.28f, 0.48f), 1, mobileInput);
        CreateSteeringModeButton(canvasObject.transform, "معايرة الميل", new Vector2(0.12f, 0.38f), 2, mobileInput);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Prototype_Egypt.unity");
        Debug.Log("Egypt prototype scene created at Assets/Scenes/Prototype_Egypt.unity");
    }

    private static void CreateRoad(Vector3 position, Vector3 scale)
    {
        var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Asphalt_Road_Prototype";
        road.transform.position = position;
        road.transform.localScale = scale;
        road.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.16f, 0.17f, 0.18f));
        for (int z = -50; z <= 50; z += 12)
        {
            var mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mark.name = "Road_Marking";
            mark.transform.position = new Vector3(0f, 0.09f, z);
            mark.transform.localScale = new Vector3(0.16f, 0.02f, 5f);
            mark.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.92f, 0.88f, 0.68f));
            Object.DestroyImmediate(mark.GetComponent<Collider>());
        }
    }

    private static Material MakeMaterial(Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        return material;
    }

    private static Text CreateText(Transform parent, string name, string value, Vector2 anchor, Vector2 size, int fontSize)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        var text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        return text;
    }



    private static void CreateSteeringWheel(Transform parent, MobileInput input)
    {
        var wheel = new GameObject("Touch_Steering_Wheel", typeof(RectTransform), typeof(Image), typeof(SteeringWheelControl));
        wheel.transform.SetParent(parent, false);
        var rect = wheel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.15f, 0.25f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(230f, 230f);
        var image = wheel.GetComponent<Image>();
        image.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Simple;
        image.color = new Color(0.025f, 0.035f, 0.045f, 0.88f);

        var hub = new GameObject("Wheel_Hub", typeof(RectTransform), typeof(Image));
        hub.transform.SetParent(wheel.transform, false);
        var hubRect = hub.GetComponent<RectTransform>();
        hubRect.anchorMin = hubRect.anchorMax = new Vector2(0.5f, 0.5f);
        hubRect.anchoredPosition = Vector2.zero;
        hubRect.sizeDelta = new Vector2(72f, 72f);
        hub.GetComponent<Image>().sprite = image.sprite;
        hub.GetComponent<Image>().color = new Color(0.75f, 0.34f, 0.08f, 1f);
        var control = wheel.GetComponent<SteeringWheelControl>();
        control.Bind(input, rect);
    }

    private static void CreateSteeringModeButton(Transform parent, string label, Vector2 anchor, int mode, MobileInput input)
    {
        var go = new GameObject("SteeringMode_" + mode, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(190, 58);
        go.GetComponent<Image>().color = new Color(0.05f, 0.12f, 0.18f, 0.82f);
        var button = go.GetComponent<Button>();
        if (mode == 2) button.onClick.AddListener(input.RecalibrateTilt);
        else button.onClick.AddListener(() => input.SetSteeringMode(mode));
        var text = CreateText(go.transform, "Label", label, new Vector2(0.5f, 0.5f), new Vector2(180, 52), 18);
        text.raycastTarget = false;
    }

    private static void CreateHoldButton(Transform parent, string label, Vector2 anchor, HoldDriveButton.InputKind kind, MobileInput input)
    {
        var go = new GameObject("Touch_" + kind, typeof(RectTransform), typeof(Image), typeof(Button), typeof(HoldDriveButton));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(120, 100);
        go.GetComponent<Image>().color = new Color(0.04f, 0.10f, 0.16f, 0.72f);
        go.GetComponent<HoldDriveButton>().Bind(input, kind);
        var text = CreateText(go.transform, "Label", label, new Vector2(0.5f, 0.5f), new Vector2(110, 90), 24);
        text.raycastTarget = false;
    }
}

public static class EgyptPrototypeReflection
{
    public static void SetPrivateField<T>(this Component component, string field, T value)
    {
        var info = component.GetType().GetField(field, System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic);
        if (info != null) info.SetValue(component, value);
    }
}
#endif