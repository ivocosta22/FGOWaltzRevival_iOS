using UnityEngine;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhaseResultComponent : DancePhaseBase
	{
		[SerializeField]
		public GameObject dark;

		[SerializeField]
		public GameObject finish;

		[SerializeField]
		public DancePhaseResultReward reward;

		[SerializeField]
		public GameObject wipe;
	}
}
