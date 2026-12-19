// -executeMethod Rebuild.MenuSetup.Run
// Creates Assets/Rebuild/Scenes/Menu.unity (one MenuFlow object) and orders the build scenes:
// Menu first (the app's entry), then the dance scene, the original Title scene and the stages.
using System.IO;
using System.Linq;
using Rebuild.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Rebuild
{
    public static class MenuSetup
    {
        public const string MenuPath = "Assets/Rebuild/Scenes/Menu.unity";
        const string DancePath = "Assets/Rebuild/Scenes/DancePrototype.unity";
        const string TitlePath = "Assets/GameData/Dress/UI/Scenes/Title/Title.unity";
        const string ProfilePath = "Assets/GameData/Dress/UI/Scenes/MasterProfile/MasterProfileFirst.unity";

        public static void Run()
        {
            if (!File.Exists(MenuPath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("MenuFlow").AddComponent<MenuFlow>();
                EditorSceneManager.SaveScene(scene, MenuPath);
                Debug.Log($"[MenuSetup] created {MenuPath}");
            }
            var rest = EditorBuildSettings.scenes.Where(s => s.path != MenuPath && s.path != DancePath && s.path != TitlePath && s.path != ProfilePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MenuPath, true), new EditorBuildSettingsScene(DancePath, true), new EditorBuildSettingsScene(TitlePath, true), new EditorBuildSettingsScene(ProfilePath, true) }
                .Concat(rest).ToArray();
            Debug.Log($"[MenuSetup] build scenes: {string.Join(", ", EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path)))}");
        }
    }
}
