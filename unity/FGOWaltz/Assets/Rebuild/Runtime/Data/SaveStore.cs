// The original's save format (Dress.Core.ResourceManagement.SaveData via UserDataManager):
// each record is JsonUtility JSON, AES-256-CBC with zero padding, base64, stored in PlayerPrefs
// under "drs_<ClassName>". (On Android Unity's PlayerPrefs additionally URL-encodes the string in
// its XML file; that is storage, not part of the format.) tools/savedata.py reads and writes the
// same records, so an Android save can be moved over.
using System;
using System.Security.Cryptography;
using System.Text;
using Dress.Core.Data;
using UnityEngine;

namespace Rebuild.Data
{
    public static class SaveStore
    {
        static readonly byte[] Key = Encoding.ASCII.GetBytes("&s=OO8!V0omV4]QR%Pn*dqcNhNl_At@s");
        static readonly byte[] IV = Encoding.ASCII.GetBytes("PV,R4H0==)/)sUED");

        static MasterProfileData profile;
        static QuestSaveData quest;
        static UserSaveData user;
        static UserSaveDataEx userEx;
        static UserSettingData setting;

        /// The first-run profile was entered (an entry date is set).
        public static bool HasProfile => Profile.EntryYear > 0;
        public static MasterProfileData Profile => profile ??= Load<MasterProfileData>() ?? new MasterProfileData();
        public static QuestSaveData Quest => quest ??= Normalize(Load<QuestSaveData>());
        public static UserSaveData User => user ??= Load<UserSaveData>() ?? new UserSaveData();
        public static UserSaveDataEx UserEx => userEx ??= Load<UserSaveDataEx>() ?? new UserSaveDataEx();
        public static UserSettingData Setting => setting ??= Load<UserSettingData>() ??
            new UserSettingData { BgmVolume = 7, SeVolume = 7, VoiceVolume = 7, Graphics = 2 };

        // UserSettingData.Bgm/Se/VoiceVolumeReal: linear, setting / 10
        public static float BgmVolume => Setting.BgmVolume / 10f;
        public static float SeVolume => Setting.SeVolume / 10f;
        public static float VoiceVolume => Setting.VoiceVolume / 10f;

        public static void SaveAll()
        {
            if (profile != null) Save(profile);
            if (quest != null) Save(quest);
            if (user != null) Save(user);
            if (userEx != null) Save(userEx);
            if (setting != null) Save(setting);
            PlayerPrefs.Save();
        }

        public static QuestData QuestState(int questId) => Quest.QuestDatas[questId];

        // ---------------------------------------------------------------- format

        static string KeyOf<T>() => "drs_" + typeof(T).Name;

        static T Load<T>() where T : class
        {
            var s = PlayerPrefs.GetString(KeyOf<T>(), null);
            if (string.IsNullOrEmpty(s)) return null;
            try { return JsonUtility.FromJson<T>(Decrypt(s)); }
            catch (Exception e) { Debug.LogError($"[SaveStore] {KeyOf<T>()} unreadable: {e.Message}"); return null; }
        }

        static void Save<T>(T value) => PlayerPrefs.SetString(KeyOf<T>(), Encrypt(JsonUtility.ToJson(value)));

        static Aes NewAes()
        {
            var aes = Aes.Create();
            aes.KeySize = 256; aes.Key = Key; aes.IV = IV;
            aes.Mode = CipherMode.CBC; aes.Padding = PaddingMode.Zeros;
            return aes;
        }

        public static string Encrypt(string json)
        {
            using var aes = NewAes();
            var data = Encoding.UTF8.GetBytes(json);
            return Convert.ToBase64String(aes.CreateEncryptor().TransformFinalBlock(data, 0, data.Length));
        }

        public static string Decrypt(string value)
        {
            if (value.Contains("%")) value = Uri.UnescapeDataString(value); // pasted from an Android XML
            using var aes = NewAes();
            var raw = Convert.FromBase64String(value);
            return Encoding.UTF8.GetString(aes.CreateDecryptor().TransformFinalBlock(raw, 0, raw.Length)).TrimEnd('\0');
        }

        // A new save has one QuestData per quest id (index 0 unused) and one SetListData per setlist,
        // as Android's save shows (46 quests, 7 setlists).
        static QuestSaveData Normalize(QuestSaveData q)
        {
            q ??= new QuestSaveData();
            int maxId = 0;
            foreach (var id in GameData.Quests.Keys) maxId = Mathf.Max(maxId, id);
            q.QuestDatas = Grow(q.QuestDatas, maxId + 1, () => new QuestData
            {
                MissionAchievement = new int[3], ActorIdsList = new string[0],
                CustomizeFactorUnlock = new bool[0], CustomizeFactorFirstPlayed = new bool[0],
            });
            q.SetListDatas = Grow(q.SetListDatas, 7, () => new SetListData());
            return q;
        }

        static T[] Grow<T>(T[] a, int n, Func<T> make)
        {
            a ??= new T[0];
            if (a.Length >= n) return a;
            var b = new T[n];
            Array.Copy(a, b, a.Length);
            for (int i = a.Length; i < n; i++) b[i] = make();
            return b;
        }
    }
}
