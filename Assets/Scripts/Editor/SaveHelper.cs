#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SaveHelper
{
    [MenuItem("Mini Life Simulator/Зберегти сцену")]
    public static void SaveScene()
    {
        EditorSceneManager.SaveOpenScenes();
        UnityEditor.AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Збережено!", "Сцену збережено успішно.", "OK");
    }
}
#endif
