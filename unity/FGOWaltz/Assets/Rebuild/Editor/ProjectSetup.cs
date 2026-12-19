// One-off project settings that must match the original game (read from export_full/ProjectSettings).
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public static class ProjectSetup
    {
        // -executeMethod Rebuild.ProjectSetup.Apply
        public static void Apply()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear; // the original used Linear
            AssetDatabase.SaveAssets();
            Debug.Log($"[ProjectSetup] colorSpace={PlayerSettings.colorSpace}");
        }
    }
}
