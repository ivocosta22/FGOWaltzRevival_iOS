using UnityEngine;

namespace Dress.Core
{
	[CreateAssetMenu]
	public class GlobalControllerDataset : ScriptableObject
	{
		[SerializeField]
		public GameObject criWareManagerPrefab;

		[SerializeField]
		public GameObject metapsAnalyticsPrefab;

		[SerializeField]
		public GameObject graphicSettingPrefab;

		[SerializeField]
		public GameObject bgmSettingPrefab;

		[SerializeField]
		public GameObject seSettingPrefab;

		[SerializeField]
		public GameObject songSettingPrefab;

		[SerializeField]
		public GameObject gestureEffectPrefab;

		[SerializeField]
		public GameObject blockInputCanvasPrefab;

		[SerializeField]
		public GameObject loadingBlackPrefab;

		[SerializeField]
		public GameObject loadingWhitePrefab;

		[SerializeField]
		public GameObject loadingWithLyricsPrefab;

		[SerializeField]
		public GameObject loadingWithScenarioPrefab;

		[SerializeField]
		public GameObject homeMenuBarPrefab;

		[SerializeField]
		public GameObject inputBlockerPrefab;

		[SerializeField]
		public GameObject clearBlockerPrefab;

		[SerializeField]
		public GameObject darkBlockerPrefab;

		[SerializeField]
		public GameObject androidEscapePrefab;
	}
}
