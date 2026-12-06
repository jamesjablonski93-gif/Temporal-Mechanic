using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public class StartSceneLoader
{
    static StartSceneLoader()
    {
        // Replace with the exact path to your Start Menu scene
        SceneAsset startScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/TitleCard.unity");
        EditorSceneManager.playModeStartScene = startScene;
    }
}