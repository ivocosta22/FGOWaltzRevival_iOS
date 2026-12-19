using System;
using UnityEngine;

namespace Dress.Core.Sound
{
	public class SongSetting : MonoBehaviour
	{
		[Serializable]
		public class SongSettingData
		{
			public SongConstants id;

			public SongType type;

			public SoundResourceType resourceType;

			public string path;
		}

		[SerializeField]
		private SongSettingData[] list;

		private static SongSetting instance;

		public static void Initialize(GameObject prefab)
		{
		}

		public static SongSettingData GetData(SongConstants id, SongType type)
		{
			return null;
		}
	}
}
