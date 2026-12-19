using UnityEngine;
using UnityEngine.Events;

namespace Dress.Scenes.Dance.Phase
{
	public class DressARTrackableEventHandler : DefaultTrackableEventHandler
	{
		[SerializeField]
		private UnityEvent onFound;

		[SerializeField]
		private UnityEvent onLost;

		protected override void OnTrackingFound()
		{
		}

		protected override void OnTrackingLost()
		{
		}
	}
}
