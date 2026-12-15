using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MeoShip.EditorTools
{
    /// <summary>
    /// Makes the Play button always start the game, whatever scene is open,
    /// and opens Main.unity when the editor starts on an empty untitled scene
    /// (what a fresh clone shows, since Unity does not remember the last scene in Git).
    /// </summary>
    [InitializeOnLoad]
    public static class MainSceneOpener
    {
        const string MainScenePath = "Assets/_Game/Scenes/Main.unity";

        static MainSceneOpener()
        {
            var main = AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath);
            if (main == null)
            {
                return; // Scene not built yet: run MeoShip > Build Main Scene first.
            }

            EditorSceneManager.playModeStartScene = main;
            EditorApplication.delayCall += OpenMainIfUntitled;
        }

        static void OpenMainIfUntitled()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            var active = EditorSceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(active.path) && !active.isDirty && EditorSceneManager.sceneCount == 1)
            {
                EditorSceneManager.OpenScene(MainScenePath);
            }
        }

        [MenuItem("MeoShip/Open Main Scene", true)]
        static bool CanOpenMain() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("MeoShip/Open Main Scene")]
        static void OpenMain()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(MainScenePath);
            }
        }
    }
}
