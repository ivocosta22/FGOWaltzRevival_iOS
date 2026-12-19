using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Common
{
	[ExecuteInEditMode]
	public class GraphicColorTracker : MonoBehaviour
	{
		private enum TrackingMode
		{
			Rgba = 0,
			Alpha = 1
		}

		private Graphic targetGraphic;

		[SerializeField]
		private TrackingMode trackingMode;

		[SerializeField]
		private Graphic trackingGraphic;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
