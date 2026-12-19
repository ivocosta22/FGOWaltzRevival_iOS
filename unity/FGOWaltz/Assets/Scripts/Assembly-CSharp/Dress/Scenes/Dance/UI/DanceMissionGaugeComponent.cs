using Dress.Core.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class DanceMissionGaugeComponent : MonoBehaviour
	{
		[SerializeField]
		private Sprite tensionBg;

		[SerializeField]
		private Sprite tensionGauge1;

		[SerializeField]
		private Sprite tensionGauge2;

		[SerializeField]
		private Sprite tensionGauge3;

		[SerializeField]
		private Sprite perfectBg;

		[SerializeField]
		private Sprite perfectGauge1;

		[SerializeField]
		private Sprite perfectGauge2;

		[SerializeField]
		private Sprite perfectGauge3;

		[SerializeField]
		private Sprite comboBg;

		[SerializeField]
		private Sprite comboGauge1;

		[SerializeField]
		private Sprite comboGauge2;

		[SerializeField]
		private Sprite comboGauge3;

		[SerializeField]
		private Image back;

		[SerializeField]
		private Image gauge1;

		[SerializeField]
		private Image mask1;

		[SerializeField]
		private Image gauge2;

		[SerializeField]
		private Image mask2;

		[SerializeField]
		private Image gauge3;

		[SerializeField]
		private Image mask3;

		[SerializeField]
		private int gageImageWidth;

		[SerializeField]
		private int maskWBuf;

		private float gageInWidth;

		public void Initialize(MissionType mtype)
		{
		}

		public void SetValue(int gauge, float value)
		{
		}

		private void ChangeSprite(MissionType mtype)
		{
		}
	}
}
