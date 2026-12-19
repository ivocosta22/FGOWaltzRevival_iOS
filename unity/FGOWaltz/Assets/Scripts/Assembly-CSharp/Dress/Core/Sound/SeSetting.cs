using System;
using UnityEngine;

namespace Dress.Core.Sound
{
	public class SeSetting : MonoBehaviour
	{
		[Serializable]
		public class SeSettingData
		{
			public SeConstants id;

			public SoundResourceType resourceType;

			public string path;

			public SePriorityGroup priorityGroup;

			public bool notOverlap;
		}

		[SerializeField]
		public string[] BuiltInCpk;

		[SerializeField]
		public string[] Release0Cpk;

		[SerializeField]
		public string[] Release1Cpk;

		[SerializeField]
		public string[] Release2Cpk;

		[SerializeField]
		private SeSettingData[] list;

		private static SeSetting instance;

		public static SeSetting Instance
		{
			get
			{
				return null;
			}
		}

		public static void Initialize(GameObject prefab)
		{
		}

		public static SeSettingData GetData(SeConstants id)
		{
			return null;
		}
	}
}
