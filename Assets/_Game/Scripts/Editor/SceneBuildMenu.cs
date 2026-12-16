using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TidyMeow.Editor
{
    /// <summary>Menu entries, plus an auto rebuild after compile when scenes are missing or the builders changed.</summary>
    [InitializeOnLoad]
    public static class SceneBuildMenu
    {
        // Bump when a builder changes so generated scenes get rebuilt once.
        private const int BuildVersion = 8;
        private const string VersionKey = "TidyMeow.SceneBuildVersion";

        static SceneBuildMenu()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                bool missing = !System.IO.File.Exists(LoadingSceneBuilder.ScenePath) ||
                               !System.IO.File.Exists(GameplaySceneBuilder.ScenePath);
                if (missing || EditorPrefs.GetInt(VersionKey, 0) < BuildVersion) BuildAll();
            };
        }

        [MenuItem("Tidy Meow/Build All Scenes")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            GameplaySceneBuilder.Build();
            LoadingSceneBuilder.Build();
            AssetDatabase.SaveAssets();
            EditorPrefs.SetInt(VersionKey, BuildVersion);
            Debug.Log("[Tidy Meow] Built Loading + Gameplay scenes. Press Play in Loading.unity.");
        }

        [MenuItem("Tidy Meow/Build Gameplay Scene")]
        public static void BuildGameplay()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) GameplaySceneBuilder.Build();
        }

        [MenuItem("Tidy Meow/Build Loading Scene")]
        public static void BuildLoading()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) LoadingSceneBuilder.Build();
        }
    }
}
