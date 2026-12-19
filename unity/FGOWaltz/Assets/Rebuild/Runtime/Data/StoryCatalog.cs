// Story assets, kept out of ContentCatalog and split in three Resources assets (Story_Screen,
// Story_Chapters, Story_Texts) so each loads only when needed.
using System;
using UnityEngine;

namespace Rebuild.Data
{
    public class StoryCatalog : ScriptableObject
    {
        public GameObject scenarioPrefab;         // GameObject/LoadingWithScenario.prefab
        public TextAsset[] scenarios;             // Dress/Drama/NNN_scenario.txt
        public Sprite[] scenarioBackgrounds;      // Dress/Drama/BG/*.asset
        public GameObject[] chapters;             // Dress/Drama/Chapter/*/(Start|End)ChapterN.prefab

        public GameObject selectGenderPrefab, nameEntryPrefab, birthdayEntryPrefab; // Dress/Scenes/MasterProfile/*.prefab

        // Story_Tutorial: Scenes/Tutorial/TutorialPageView.prefab, TutorialScreenMask.prefab, TutorialSetting.asset contents, Texture/Step*.asset
        public GameObject tutorialPagePrefab;
        public GameObject tutorialMaskPrefab;
        public int[] tutorialSteps;
        public string[] tutorialTexts;
        public int[] tutorialAlign;
        public bool[] tutorialTouchIcon;
        public Sprite[] tutorialImages;

        static StoryCatalog screen, chapterSet, texts, profile, tutorial;
        static StoryCatalog Get(ref StoryCatalog c, string name)
        {
            if (c == null)
            {
                c = Resources.Load<StoryCatalog>(name);
                Debug.Log($"[Story] loaded {name}: {(c ? "ok" : "missing")}");
            }
            return c;
        }

        public static GameObject SelectGenderPrefab => Get(ref profile, "Story_Profile")?.selectGenderPrefab;
        public static GameObject NameEntryPrefab => Get(ref profile, "Story_Profile")?.nameEntryPrefab;
        public static GameObject BirthdayEntryPrefab => Get(ref profile, "Story_Profile")?.birthdayEntryPrefab;
        public static GameObject TutorialPagePrefab => Get(ref tutorial, "Story_Tutorial")?.tutorialPagePrefab;
        public static GameObject TutorialMaskPrefab => Get(ref tutorial, "Story_Tutorial")?.tutorialMaskPrefab;
        public static Sprite GetTutorialImage(string step) { var c = Get(ref tutorial, "Story_Tutorial"); return c ? Array.Find(c.tutorialImages, a => a && a.name == step) : null; }
        public static string GetTutorialText(int step, out int align)
        {
            align = 258; // TextAlignmentOptions.TopLeft
            var c = Get(ref tutorial, "Story_Tutorial");
            int i = c ? Array.IndexOf(c.tutorialSteps, step) : -1;
            if (i < 0) return "";
            align = c.tutorialAlign[i];
            return c.tutorialTexts[i].Replace("\r", "");
        }
        public static bool GetTutorialTouchIcon(int step)
        {
            var c = Get(ref tutorial, "Story_Tutorial");
            int i = c ? Array.IndexOf(c.tutorialSteps, step) : -1;
            return i >= 0 && c.tutorialTouchIcon[i];
        }
        public static GameObject ScenarioPrefab => Get(ref screen, "Story_Screen")?.scenarioPrefab;
        public static TextAsset GetScenario(int id) { var c = Get(ref texts, "Story_Texts"); return c ? Array.Find(c.scenarios, a => a && a.name == $"{id:000}_scenario") : null; }
        public static Sprite GetBackground(string name) { var c = Get(ref texts, "Story_Texts"); return c ? Array.Find(c.scenarioBackgrounds, a => a && a.name == name) : null; }
        public static GameObject GetChapter(string name) { var c = Get(ref chapterSet, "Story_Chapters"); return c ? Array.Find(c.chapters, a => a && a.name == name) : null; }
    }
}
