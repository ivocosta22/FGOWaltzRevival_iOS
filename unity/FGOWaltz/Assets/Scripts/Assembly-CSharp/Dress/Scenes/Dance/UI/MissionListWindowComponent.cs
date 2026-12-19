using UnityEngine;

namespace Dress.Scenes.Dance.UI
{
	public class MissionListWindowComponent : MonoBehaviour
	{
		[SerializeField]
		private GameObject missionListContent;

		[SerializeField]
		private MissionItemComponent missionItem;

		public void Setup(int[] param)
		{
		}
	}
}
