// Asset references the original loads by address (Addressables / asset bundles), collected once by
// Rebuild.ContentCatalogBuilder into Resources/ContentCatalog so player builds include them.
using System;
using Dress.Map;
using Dress.Scenes.Dance;
using UnityEngine;

namespace Rebuild.Data
{
    public class ContentCatalog : ScriptableObject
    {
        [Serializable]
        public class Song
        {
            public int songId;
            public AudioClip clip;                 // SgNNN_1
            public DanceAnimSetting anim;          // Mash (Ch001) and the default
            public DanceAnimSetting animAltria;    // Ch002 variant, if any
            public TextAsset[] charts;             // index = Difficulty (1 NORMAL, 2 HARD)
            public AudioClip[] versions;           // Sg###_2, Sg###_3 (Exhibition song settings), if imported
        }

        [Serializable]
        public class Map
        {
            public string mapId;                   // "Bnd01_1"
            public string scene;                   // "Bnd011"
            public MapSetting setting;
            public MapSetting standSetting;        // MapSetting_Stand (Home), if any
        }

        [Serializable]
        public class Dress
        {
            public string id;                      // "Ch001_1005"
            public GameObject prefab;
            public Sprite icon;                    // the soft-edged portrait (quest banners)
            public Sprite ingameIcon;              // the diamond icon (IngameDressIcons: Trick arrows)
            public Sprite bannerIcon;              // the cut-corner portrait on its background (DressIcons: CostumeBanner)
        }

        public Song[] songs;
        public Map[] maps;
        public Dress[] dresses;
        public DanceGlobalSetting globalSetting;
        public Sprite ringSprite, orbSprite;
        public Material ringMaterial, orbMaterial;
        public GameObject resultPrefab;           // Scenes/Dance/Result.prefab
        public GameObject dressChangeStartFx, dressChangeEndFx; // DanceDressCharaChanger start/end effects (Ef1005/Ef1006)
        // DancePhasePlayNormal's note art: hit particles (GetNotePoolKey order: screen×9 + NoteType×3 + judge;
        // NoteType NOMAL/TENSION_UP/PERFECT_UP = plain/B/R), the PERFECT/GREAT text effects, and the
        // note sprites used while a Tension (B) or Perfect (R) skill is active.
        public GameObject[] hitEffects;
        // DancePhasePlayDressSkill: the Master Skill settings by level (1..3), its notes' sprites and hit
        // effect, the Master models (DanceHelper.GetMasterPrefabPath: male Ch003_0001, female Ch004_0001)
        public global::Dress.DressSkill.DressSkillSetting[] dressSkills;
        public Sprite ringSpriteSkill, orbSpriteSkill;
        public GameObject skillHitEffect, skillHitScreenEffect, skillComboText;
        /// Dance.unity's HUD parts as prefabs (ContentCatalogBuilder.DanceUiParts order): PointUI,
        /// DanceTrickSkillInfoUI, DressSkillButton, PasvSkillTelop, DressSkillTelop, TensionLevelUpTelop,
        /// Pause Button, PauseBg.
        public GameObject[] danceUiParts;
        public GameObject DanceUi(string name) { if (danceUiParts != null) foreach (var p in danceUiParts) if (p && p.name.Replace(" ", "") == name.Replace(" ", "")) return p; return null; }
        public GameObject[] dressSkillEffects; // Ef1007..Ef1009 (Dance/Effects/... AddressableName)
        public GameObject[] danceEffects;      // every Dress/Dance/Effects prefab, by AddressableName (DanceEffect)
        public global::Dress.PasvSkill.PasvSkillTrickEffectSetting trickEffectSetting; // the Trick's finger effects by level
        /// "Dance/Effects/Ef1010_dance_stepspark001" -> its prefab.
        public GameObject DanceEffect(string addressable)
        {
            if (string.IsNullOrEmpty(addressable) || danceEffects == null) return null;
            string n = addressable.Substring(addressable.LastIndexOf('/') + 1);
            return Array.Find(danceEffects, e => e && e.name == n);
        }
        // DancePhasePlayTensionUpScene.effectTable (Lv1..Lv4, the *_0 assets Dance.unity references)
        public global::Dress.Scenes.Dance.DanceTensionUpSceneEffectSetting[] tensionUpEffects;
        public GameObject scoreEffectPerfect, scoreEffectGreat;
        public GameObject touchEffect; // GestureEffect.touchEffectPrefab (EP_MouseFXTest_001_01_it)
        public Sprite ringSpriteTension, orbSpriteTension, ringSpritePerfect, orbSpritePerfect;
        public GameObject resultWatchPrefab;      // Scenes/Dance/ResultWatch.prefab (Exhibition Watch mode)

        [Header("Menus")]
        public GameObject menuBarPrefab;          // GameObject/HomeMenuBar.prefab
        public Sprite[] exButtonSprites;          // HomeMenuBar/Release2/btn_menu_B01, B02: the Exhibition button once open, and dark
        public GameObject exButtonEffect;         // HomeMenuBar/Ef_Buttons: its shine, the first time the menu opens after that
        public GameObject danceProgramPrefab;     // Scenes/DanceProgram/DanceProgram.prefab (Promenade)
        public GameObject setListBannerPrefab;    // GameObject/SetListBanner.prefab
        public GameObject questBannerPrefab;      // GameObject/QuestBanner.prefab
        public GameObject commonWindowPrefab;     // UI/Common/CommonWindow.prefab
        public GameObject newEffect, nextEffect, clearEffect; // from DanceProgramSetting
        public GameObject setlistOpenEffect, questOpenEffect; // likewise
        public Sprite[] assessmentImages;         // by AssessmentId (DanceProgramSetting)
        public Sprite[] setlistBanners;           // by SetListId: banner_setlist_{id:00}
        public Sprite[] questBanners;             // by BannerType: dance_banner_quest_{type+1:00}
        public Material grayScaleMaterial;
        public GameObject gameOptionPrefab;       // Scenes/GameOption/GameOption.prefab (settings)
        public GameObject masterProfilePrefab;    // Scenes/MasterProfile/MasterProfile.prefab
        public GameObject questSettingPrefab;     // Scenes/DanceProgram/QuestSettingWindow.prefab (dress select)
        public GameObject questInfoPrefab;        // Scenes/DanceProgram/Modal/QuestInfoWindow.prefab
        public GameObject exhibitionPrefab;       // Scenes/DanceProgram/Exhibition.prefab
        public GameObject exQuestSettingPrefab;   // Scenes/DanceProgram/ExQuestSettingWindow.prefab
        public GameObject costumeChangePrefab;    // Scenes/DanceProgram/CostumeChangeWindow.prefab
        public GameObject costumeBannerPrefab;    // GameObject/CostumeBanner.prefab
        public GameObject unlockConfirmPrefab;    // Scenes/DanceProgram/Modal/UnlockConfirmWindow.prefab
        public GameObject achievementRewardPrefab; // Scenes/DanceProgram/Modal/AchievementRewardWindow.prefab
        public GameObject settingIndexPrefab;     // Scenes/Home/SettingIndex.prefab
        public GameObject informationWindowPrefab; // Scenes/Home/InformationWindow.prefab (Terms, Licenses)
        public GameObject favoriteDressPrefab;    // Scenes/FavoriteDress/FavoriteDressWindow.prefab
        public GameObject changeConfirmPrefab;    // Scenes/FavoriteDress/ChangeConfirmWindow.prefab
        public global::Dress.Scenes.Home.MeetConditionSetting meetConditions; // Dress/Meet/MeetConditionSetting.asset (Home greetings)
        public global::Dress.Scenes.Home.MeetSetting[] meetSettings;          // Dress/Meet/{no:000}/MeetSetting.asset, index no - 1
        public string[] meetPartNames;      // MeetSetting.parts.name (e.g. Map/Common/Tablet/AvaCP_Tablet)
        public GameObject[] meetPartPrefabs; // its prefab (Dress/<dir>/Prefab/<name>*.prefab)
        public GameObject GetMeetPart(string name) { int i = meetPartNames == null ? -1 : System.Array.IndexOf(meetPartNames, name); return i >= 0 ? meetPartPrefabs[i] : null; }
        public GameObject endRollLayerPrefab;     // Scenes/EndRoll/EndRollLayer.prefab (the credits)
        public TextAsset endRollText;             // Drama/end_roll.txt
        public string endRollScene = "EndRoll";   // Scenes/EndRoll/EndRoll.unity (the closing line's animation)
        public GameObject termsPrefab;  // Scenes/Title/Terms.prefab (Terms of Use, AR Terms of Use)
        public TextAsset termsArText;    // Scenes/Title/terms_ar.txt
        public GameObject loadingBlack; // GameObject/LoadingBlack.prefab (the loading screen between scenes)
        public UnityEngine.Timeline.TimelineAsset tutorialResult; // Dance/Common/TutorialResult (the close-up after the tutorial)
        public global::Dress.Scenes.Dance.DanceStartSetting[] startSettings; // DanceStartSetting001/002 (the start scene)
        public ScriptableObject[] voiceSettings;  // Dress.Core.Sound.VoiceSetting per character (facial/lip clips per voice id)
        public Sprite[] skillIcons;               // PasvSkillSetting.iconName sprites (pasv1, pasv2); the prefab's atlas is lost
        public string titleScene = "Title";
        public Font fallbackFont;                 // Font/FOT-NewRodinPro-DB.otf (FontFallback)
        public Font skipFont;                     // Font/FOT-SkipStd-B.otf (FontFallback.Skip: TextFont-B's face)


        static ContentCatalog instance;
        public static ContentCatalog I => instance ? instance : (instance = Resources.Load<ContentCatalog>("ContentCatalog"));

        public Song GetSong(int id) => Array.Find(songs, s => s.songId == id);
        public Map GetMap(string id) => Array.Find(maps, m => m.mapId == id);
        public GameObject GetDress(string id) => Array.Find(dresses, d => d.id == id)?.prefab;
        public Sprite GetSkillIcon(string name) => skillIcons == null ? null : Array.Find(skillIcons, s => s && s.name == name);
        public Sprite GetDressIcon(string id) => Array.Find(dresses, d => d.id == id)?.icon;
        public Sprite GetIngameDressIcon(string id) => Array.Find(dresses, d => d.id == id)?.ingameIcon;
        public Sprite GetBannerDressIcon(string id) => Array.Find(dresses, d => d.id == id)?.bannerIcon;
    }
}
