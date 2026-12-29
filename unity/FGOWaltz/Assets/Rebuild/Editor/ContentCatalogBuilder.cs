// -executeMethod Rebuild.ContentCatalogBuilder.Run
// Fills Assets/Rebuild/Resources/ContentCatalog.asset from the project folders and checks that every
// quest's song, chart, stage and dresses resolve.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Dress.Map;
using Dress.Scenes.Dance;
using Rebuild.Data;
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public static class ContentCatalogBuilder
    {
        // The dance HUD lives in Dance.unity (Container/Canvas/SafeArea), not in prefabs: these parts are
        // saved as prefabs under Assets/Rebuild/Generated/DanceUI so the rebuilt HUD can instantiate them.
        static readonly string[] DanceUiParts = { "PointUI", "DanceTrickSkillInfoUI", "DressSkillButton", "PasvSkillTelop",
            "DressSkillTelop", "TensionLevelUpTelop", "Pause Button", "PauseBg", "Pause Panel", "Info Panel", "Start Button", "GameOption Button",
            "TextEffectRootPool/ScoreEffect_TensionRatio", "DanceTrickSkillCommondUI" };

        // ---- DOTweenAnimation (DOTween Pro, missing here) → TweenSpec, read from the YAML ----
        const string DOTweenAnimationScript = "guid: 3c844f1003fe7bd7f29654741863f92b";
        class YamlTween { public string hostPath, targetPath, json; }
        static readonly Dictionary<string, string[]> yamlCache = new Dictionary<string, string[]>();

        static Transform FindByPath(Transform root, string path)
        {
            var t = root;
            if (string.IsNullOrEmpty(path)) return t;
            foreach (var p in path.Split('/'))
            {
                int i = int.Parse(p);
                if (i < 0 || i >= t.childCount) return null;
                t = t.GetChild(i);
            }
            return t;
        }

        /// The DOTweenAnimations under `root` (an object of the scene/prefab file), with their host and
        /// target as child-index paths relative to root.
        static List<YamlTween> TweenYaml(string file, GameObject root)
        {
            var result = new List<YamlTween>();
            if (!yamlCache.TryGetValue(file, out var docs))
                yamlCache[file] = docs = System.Text.RegularExpressions.Regex.Split(File.ReadAllText(file), @"^--- ", System.Text.RegularExpressions.RegexOptions.Multiline);
            // anchors: transform → (gameObject, father, children); component → gameObject
            var goOfComp = new Dictionary<string, string>();
            var transOfGo = new Dictionary<string, string>();
            var father = new Dictionary<string, string>();
            var children = new Dictionary<string, List<string>>();
            var tweenDocs = new List<(string go, string body)>();
            var goName = new Dictionary<string, string>();
            foreach (var d in docs)
            {
                var m = System.Text.RegularExpressions.Regex.Match(d, @"^!u!(\d+) &(-?\d+)");
                if (!m.Success) continue;
                string cls = m.Groups[1].Value, anchor = m.Groups[2].Value;
                var g = System.Text.RegularExpressions.Regex.Match(d, @"\n  m_GameObject: \{fileID: (-?\d+)\}");
                if (g.Success) goOfComp[anchor] = g.Groups[1].Value;
                if (cls == "4" || cls == "224")
                {
                    if (g.Success) transOfGo[g.Groups[1].Value] = anchor;
                    var f = System.Text.RegularExpressions.Regex.Match(d, @"\n  m_Father: \{fileID: (-?\d+)\}");
                    if (f.Success) father[anchor] = f.Groups[1].Value;
                    var cm = System.Text.RegularExpressions.Regex.Match(d, @"\n  m_Children:\n((?:  - \{fileID: -?\d+\}\n)*)");
                    children[anchor] = cm.Success ? System.Text.RegularExpressions.Regex.Matches(cm.Groups[1].Value, @"fileID: (-?\d+)").Cast<System.Text.RegularExpressions.Match>().Select(x => x.Groups[1].Value).ToList() : new List<string>();
                }
                if (cls == "114" && d.Contains(DOTweenAnimationScript) && g.Success) tweenDocs.Add((g.Groups[1].Value, d));
                if (cls == "1")
                {
                    var nm = System.Text.RegularExpressions.Regex.Match(d, @"\n  m_Name: ([^\n]*)");
                    goName[anchor] = nm.Success ? nm.Groups[1].Value.Trim() : "";
                }
            }
            // the root's transform anchor: match by name path from the scene root
            string rootTrans = null;
            {
                var names = new List<string>();
                for (var t = root.transform; t; t = t.parent) names.Insert(0, t.name);
                // candidates: transforms whose GameObject is named like root, then check the chain of names
                foreach (var kv in transOfGo)
                {
                    string tr = kv.Value; bool ok = true;
                    for (int i = names.Count - 1; i >= 0 && ok; i--)
                    {
                        if (tr == null || !goOfComp.TryGetValue(tr, out var ga) || !goName.TryGetValue(ga, out var nm) || nm != names[i]) ok = false;
                        tr = father.TryGetValue(tr, out var ft) && ft != "0" ? ft : null;
                    }
                    if (ok && tr == null) { rootTrans = kv.Value; break; }
                }
            }
            if (rootTrans == null) { Debug.LogWarning($"[Catalog] tweens: {root.name} not found in {file}"); return result; }
            string PathOf(string goAnchor)
            {
                if (!transOfGo.TryGetValue(goAnchor, out var tr)) return null;
                var parts = new List<string>();
                while (tr != rootTrans)
                {
                    if (!father.TryGetValue(tr, out var f) || f == "0") return null; // not under root
                    parts.Insert(0, children[f].IndexOf(tr).ToString());
                    tr = f;
                }
                return string.Join("/", parts);
            }
            foreach (var (go, body) in tweenDocs)
            {
                var host = PathOf(go);
                if (host == null) continue;
                string F(string n) { var x = System.Text.RegularExpressions.Regex.Match(body, @"\n  " + n + @": ([^\n]*)"); return x.Success ? x.Groups[1].Value.Trim() : null; }
                string targetPath = "";
                var tgt = System.Text.RegularExpressions.Regex.Match(body, @"\n  target: \{fileID: (-?\d+)\}");
                if (tgt.Success && goOfComp.TryGetValue(tgt.Groups[1].Value, out var tgo))
                {
                    var tp = PathOf(tgo);
                    if (tp != null) targetPath = tp.StartsWith(host) ? tp.Substring(host.Length).TrimStart('/') : "";
                }
                float Fl(string n) => float.TryParse(F(n), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0;
                int In(string n) => int.TryParse(F(n), out var v) ? v : 0;
                Vector3 V3(string n) { var x = System.Text.RegularExpressions.Regex.Match(F(n) ?? "", @"x: ([-\d.eE]+), y: ([-\d.eE]+)(?:, z: ([-\d.eE]+))?"); return x.Success ? new Vector3(P(x.Groups[1].Value), P(x.Groups[2].Value), x.Groups[3].Success ? P(x.Groups[3].Value) : 0) : Vector3.zero; }
                Color Col(string n) { var x = System.Text.RegularExpressions.Regex.Match(F(n) ?? "", @"r: ([-\d.eE]+), g: ([-\d.eE]+), b: ([-\d.eE]+), a: ([-\d.eE]+)"); return x.Success ? new Color(P(x.Groups[1].Value), P(x.Groups[2].Value), P(x.Groups[3].Value), P(x.Groups[4].Value)) : Color.white; }
                var tmp = new GameObject("tmp").AddComponent<Rebuild.UI.TweenSpec>();
                tmp.animationType = In("animationType"); tmp.targetType = In("targetType");
                tmp.delay = Fl("delay"); tmp.duration = Fl("duration"); tmp.easeType = In("easeType");
                tmp.loopType = In("loopType"); tmp.loops = In("loops"); tmp.id = F("id") ?? "";
                tmp.isRelative = In("isRelative") == 1; tmp.isFrom = In("isFrom") == 1; tmp.autoPlay = In("autoPlay") == 1; tmp.autoKill = In("autoKill") != 0;
                tmp.endValueFloat = Fl("endValueFloat"); tmp.endValueV3 = V3("endValueV3"); var v2 = V3("endValueV2"); tmp.endValueV2 = new Vector2(v2.x, v2.y);
                tmp.endValueColor = Col("endValueColor"); tmp.optionalFloat0 = Fl("optionalFloat0"); tmp.optionalInt0 = In("optionalInt0"); tmp.optionalBool0 = In("optionalBool0") == 1;
                tmp.easeCurve = EaseCurve(body);
                result.Add(new YamlTween { hostPath = host, targetPath = targetPath, json = EditorJsonUtility.ToJson(tmp) });
                Object.DestroyImmediate(tmp.gameObject);
            }
            return result;
        }

        static float P(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);


        /// easeCurve: m_Curve keys (time, value, inSlope, outSlope).
        static AnimationCurve EaseCurve(string body)
        {
            var i = body.IndexOf("\n  easeCurve:");
            if (i < 0) return null;
            var seg = body.Substring(i, Mathf.Min(4000, body.Length - i));
            var end = seg.IndexOf("\n  loopType");
            if (end > 0) seg = seg.Substring(0, end);
            var keys = new List<Keyframe>();
            foreach (System.Text.RegularExpressions.Match k in System.Text.RegularExpressions.Regex.Matches(seg,
                @"time: ([-\d.eE]+)\s+value: ([-\d.eE]+)\s+inSlope: ([-\d.eE]+|Infinity|-Infinity)\s+outSlope: ([-\d.eE]+|Infinity|-Infinity)"))
            {
                float S(string x) => x == "Infinity" ? float.PositiveInfinity : x == "-Infinity" ? float.NegativeInfinity : P(x);
                keys.Add(new Keyframe(P(k.Groups[1].Value), P(k.Groups[2].Value), S(k.Groups[3].Value), S(k.Groups[4].Value)));
            }
            return keys.Count > 0 ? new AnimationCurve(keys.ToArray()) : null;
        }

        static GameObject[] ExtractDanceUi()
        {
            const string scenePath = "Assets/GameData/Dress/UI/Scenes/Dance/Dance.unity", dir = "Assets/Rebuild/Generated/DanceUI";
            Directory.CreateDirectory(dir);
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath, UnityEditor.SceneManagement.OpenSceneMode.Additive);
            var result = new List<GameObject>();
            try
            {
                var safe = scene.GetRootGameObjects().Select(r => r.transform.Find("Container/Canvas/SafeArea")).FirstOrDefault(t => t);
                foreach (var n in DanceUiParts)
                {
                    var t = safe ? safe.Find(n) : null;
                    if (!t) { Debug.LogError($"[Catalog] Dance.unity: SafeArea/{n} not found"); result.Add(null); continue; }
                    var copy = Object.Instantiate(t.gameObject);
                    var leaf = n.Substring(n.LastIndexOf('/') + 1);
                    copy.name = leaf;
                    copy.SetActive(true);
                    // the copy's DOTweenAnimations are missing scripts: their YAML is in the scene
                    var tweens = TweenYaml(scenePath, t.gameObject);
                    foreach (var tw in tweens)
                    {
                        var host = FindByPath(copy.transform, tw.hostPath);
                        if (!host) continue;
                        var spec = host.gameObject.AddComponent<Rebuild.UI.TweenSpec>();
                        EditorJsonUtility.FromJsonOverwrite(tw.json, spec);
                        spec.targetPath = tw.targetPath;
                    }
                    var prefab = PrefabUtility.SaveAsPrefabAsset(copy, $"{dir}/{leaf.Replace(" ", "")}.prefab");
                    Debug.Log($"[Catalog] {n}: {tweens.Count} DOTweenAnimations converted");
                    Object.DestroyImmediate(copy);
                    result.Add(prefab);
                }
            }
            finally { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            Debug.Log($"[Catalog] dance UI parts: {result.Count(r => r)}/{DanceUiParts.Length}");
            return result.ToArray();
        }

        const string Path_ = "Assets/Rebuild/Resources/ContentCatalog.asset";

        /// The quest-banner portrait: the copy of the dress sprite that lives in a
        /// TransparentDressIcons atlas (AssetRipper exported one copy per atlas page, numbered
        /// inconsistently: ChNNN_NNNN, ChNNN_NNNN_0, ...).
        static Sprite DressIcon(string id, string atlas = null)
        {
            var copies = Directory.GetFiles("Assets/GameData/Sprite", id + "*.asset")
                .Where(f => System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileNameWithoutExtension(f), "^" + id + @"(_\d+)?$"))
                .Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f)).Where(sp => sp && sp.texture).ToList();
            if (atlas != null) return copies.FirstOrDefault(sp => sp.texture.name.Contains(atlas));
            return copies.FirstOrDefault(sp => sp.texture.name.Contains("TransparentDressIcons"))
                ?? copies.FirstOrDefault(sp => sp.texture.name.Contains("DressIcons") && !sp.texture.name.Contains("Ingame"));
        }

        public static void Run()
        {
            var cat = AssetDatabase.LoadAssetAtPath<ContentCatalog>(Path_);
            if (cat == null) { cat = ScriptableObject.CreateInstance<ContentCatalog>(); AssetDatabase.CreateAsset(cat, Path_); }

            var songs = new List<ContentCatalog.Song>();
            for (int id = 1; id <= 23; id++)
            {
                string d = $"Assets/GameData/Dress/Dance/{id:000}";
                if (!Directory.Exists(d)) continue;
                songs.Add(new ContentCatalog.Song
                {
                    songId = id,
                    clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/GameData/Audio/Songs/Sg{id:000}_1.wav"),
                    anim = AssetDatabase.LoadAssetAtPath<DanceAnimSetting>($"{d}/DanceAnimSetting.asset"),
                    animAltria = AssetDatabase.LoadAssetAtPath<DanceAnimSetting>($"{d}/DanceAnimSetting_altria.asset"),
                    versions = new[] { 2, 3 }.Select(v => AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/GameData/Audio/Versions/Sg{id:000}_{v}.wav")).ToArray(),
                    charts = new[]
                    {
                        null,
                        AssetDatabase.LoadAssetAtPath<TextAsset>($"{d}/{id:000}_score_1.json"),
                        AssetDatabase.LoadAssetAtPath<TextAsset>($"{d}/{id:000}_score_2.json"),
                    },
                });
            }
            cat.songs = songs.ToArray();

            var maps = new List<ContentCatalog.Map>();
            foreach (var dir in Directory.GetDirectories("Assets/GameData/Dress/Map", "Bnd*"))
            {
                string scene = Path.GetFileName(dir);                       // Bnd011
                var setting = AssetDatabase.LoadAssetAtPath<MapSetting>($"{dir}/MapSetting.asset");
                maps.Add(new ContentCatalog.Map
                {
                    mapId = scene.Substring(0, 5) + "_" + scene.Substring(5), scene = scene, setting = setting,
                    standSetting = AssetDatabase.LoadAssetAtPath<MapSetting>($"{dir}/MapSetting_Stand.asset"),
                });
            }
            cat.maps = maps.ToArray();

            cat.voiceSettings = AssetDatabase.FindAssets("t:VoiceSetting", new[] { "Assets/GameData/Dress/Chara" })
                .Select(g => AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(a => a is Dress.Core.Sound.VoiceSetting).ToArray();
            Debug.Log($"[Catalog] voice settings: {cat.voiceSettings.Length}");
            cat.termsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Title/Terms.prefab");
            cat.termsArText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/GameData/Dress/UI/Scenes/Title/terms_ar.txt");
            cat.loadingBlack = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/GameObject/LoadingBlack.prefab");
            cat.tutorialResult = AssetDatabase.LoadAssetAtPath<UnityEngine.Timeline.TimelineAsset>("Assets/GameData/Dress/Dance/Common/TutorialResult.playable");
            Debug.Log($"[Catalog] tutorial result: {(cat.tutorialResult ? cat.tutorialResult.name : "missing")}");
            cat.startSettings = AssetDatabase.FindAssets("DanceStartSetting t:ScriptableObject", new[] { "Assets/GameData/Dress/Dance/Common" })
                .Select(g => AssetDatabase.LoadAssetAtPath<Dress.Scenes.Dance.DanceStartSetting>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(a => a).ToArray();
            Debug.Log($"[Catalog] start settings: {string.Join(", ", cat.startSettings.Select(a => a.name))}");
            cat.dresses = AssetDatabase.FindAssets("t:Prefab Ch00", new[] { "Assets/GameData/Dress/Chara" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileNameWithoutExtension(p), @"^Ch\d{3}_\d{4}$"))
                .Select(p => new ContentCatalog.Dress
                {
                    id = Path.GetFileNameWithoutExtension(p),
                    prefab = AssetDatabase.LoadAssetAtPath<GameObject>(p),
                    icon = DressIcon(Path.GetFileNameWithoutExtension(p)),
                    ingameIcon = DressIcon(Path.GetFileNameWithoutExtension(p), "IngameDressIcons"),
                    bannerIcon = DressIcon(Path.GetFileNameWithoutExtension(p), "-DressIcons"),
                })
                .OrderBy(d => d.id).ToArray();

            cat.globalSetting = AssetDatabase.LoadAssetAtPath<DanceGlobalSetting>("Assets/GameData/Dress/Dance/Common/DanceGlobalSetting.asset");
            cat.ringSprite = AssetDatabase.LoadAllAssetsAtPath("Assets/GameData/Sprite/vfx_notes_01_0.asset").OfType<Sprite>().FirstOrDefault();
            cat.orbSprite = AssetDatabase.LoadAllAssetsAtPath("Assets/GameData/Sprite/vfx_notes_02_0.asset").OfType<Sprite>().FirstOrDefault();
            cat.ringMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/GameData/Material/TapNoteFrame_0.mat");
            cat.orbMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/GameData/Material/TapNoteBest_0.mat");
            cat.resultPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Dance/Result.prefab");

            // menus
            cat.menuBarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/GameObject/HomeMenuBar.prefab");
            cat.exButtonSprites = new[] { "B01", "B02" }.Select(n => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/GameData/Dress/UI/HomeMenuBar/Release2/btn_menu_{n}.asset")).ToArray();
            cat.exButtonEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/HomeMenuBar/Ef_Buttons.prefab");
            cat.danceProgramPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/DanceProgram.prefab");
            cat.setListBannerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/GameObject/SetListBanner.prefab");
            cat.commonWindowPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Common/CommonWindow.prefab");
            cat.gameOptionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/GameOption/GameOption.prefab");
            cat.masterProfilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/MasterProfile/MasterProfile.prefab");
            cat.questSettingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/QuestSettingWindow.prefab");
            cat.questInfoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/Modal/QuestInfoWindow.prefab");
            cat.exhibitionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/Exhibition.prefab");
            cat.exQuestSettingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/ExQuestSettingWindow.prefab");
            cat.costumeChangePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/CostumeChangeWindow.prefab");
            cat.costumeBannerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/GameObject/CostumeBanner.prefab");
            cat.unlockConfirmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/Modal/UnlockConfirmWindow.prefab");
            cat.achievementRewardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/Modal/AchievementRewardWindow.prefab");
            cat.settingIndexPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Home/SettingIndex.prefab");
            cat.informationWindowPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Home/InformationWindow.prefab");
            cat.favoriteDressPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/FavoriteDress/FavoriteDressWindow.prefab");
            cat.changeConfirmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/FavoriteDress/ChangeConfirmWindow.prefab");
            cat.dressChangeStartFx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/Dance/Effects/Ef1005_dance_change001.prefab");
            cat.dressChangeEndFx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/Dance/Effects/Ef1006_dance_change001.prefab");
            {
                string[] hit = { "03", "02", "01", "B03", "B02", "B01", "R03", "R02", "R01" };
                cat.hitEffects = hit.Select(h => $"Assets/GameData/GameObject/HitEffect_{h}_0.prefab")
                    .Concat(hit.Select(h => $"Assets/GameData/GameObject/HitEffect_{h}f_0.prefab"))
                    .Select(AssetDatabase.LoadAssetAtPath<GameObject>).ToArray();
                cat.scoreEffectPerfect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Dance/ScoreEffect_Perfect.prefab");
                cat.touchEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/GameObject/EP_MouseFXTest_001_01_it.prefab");
                cat.scoreEffectGreat = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Dance/ScoreEffect_Great.prefab");
                Sprite S(string n) => AssetDatabase.LoadAllAssetsAtPath($"Assets/GameData/Sprite/{n}_0.asset").OfType<Sprite>().FirstOrDefault();
                cat.ringSpriteTension = S("vfx_notes_B01"); cat.orbSpriteTension = S("vfx_notes_B02");
                cat.ringSpritePerfect = S("vfx_notes_R01"); cat.orbSpritePerfect = S("vfx_notes_R02");
                cat.dressSkills = Enumerable.Range(1, 3)
                    .Select(i => AssetDatabase.LoadAssetAtPath<global::Dress.DressSkill.DressSkillSetting>($"Assets/GameData/MonoBehaviour/DressSkillSetting{i}.asset")).ToArray();
                cat.ringSpriteSkill = S("vfx_notes_Y01"); cat.orbSpriteSkill = S("vfx_notes_Y02");
                cat.skillHitEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/GameObject/HitEffect_Y03_0.prefab");
                cat.skillHitScreenEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/GameObject/HitEffect_Y03f_0.prefab");
                cat.skillComboText = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Dance/ScoreEffect_Combo.prefab");
                cat.dressSkillEffects = new[] { "Ef1007_dance_dresskill_level1", "Ef1008_dance_dresskill_level2", "Ef1009_dance_dresskill_level3" }
                    .Select(n => AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/GameData/Dress/Dance/Effects/{n}.prefab")).ToArray();
                cat.danceEffects = AssetDatabase.FindAssets("t:Prefab Ef10", new[] { "Assets/GameData/Dress/Dance/Effects" })
                    .Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g))).Where(g => g).OrderBy(g => g.name).ToArray();
                cat.trickEffectSetting = AssetDatabase.LoadAssetAtPath<global::Dress.PasvSkill.PasvSkillTrickEffectSetting>("Assets/GameData/MonoBehaviour/PasvSkillTrickEffectSetting.asset");
                Debug.Log($"[Catalog] dance effects: {string.Join(", ", cat.danceEffects.Select(e => e.name))}; trick effects {(cat.trickEffectSetting ? "ok" : "missing")}");
                if (cat.dressSkills.Any(d => !d) || !cat.skillHitEffect || !cat.skillHitScreenEffect || !cat.skillComboText || !cat.ringSpriteSkill || cat.dressSkillEffects.Any(e => !e))
                    Debug.LogError("[Catalog] master skill assets missing");
                cat.tensionUpEffects = Enumerable.Range(1, 4)
                    .Select(i => AssetDatabase.LoadAssetAtPath<Dress.Scenes.Dance.DanceTensionUpSceneEffectSetting>($"Assets/GameData/MonoBehaviour/DanceTensionUpSceneEffectSetting{i}_0.asset")).ToArray();
                if (cat.tensionUpEffects.Any(e => !e)) Debug.LogError("[Catalog] tension-up effect settings missing");
                cat.danceUiParts = ExtractDanceUi();
                if (cat.hitEffects.Any(h => !h) || !cat.scoreEffectPerfect || !cat.ringSpriteTension || !cat.orbSpritePerfect)
                    Debug.LogError("[Catalog] note effect assets missing");
            }
            cat.resultWatchPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Dance/ResultWatch.prefab");
            cat.meetConditions = AssetDatabase.LoadAssetAtPath<Dress.Scenes.Home.MeetConditionSetting>("Assets/GameData/Dress/Meet/MeetConditionSetting.asset");
            cat.meetSettings = Enumerable.Range(1, 44).Select(n => AssetDatabase.LoadAssetAtPath<Dress.Scenes.Home.MeetSetting>($"Assets/GameData/Dress/Meet/{n:000}/MeetSetting.asset")).ToArray();
            var partNames = cat.meetSettings.Where(m => m && !string.IsNullOrEmpty(m.parts.name)).Select(m => m.parts.name).Distinct().ToArray();
            cat.meetPartNames = partNames;
            cat.meetPartPrefabs = partNames.Select(n =>
            {
                var dir = "Assets/GameData/Dress/" + System.IO.Path.GetDirectoryName(n).Replace('\\', '/') + "/Prefab";
                var guid = AssetDatabase.FindAssets(System.IO.Path.GetFileName(n) + " t:Prefab", new[] { dir }).FirstOrDefault();
                var go = guid == null ? null : AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (!go) Debug.LogWarning($"[Catalog] greeting part {n} not found");
                return go;
            }).ToArray();
            Debug.Log($"[Catalog] greetings: {cat.meetSettings.Count(m => m)} settings, {(cat.meetConditions ? cat.meetConditions.conditions.Length : 0)} conditions");
            cat.endRollLayerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/EndRoll/EndRollLayer.prefab");
            cat.endRollText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/GameData/Dress/Drama/end_roll.txt");
            cat.skillIcons = new[] { "pasv1", "pasv2", "dress1", "dress2", "dress3" }.Select(n => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/GameData/Sprite/{n}.asset")).ToArray();
            // story assets: three separate Resources assets (see StoryCatalog)
            StoryCatalog Story(string name)
            {
                var path = $"Assets/Rebuild/Resources/{name}.asset";
                var c = AssetDatabase.LoadAssetAtPath<StoryCatalog>(path);
                if (c == null) { c = ScriptableObject.CreateInstance<StoryCatalog>(); AssetDatabase.CreateAsset(c, path); }
                EditorUtility.SetDirty(c);
                return c;
            }
            Story("Story_Screen").scenarioPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/GameObject/LoadingWithScenario.prefab");
            var texts = Story("Story_Texts");
            texts.scenarios = Directory.GetFiles("Assets/GameData/Dress/Drama", "*_scenario.txt").Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>(f)).ToArray();
            texts.scenarioBackgrounds = Directory.GetFiles("Assets/GameData/Dress/Drama/BG", "*.asset").Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f)).Where(x => x).ToArray();
            Story("Story_Chapters").chapters = Directory.GetFiles("Assets/GameData/Dress/Drama/Chapter", "*.prefab", SearchOption.AllDirectories).Select(f => AssetDatabase.LoadAssetAtPath<GameObject>(f)).ToArray();
            var prof = Story("Story_Profile");
            prof.selectGenderPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/MasterProfile/SelectGender.prefab");
            prof.nameEntryPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/MasterProfile/NameEntry.prefab");
            prof.birthdayEntryPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/MasterProfile/BirthdayEntry.prefab");
            var tut = Story("Story_Tutorial");
            tut.tutorialPagePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Tutorial/TutorialPageView.prefab");
            tut.tutorialMaskPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/UI/Scenes/Tutorial/TutorialScreenMask.prefab");
            var ts = new SerializedObject(AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/GameData/Dress/UI/Scenes/Tutorial/TutorialSetting.asset")).FindProperty("contents");
            var tsItems = Enumerable.Range(0, ts.arraySize).Select(i => ts.GetArrayElementAtIndex(i)).ToArray();
            tut.tutorialSteps = tsItems.Select(e => e.FindPropertyRelative("step").intValue).ToArray();
            tut.tutorialTexts = tsItems.Select(e => e.FindPropertyRelative("descriptionText").stringValue).ToArray();
            tut.tutorialAlign = tsItems.Select(e => e.FindPropertyRelative("textAlignment").intValue).ToArray();
            tut.tutorialTouchIcon = tsItems.Select(e => e.FindPropertyRelative("displayTouchIcon").boolValue).ToArray();
            tut.tutorialImages = Directory.GetFiles("Assets/GameData/Dress/UI/Scenes/Tutorial/Texture", "*.asset").Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f)).Where(x => x).ToArray();
            Debug.Log($"[Catalog] tutorial: {tut.tutorialSteps.Length} steps, {tut.tutorialImages.Length} images, page view {tut.tutorialPagePrefab != null}");
            Debug.Log($"[Catalog] story:{texts.scenarios.Length} scenarios, {texts.scenarioBackgrounds.Length} backgrounds");
            cat.fallbackFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/GameData/Font/FOT-NewRodinPro-DB.otf");
            cat.skipFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/GameData/Font/FOT-SkipStd-B.otf");
            cat.grayScaleMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/GameData/Material/GrayScale.mat");
            var dps = new SerializedObject(AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/GameData/Dress/UI/Scenes/DanceProgram/DanceProgramSetting.asset"));
            cat.questBannerPrefab = (GameObject)dps.FindProperty("questBannerPrefab").objectReferenceValue;
            cat.newEffect = (GameObject)dps.FindProperty("newEffect").objectReferenceValue;
            cat.nextEffect = (GameObject)dps.FindProperty("nextEffect").objectReferenceValue;
            cat.clearEffect = (GameObject)dps.FindProperty("clearEffect").objectReferenceValue;
            cat.setlistOpenEffect = (GameObject)dps.FindProperty("setlistOpenEffect").objectReferenceValue;
            cat.questOpenEffect = (GameObject)dps.FindProperty("questOpenEffect").objectReferenceValue;
            var ai = dps.FindProperty("assessmentImages");
            cat.assessmentImages = Enumerable.Range(0, ai.arraySize).Select(i => (Sprite)ai.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
            cat.setlistBanners = Enumerable.Range(0, 7).Select(i => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/GameData/Sprite/banner_setlist_{i:00}.asset")).ToArray();
            cat.questBanners = Enumerable.Range(0, 6).Select(i => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/GameData/Sprite/dance_banner_quest_{i + 1:00}.asset")).ToArray();
            Debug.Log($"[Catalog] menus: menuBar {(bool)cat.menuBarPrefab} program {(bool)cat.danceProgramPrefab} setlistBanner {(bool)cat.setListBannerPrefab} questBanner {(bool)cat.questBannerPrefab} window {(bool)cat.commonWindowPrefab} gray {(bool)cat.grayScaleMaterial}; " +
                      $"effects {(bool)cat.newEffect}/{(bool)cat.nextEffect}/{(bool)cat.clearEffect}; assessment {cat.assessmentImages.Count(x => x)}; setlist banners {string.Join("", cat.setlistBanners.Select(x => x ? "1" : "0"))}; quest banners {string.Join("", cat.questBanners.Select(x => x ? "1" : "0"))}; dress icons {cat.dresses.Count(d => d.icon)}/{cat.dresses.Length} (none: {string.Join(" ", cat.dresses.Where(d => !d.icon).Select(d => d.id))})");
            EditorUtility.SetDirty(cat);
            AssetDatabase.SaveAssets();

            Debug.Log($"[Catalog] {cat.songs.Length} songs, {cat.maps.Length} maps ({string.Join(" ", cat.maps.Select(m => m.mapId + (m.setting ? "" : "(no setting)")))}), {cat.dresses.Length} dresses");
            foreach (var s in cat.songs)
                if (!s.clip || !s.anim || !s.charts[1])
                    Debug.LogWarning($"[Catalog] song {s.songId}: clip {(bool)s.clip} anim {(bool)s.anim} normal chart {(bool)s.charts[1]}");

            // every quest must resolve
            int ok = 0;
            foreach (var q in GameData.Quests.Values.OrderBy(q => q.id))
            {
                var problems = new List<string>();
                var song = cat.GetSong((int)q.songId);
                if (song == null) problems.Add("song");
                else if (song.charts.Length <= (int)q.difficulty || !song.charts[(int)q.difficulty]) problems.Add($"chart {q.difficulty}");
                if (GameData.DanceSettingFor((int)q.songId) == null) problems.Add("DanceSetting");
                if (cat.GetMap(q.mapId) == null) problems.Add("map " + q.mapId);
                foreach (var a in q.actorIds.Where(a => !string.IsNullOrEmpty(a)))
                    if (!cat.GetDress(a)) problems.Add("dress " + a);
                if (problems.Count == 0) ok++;
                else Debug.LogWarning($"[Catalog] quest {q.id}: missing {string.Join(", ", problems)}");
            }
            Debug.Log($"[Catalog] {ok}/{GameData.Quests.Count} quests resolve");

            // stage scenes must be in the build
            var scenes = EditorBuildSettings.scenes.ToList();
            foreach (var m in cat.maps)
            {
                var sp = AssetDatabase.FindAssets($"t:Scene {m.scene}").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == m.scene);
                if (sp != null && !scenes.Any(s => s.path == sp)) scenes.Add(new EditorBuildSettingsScene(sp, true));
            }
            const string endRoll = "Assets/GameData/Dress/UI/Scenes/EndRoll/EndRoll.unity";
            if (!scenes.Any(s => s.path == endRoll)) scenes.Add(new EditorBuildSettingsScene(endRoll, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"[Catalog] build scenes: {string.Join(", ", EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path)))}");
        }
    }
}
