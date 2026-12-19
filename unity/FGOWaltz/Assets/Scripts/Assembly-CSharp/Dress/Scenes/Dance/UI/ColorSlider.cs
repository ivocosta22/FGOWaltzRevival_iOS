using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class ColorSlider : MonoBehaviour
	{
		[SerializeField]
		private Image back;

		[SerializeField]
		private Image fill;

		public float minValue;

		public float maxValue;

		public float value
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void SetColor(Color fillColor, Color backColor)
		{
		}
	}
}
