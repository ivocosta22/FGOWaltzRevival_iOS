using UnityEngine;
using UnityEngine.Timeline;

namespace Dress.Scenes.Dance
{
	[CreateAssetMenu]
	public class DanceStartSetting : ScriptableObject
	{
		[SerializeField]
		public TimelineAsset[] timeline;

		[SerializeField]
		public DanceHeadPositionList headPositionList;

		[SerializeField]
		public int frame;
	}
}
