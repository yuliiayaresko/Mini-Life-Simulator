#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Допоміжна структура: слайдер + зображення заповнення
public struct SliderData { public Slider slider; public Image fill; }

public static class SceneSetup
{
    [MenuItem("Mini Life Simulator/Створити сцену")]
    public static void BuildScene()
    {
        string scenePath = "Assets/Mini Life Simulator.unity";

        // ── Створити нову порожню сцену ─────────────────────────────
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ── Освітлення ──────────────────────────────────────────────
        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // ── Підлога ──────────────────────────────────────────────────
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.localScale = new Vector3(3f, 1f, 3f);
        SetColor(floor, new Color(0.8f, 0.75f, 0.65f));

        // ── Стіни ────────────────────────────────────────────────────
        CreateWall("Wall_N", new Vector3(0, 1.5f, 15), new Vector3(30, 3, 0.3f));
        CreateWall("Wall_S", new Vector3(0, 1.5f, -15), new Vector3(30, 3, 0.3f));
        CreateWall("Wall_E", new Vector3(15, 1.5f, 0), new Vector3(0.3f, 3, 30));
        CreateWall("Wall_W", new Vector3(-15, 1.5f, 0), new Vector3(0.3f, 3, 30));

        // ── Гравець ──────────────────────────────────────────────────
        var playerGO = new GameObject("Player");
        playerGO.tag = "Player";
        playerGO.transform.position = new Vector3(0, 1f, 0);

        var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        capsule.name = "PlayerMesh";
        capsule.transform.SetParent(playerGO.transform);
        capsule.transform.localPosition = Vector3.zero;
        capsule.transform.localScale = Vector3.one;
        Object.DestroyImmediate(capsule.GetComponent<CapsuleCollider>());
        SetColor(capsule, new Color(0.3f, 0.5f, 0.9f));

        var cc = playerGO.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.center = new Vector3(0, 0, 0);
        playerGO.AddComponent<PlayerMovement>();

        // ── Камера ───────────────────────────────────────────────────
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        var audioListener = camGO.AddComponent<AudioListener>();
        var camFollow = camGO.AddComponent<CameraFollow>();
        camFollow.target = playerGO.transform;
        camGO.transform.position = new Vector3(0, 3f, -6f);

        // ── GameManager ──────────────────────────────────────────────
        var gm = new GameObject("GameManager");
        gm.AddComponent<NeedsManager>();
        gm.AddComponent<MoneyManager>();
        gm.AddComponent<PauseMenu>();

        // ── Ліжко ────────────────────────────────────────────────────
        var bed = CreateFurniture("Ліжко", new Vector3(-8f, 0.5f, 8f),
            new Vector3(2.5f, 1f, 4f), new Color(0.6f, 0.4f, 0.2f));
        var bedI = bed.AddComponent<Interactable>();
        bedI.objectName = "Ліжко"; bedI.needType = NeedType.Energy; bedI.restoreAmount = 40f;

        // ── Холодильник (платна їжа) ─────────────────────────────────
        var fridge = CreateFurniture("Холодильник", new Vector3(8f, 0.75f, 8f),
            new Vector3(1.5f, 1.5f, 1f), new Color(0.85f, 0.92f, 1f));
        var fridgeI = fridge.AddComponent<FridgeInteractable>();
        fridgeI.foodCost = 15f; fridgeI.hungerRestore = 45f;

        // ── Комп'ютер (меню вибору) ───────────────────────────────────
        var pc = CreateFurniture("Комп'ютер", new Vector3(0f, 0.75f, 10f),
            new Vector3(1.5f, 1.5f, 0.8f), new Color(0.15f, 0.15f, 0.2f));
        // Монітор
        var monitor = CreateFurniture("Монітор", new Vector3(0f, 1.8f, 10.3f),
            new Vector3(1.2f, 0.7f, 0.1f), new Color(0.1f, 0.55f, 0.85f));
        pc.AddComponent<ComputerInteractable>();

        // ── Душ ──────────────────────────────────────────────────────
        var shower = CreateFurniture("Душ", new Vector3(-8f, 0.75f, -8f),
            new Vector3(1.5f, 1.5f, 1.5f), new Color(0.4f, 0.8f, 1f));
        var showerI = shower.AddComponent<Interactable>();
        showerI.objectName = "Душ"; showerI.needType = NeedType.Hygiene; showerI.restoreAmount = 45f;

        // ── UI Canvas ────────────────────────────────────────────────
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // Панель потреб (висота збільшена для 4-х шкал)
        var needsPanel = CreatePanel(canvasGO, "NeedsPanel",
            new Vector2(10, -10), new Vector2(225, 160), new Vector2(0, 1), new Vector2(0, 1));

        var energyData  = CreateNeedSlider(needsPanel, "EnergySlider",  "Енергія", 0, new Color(0.2f, 0.7f, 0.3f));
        var hungerData  = CreateNeedSlider(needsPanel, "HungerSlider",  "Голод",   1, new Color(0.9f, 0.6f, 0.1f));
        var moodData    = CreateNeedSlider(needsPanel, "MoodSlider",    "Настрій", 2, new Color(0.3f, 0.5f, 0.9f));
        var hygieneData = CreateNeedSlider(needsPanel, "HygieneSlider", "Гігієна", 3, new Color(0.1f, 0.75f, 0.9f));

        // Таймер (вгорі справа)
        var timerGO = new GameObject("TimerText");
        timerGO.transform.SetParent(canvasGO.transform, false);
        var timerTmp = timerGO.AddComponent<TextMeshProUGUI>();
        timerTmp.text = "Час: 00:00";
        timerTmp.fontSize = 18;
        timerTmp.alignment = TextAlignmentOptions.Right;
        timerTmp.color = Color.white;
        var timerRT = timerGO.GetComponent<RectTransform>();
        timerRT.anchorMin = new Vector2(1, 1); timerRT.anchorMax = new Vector2(1, 1);
        timerRT.pivot = new Vector2(1, 1);
        timerRT.anchoredPosition = new Vector2(-10, -10);
        timerRT.sizeDelta = new Vector2(160, 30);

        // Гроші (вгорі справа під таймером)
        var moneyGO = new GameObject("MoneyText");
        moneyGO.transform.SetParent(canvasGO.transform, false);
        var moneyTmp = moneyGO.AddComponent<TextMeshProUGUI>();
        moneyTmp.text = "Гроші: 0 грн";
        moneyTmp.fontSize = 20;
        moneyTmp.fontStyle = TMPro.FontStyles.Bold;
        moneyTmp.alignment = TextAlignmentOptions.Right;
        moneyTmp.color = new Color(1f, 0.9f, 0.2f);
        var moneyRT = moneyGO.GetComponent<RectTransform>();
        moneyRT.anchorMin = new Vector2(1, 1); moneyRT.anchorMax = new Vector2(1, 1);
        moneyRT.pivot = new Vector2(1, 1);
        moneyRT.anchoredPosition = new Vector2(-10, -42);
        moneyRT.sizeDelta = new Vector2(160, 32);

        // Game Over панель (більша для тексту + кнопки)
        var goPanel = CreatePanel(canvasGO, "GameOverPanel",
            new Vector2(0, 0), new Vector2(420, 240), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        goPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.88f);
        goPanel.SetActive(false);

        var goTextGO = new GameObject("GameOverText");
        goTextGO.transform.SetParent(goPanel.transform, false);
        var goText = goTextGO.AddComponent<TextMeshProUGUI>();
        goText.text = "Гра завершена!";
        goText.fontSize = 22;
        goText.alignment = TextAlignmentOptions.Center;
        goText.color = Color.white;
        var goRT = goTextGO.GetComponent<RectTransform>();
        goRT.anchorMin = new Vector2(0, 0.35f); goRT.anchorMax = Vector2.one;
        goRT.offsetMin = new Vector2(10, 0); goRT.offsetMax = new Vector2(-10, -10);

        // Кнопка Restart
        var btnGO = new GameObject("RestartButton");
        btnGO.transform.SetParent(goPanel.transform, false);
        var btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.6f, 0.2f);
        var btn = btnGO.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        var btnRT = btnGO.GetComponent<RectTransform>();
        btnRT.anchorMin = new Vector2(0.2f, 0.05f); btnRT.anchorMax = new Vector2(0.8f, 0.32f);
        btnRT.offsetMin = Vector2.zero; btnRT.offsetMax = Vector2.zero;

        var btnTextGO = new GameObject("Text");
        btnTextGO.transform.SetParent(btnGO.transform, false);
        var btnTmp = btnTextGO.AddComponent<TextMeshProUGUI>();
        btnTmp.text = "Грати знову";
        btnTmp.fontSize = 20;
        btnTmp.alignment = TextAlignmentOptions.Center;
        btnTmp.color = Color.white;
        var btnTxtRT = btnTextGO.GetComponent<RectTransform>();
        btnTxtRT.anchorMin = Vector2.zero; btnTxtRT.anchorMax = Vector2.one;
        btnTxtRT.offsetMin = Vector2.zero; btnTxtRT.offsetMax = Vector2.zero;

        // UIManager
        var uiManager = gm.AddComponent<UIManager>();
        uiManager.energySlider  = energyData.slider;
        uiManager.hungerSlider  = hungerData.slider;
        uiManager.moodSlider    = moodData.slider;
        uiManager.hygieneSlider = hygieneData.slider;
        uiManager.energyFill    = energyData.fill;
        uiManager.hungerFill    = hungerData.fill;
        uiManager.moodFill      = moodData.fill;
        uiManager.hygieneFill   = hygieneData.fill;
        uiManager.timerText     = timerTmp;
        uiManager.moneyText     = moneyTmp;
        uiManager.gameOverPanel = goPanel;
        uiManager.gameOverText  = goText;
        uiManager.restartButton = btn;

        // NeedsManager → onGameOver
        var nm = gm.GetComponent<NeedsManager>();
        if (nm.onGameOver == null) nm.onGameOver = new UnityEngine.Events.UnityEvent();

        // EventSystem
        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // ── Зберегти сцену автоматично ──────────────────────────────
        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.Refresh();

        // ── Додати в Build Settings ──────────────────────────────────
        var buildScenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene(scenePath, true),
        };
        EditorBuildSettings.scenes = buildScenes;

        Debug.Log("✅ Mini Life Simulator — сцену створено успішно!");
        EditorUtility.DisplayDialog("Готово!",
            "Сцену створено і збережено автоматично!\n\n" +
            "• Холодильник (білий) — їжа за 15 грн\n" +
            "• Комп'ютер — меню: Настрій / Робота (+25 грн)\n" +
            "• Лічильник грошей (вгорі справа, жовтий)\n\n" +
            "Build Settings оновлено автоматично!\n" +
            "Відкрий Assets/Scenes/MainMenu.unity і натисни Play!", "OK");
    }

    // ── Helpers ────────────────────────────────────────────────────────

    static void CreateWall(string name, Vector3 pos, Vector3 scale)
    {
        var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.name = name;
        w.transform.position = pos;
        w.transform.localScale = scale;
        SetColor(w, new Color(0.9f, 0.88f, 0.85f));
    }

    static GameObject CreateFurniture(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        SetColor(go, color);
        return go;
    }

    static void SetColor(GameObject go, Color color)
    {
        var rend = go.GetComponent<Renderer>();
        if (rend == null) return;
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var mat = new Material(shader);
        mat.color = color;
        rend.sharedMaterial = mat;
    }

    static GameObject CreatePanel(GameObject parent, string name,
        Vector2 anchoredPos, Vector2 size, Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.5f);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        return go;
    }

    static GameObject CreateMenuButton(GameObject parent, string name, string label,
        Vector2 pos, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var img = go.AddComponent<Image>(); img.color = color;
        go.AddComponent<Button>().targetGraphic = img;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.pivot = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(320, 52);

        var tGO = new GameObject("Text"); tGO.transform.SetParent(go.transform, false);
        var tmp = tGO.AddComponent<TextMeshProUGUI>();
        tmp.text = label; tmp.fontSize = 18; tmp.fontStyle = TMPro.FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white;
        var tRT = tGO.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero; tRT.anchorMax = Vector2.one;
        tRT.offsetMin = Vector2.zero; tRT.offsetMax = Vector2.zero;
        return go;
    }

    static SliderData CreateNeedSlider(GameObject parent, string name, string label,
        int index, Color fillColor)
    {
        float yOffset = -10f - index * 37f;

        var labelGO = new GameObject(name + "_Label");
        labelGO.transform.SetParent(parent.transform, false);
        var lrt = labelGO.AddComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0, 1); lrt.anchorMax = new Vector2(0, 1);
        lrt.pivot = new Vector2(0, 1);
        lrt.anchoredPosition = new Vector2(8f, yOffset);
        lrt.sizeDelta = new Vector2(72f, 25f);
        var lt = labelGO.AddComponent<TextMeshProUGUI>();
        lt.text = label + ":";
        lt.fontSize = 12;
        lt.color = Color.white;

        var sliderGO = new GameObject(name);
        sliderGO.transform.SetParent(parent.transform, false);
        var srt = sliderGO.AddComponent<RectTransform>();
        srt.anchorMin = new Vector2(0, 1); srt.anchorMax = new Vector2(0, 1);
        srt.pivot = new Vector2(0, 1);
        srt.anchoredPosition = new Vector2(82f, yOffset + 2f);
        srt.sizeDelta = new Vector2(132f, 20f);

        var slider = sliderGO.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        // Background
        var bg = new GameObject("Background");
        bg.transform.SetParent(sliderGO.transform, false);
        var bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.25f, 0.25f, 0.25f);
        var bgRT = bg.GetComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero; bgRT.anchorMax = Vector2.one;
        bgRT.offsetMin = Vector2.zero; bgRT.offsetMax = Vector2.zero;
        slider.targetGraphic = bgImg;

        // Fill Area
        var fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderGO.transform, false);
        var faRT = fillArea.AddComponent<RectTransform>();
        faRT.anchorMin = Vector2.zero; faRT.anchorMax = Vector2.one;
        faRT.offsetMin = Vector2.zero; faRT.offsetMax = Vector2.zero;

        var fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        var fillImg = fill.AddComponent<Image>();
        fillImg.color = fillColor;
        var fillRT = fill.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero; fillRT.anchorMax = Vector2.one;
        fillRT.offsetMin = Vector2.zero; fillRT.offsetMax = Vector2.zero;

        slider.fillRect = fillRT;

        return new SliderData { slider = slider, fill = fillImg };
    }
}
#endif
