#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class MainMenuSceneSetup
{
    [MenuItem("Mini Life Simulator/Створити головне меню")]
    public static void CreateMainMenu()
    {
        string menuPath = "Assets/Scenes/MainMenu.unity";
        string gamePath = "Assets/Mini Life Simulator.unity";

        // Single режим — замінює поточну сцену без проблем зі збереженням
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.08f, 0.15f);
        camGO.AddComponent<AudioListener>();

        var ctrl = new GameObject("MenuController");
        ctrl.AddComponent<MainMenuController>();

        EditorSceneManager.SaveScene(scene, menuPath);
        AssetDatabase.Refresh();

        // Додати в Build Settings
        var buildScenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(menuPath, true),
            new EditorBuildSettingsScene(gamePath, true),
        };
        EditorBuildSettings.scenes = buildScenes;

        EditorUtility.DisplayDialog("Готово!",
            "Головне меню створено!\n\n" +
            "Тепер:\n" +
            "1. Натисни Mini Life Simulator -> Створити сцену\n" +
            "   (це відновить ігрову сцену)\n" +
            "2. Ctrl+S — зберегти\n" +
            "3. Відкрий Assets/Scenes/MainMenu.unity\n" +
            "4. Play — запустить головне меню!\n\n" +
            "З меню кнопка 'Грати' переходить у гру.\n" +
            "ESC в грі — пауза з виходом у меню.", "OK");
    }
}
#endif
