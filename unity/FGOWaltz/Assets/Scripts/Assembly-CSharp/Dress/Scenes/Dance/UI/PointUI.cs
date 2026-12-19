using System;
using Dress.Core.Data;
using Dress.Scenes.Dance.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class PointUI : MonoBehaviour
	{
		public enum Parts
		{
			TENSION = 0,
			PERFECT = 1,
			COMBO = 2,
			ALL = 3
		}

		[SerializeField]
		private GameObject[] tensionObjs;

		[SerializeField]
		private Text tensionText;

		[SerializeField]
		private DanceMissionGaugeComponent tensionGauge;

		[SerializeField]
		private GameObject[] perfectObjs;

		[SerializeField]
		private Text perfectText;

		[SerializeField]
		private Text perfectTargetText;

		[SerializeField]
		private DanceMissionGaugeComponent perfectGauge;

		[SerializeField]
		private CanvasGroup perfectBase1;

		[SerializeField]
		private Text perfectText2;

		[SerializeField]
		private CanvasGroup perfectBase2;

		[SerializeField]
		private GameObject[] comboObjs;

		[SerializeField]
		private Text comboText;

		[SerializeField]
		private DanceMissionGaugeComponent comboGauge;

		[SerializeField]
		private ParticleSystem tensionPerticle;

		[SerializeField]
		private ParticleSystem perfectPerticle;

		[SerializeField]
		private ParticleSystem comboPerticle;

		private CanvasGroup[] tensionCanvasGroups;

		private CanvasGroup[] perfectCanvasGroups;

		private CanvasGroup[] comboCanvasGroups;

		private int tensionPerticleCheck;

		private int perfectPerticleCheck;

		private int comboPerticleCheck;

		private PointModel pointModel;

		private QuestMissionData[] missionData;

		private int perfectCount;

		private int[] tensionGaugeValue;

		private int[] perfectGaugeValue;

		private int[] comboGaugeValue;

		private bool isTensionGaugeHide;

		private bool isPerfectEffectPause;

		public int PerfectCount
		{
			get
			{
				return 0;
			}
		}

		public void Initialize(QuestMissionData[] mission, PointModel point, int perfectCount)
		{
		}

		public void ChangePerfectPoint(int perfectCount)
		{
		}

		public void SetActive(bool active)
		{
		}

		private void Update()
		{
		}

		private void OnChangedTension(int x)
		{
		}

		private void OnChangedTensionLevel(int x)
		{
		}

		private void OnChangedPerfect(int x)
		{
		}

		private void OnChangedTotalPerfect(int x)
		{
		}

		private void PerfectMissionEffectCheck(int gauge, float amount)
		{
		}

		public void PausePerfectCheck(bool value)
		{
		}

		public void ForcePerfectEffectCheck(int x)
		{
		}

		private void OnChangedCombo(int x)
		{
		}

		private void OnChangedMaxCombo(int x)
		{
		}

		private void LapGauge(int x, int[] pointValue, DanceMissionGaugeComponent gauge, Action<int, float> pointCheck)
		{
		}

		public void SetVisibleParts(Parts parts, bool show)
		{
		}

		public void SetVisibleTensionGauge(bool show)
		{
		}

		public void SetCanvasGroupAlpha(Parts parts, float alpha)
		{
		}

		public float GetNowAlpha(Parts parts)
		{
			return 0f;
		}

		private int GetMissionBorder(MissionType type, bool second)
		{
			return 0;
		}

		public void ChangePerfectBase(int index)
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}
	}
}
