// Sound effects and menu music (stand-in for SeManager / BgmManager over CRI ADX2).
// The cues come from the SE_*/BGM_* CPK banks (BuiltIn + Release), converted to WAV with their cue
// names: Resources/SE/SE<id> (id = Dress.Core.Sound.SeConstants), Resources/BGM/BGM<id:00>
// (id = BgmConstants). BGM loop points are the HCA loop markers (vgmstream -m), in samples at 48 kHz.
// Volumes follow the settings (UserSettingData *VolumeReal = setting / 10) while playing.
using System.Collections;
using System.Collections.Generic;
using Dress.Core.Sound;
using Rebuild.Data;
using UnityEngine;

namespace Rebuild.Audio
{
    public class Sound : MonoBehaviour
    {
        static Sound instance;

        // exists from launch, so its AudioListener hears every scene (the dance song's own source included)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { var _ = I; }
        static Sound I
        {
            get
            {
                if (instance) return instance;
                var go = new GameObject("Sound");
                DontDestroyOnLoad(go);
                // the one AudioListener (all sounds are 2D): without it nothing outside a dance was audible
                go.AddComponent<AudioListener>();
                return instance = go.AddComponent<Sound>();
            }
        }

        static readonly Dictionary<BgmConstants, (int start, int end)> Loops = new Dictionary<BgmConstants, (int, int)>
        {
            { BgmConstants.BGM_TITLE, (0, 3226434) },
            { BgmConstants.BGM_HOME_DAYTIME, (0, 5760129) },
            { BgmConstants.BGM_RESULT_SUCCESS, (330332, 1440002) },
            { BgmConstants.BGM_RESULT_FAIL, (277651, 1110005) },
            { BgmConstants.BGM_DRAMA, (0, 5273184) },
            { BgmConstants.BGM_HOME_EVENING, (0, 6144001) },
            { BgmConstants.BGM_HOME_NIGHT, (0, 6144000) },
        };

        readonly Dictionary<int, AudioClip> seClips = new Dictionary<int, AudioClip>();
        readonly List<AudioSource> sePool = new List<AudioSource>();
        AudioSource bgm;
        BgmConstants bgmId;
        (int start, int end)? loop;
        float bgmFade = 1f;
        Coroutine fading;

        public static void Se(SeConstants id) => Se((int)id);

        public static void Se(int id)
        {
            if (id <= 0) return;
            var s = I;
            if (!s.seClips.TryGetValue(id, out var clip))
            {
                clip = Resources.Load<AudioClip>($"SE/SE{id}");
                if (!clip) Debug.LogWarning($"[Sound] no SE{id}");
                s.seClips[id] = clip;
            }
            if (!clip) return;
            var src = s.sePool.Find(a => !a.isPlaying);
            if (!src)
            {
                src = s.gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                s.sePool.Add(src);
            }
            src.clip = clip;
            src.volume = SaveStore.SeVolume;
            src.Play();
        }

        AudioSource voice;

        /// ActorController.PlayVoice: a character's in-game line, Resources/Voice/Vo<chara>_<id>
        /// (chara = the dress id's character number, "Ch001_0003" → 001). Stops the previous line.
        /// Raised after a voice starts (dress id, voice id): the dancers' faces play its facial/lip clips.
        public static event System.Action<string, int> OnVoice;

        public static bool VoicePlaying => instance && instance.voice && instance.voice.isPlaying;

        public static void Voice(string dressId, int id)
        {
            if (string.IsNullOrEmpty(dressId) || dressId.Length < 5 || id <= 0) return;
            string name = $"Voice/Vo{dressId.Substring(2, 3)}_{id}";
            var clip = Resources.Load<AudioClip>(name);
            if (!clip) { Debug.Log($"[Sound] no voice {name}"); return; }
            var s = I;
            if (!s.voice) { s.voice = s.gameObject.AddComponent<AudioSource>(); s.voice.playOnAwake = false; }
            s.voice.Stop();
            s.voice.clip = clip;
            s.voice.volume = SaveStore.VoiceVolume;
            s.voice.Play();
            Debug.Log($"[Sound] voice {name}");
            Subtitles.Show(Subtitles.Key(dressId.Substring(2, 3), id), s.voice, clip);
            OnVoice?.Invoke(dressId, id);
        }

        /// BgmManager.Play: switches tracks with a short fade (same track: keeps playing).
        public static void Bgm(BgmConstants id, float fade = 0.5f)
        {
            var s = I;
            if (s.bgmId == id && s.bgm && s.bgm.isPlaying) return;
            if (s.fading != null) s.StopCoroutine(s.fading);
            s.fading = s.StartCoroutine(s.Switch(id, fade));
        }

        public static void StopBgm(float fade = 0.5f) => Bgm(BgmConstants.NONE, fade);

        IEnumerator Switch(BgmConstants id, float fade)
        {
            if (bgm && bgm.isPlaying)
                for (float t = 0; t < fade; t += Time.unscaledDeltaTime) { bgmFade = 1f - t / fade; yield return null; }
            if (bgm) bgm.Stop();
            bgmId = id;
            bgmFade = 1f;
            if (id == BgmConstants.NONE) yield break;
            var clip = Resources.Load<AudioClip>($"BGM/BGM{(int)id:00}");
            if (!clip) { Debug.LogWarning($"[Sound] no BGM{(int)id:00}"); yield break; }
            if (!bgm) { bgm = gameObject.AddComponent<AudioSource>(); bgm.playOnAwake = false; }
            bgm.clip = clip;
            loop = Loops.TryGetValue(id, out var l) ? l : ((int, int)?)null;
            bgm.loop = loop.HasValue && loop.Value.start == 0; // whole-file loops; intro loops are handled in Update
            bgm.volume = SaveStore.BgmVolume;
            bgm.Play();
            Debug.Log($"[Sound] BGM {id}");
        }

        void Update()
        {
            if (!bgm || !bgm.isPlaying) return;
            bgm.volume = SaveStore.BgmVolume * bgmFade;
            if (loop.HasValue && loop.Value.start > 0 && bgm.timeSamples >= loop.Value.end)
                bgm.timeSamples = loop.Value.start + (bgm.timeSamples - loop.Value.end);
        }

        /// Pauses or resumes the menu music (the dance song takes over the BGM channel).
        public static void PauseBgm(bool pause)
        {
            if (!instance || !instance.bgm) return;
            if (pause) instance.bgm.Pause(); else instance.bgm.UnPause();
        }
    }
}
