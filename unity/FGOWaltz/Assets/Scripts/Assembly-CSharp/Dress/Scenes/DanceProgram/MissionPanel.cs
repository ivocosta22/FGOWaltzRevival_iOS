using Dress.Core.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class MissionPanel : MonoBehaviour
	{
		[SerializeField]
		private Sprite tensionBg;

		[SerializeField]
		private Sprite tensionGauge1;

		[SerializeField]
		private Sprite tensionGauge2;

		[SerializeField]
		private Sprite perfectBg;

		[SerializeField]
		private Sprite perfectGauge1;

		[SerializeField]
		private Sprite perfectGauge2;

		[SerializeField]
		private Sprite comboBg;

		[SerializeField]
		private Sprite comboGauge1;

		[SerializeField]
		private Sprite comboGauge2;

		[Space]
		[SerializeField]
		private TextMeshProUGUI missionText;

		[SerializeField]
		private TextMeshProUGUI rewardText;

		[SerializeField]
		private TextMeshProUGUI achievementText;

		[SerializeField]
		private Image achievementGaugeBack;

		[SerializeField]
		private Image achievementGauge1;

		[SerializeField]
		private Image achievementGaugeMask1;

		[SerializeField]
		private Image achievementGauge2;

		[SerializeField]
		private Image achievementGaugeMask2;

		[SerializeField]
		private GameObject noObject;

		[SerializeField]
		private TextMeshProUGUI missionNo;

		[SerializeField]
		private GameObject newRecordObject;

		[SerializeField]
		private GameObject getObject;

		[SerializeField]
		private Image bgImage;

		[SerializeField]
		private Sprite bgSprite1;

		[SerializeField]
		private Sprite bgSprite2;

		[SerializeField]
		private Color textColor1;

		[SerializeField]
		private Color textColor2;

		public void Initialize(QuestMissionData data, int num, int no, bool newRecord = false, bool updateProc = false)
		{
		}

		public void Reset()
		{
		}

		private void ChangeSprite(int no)
		{
		}
	}
}
