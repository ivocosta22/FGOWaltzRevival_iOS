using System;
using UnityEngine;

namespace Dress.Core.Sound
{
	public class BgmSetting : MonoBehaviour
	{
		[Serializable]
		public class BgmSettingData
		{
			public BgmConstants id;

			public SoundResourceType resourceType;

			public string path;
		}

		[SerializeField]
		public string BuiltInCpk;

		[SerializeField]
		public string Release0Cpk;

		[SerializeField]
		public string Release1Cpk;

		[SerializeField]
		public string Release2Cpk;

		[SerializeField]
		private BgmSettingData[] list;

		private static BgmSetting instance;

		public static BgmSetting Instance
		{
			get
			{
				return null;
			}
		}

		public static void Initialize(GameObject prefab)
		{
		}

		public static BgmSettingData GetData(BgmConstants id)
		{
			return null;
		}
	}
}
