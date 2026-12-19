using System;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.Common
{
	public class DebugAssetList : MonoBehaviour
	{
		[Serializable]
		public class DebugAssetData
		{
			public string name;

			public string assetName;

			public override string ToString()
			{
				return null;
			}
		}

		[SerializeField]
		private DebugAssetData[] actors;

		[SerializeField]
		private DebugAssetData[] maps;

		[SerializeField]
		private DebugAssetData[] dances;

		[SerializeField]
		private DebugAssetData[] scenario;

		public DebugAssetData[] Actors
		{
			get
			{
				return null;
			}
		}

		public DebugAssetData[] Maps
		{
			get
			{
				return null;
			}
		}

		public DebugAssetData[] Dances
		{
			get
			{
				return null;
			}
		}

		public DebugAssetData[] Scenario
		{
			get
			{
				return null;
			}
		}

		public static void SetDropdownOptions(DebugAssetData[] data, Dropdown dropdown, string firstOption = null, int defaultValue = 0)
		{
		}
	}
}
