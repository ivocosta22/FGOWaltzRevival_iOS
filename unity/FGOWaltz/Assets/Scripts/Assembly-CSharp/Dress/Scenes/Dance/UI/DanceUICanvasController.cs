using System.Collections.Generic;
using Dress.Scenes.Tutorial;
using UnityEngine;

namespace Dress.Scenes.Dance.UI
{
	public class DanceUICanvasController : MonoBehaviour
	{
		private enum UIType
		{
			TENTION = 0,
			TENTION_COMBO_PERFECT = 1,
			TENSION_COMBO_PERFECT_SKILL = 2,
			TENSION_COMBO_PERFECT_SKILL_TRICK = 3,
			ALL = 4
		}

		public enum UIState
		{
			UIDisplay = 0,
			UITensionup = 1,
			UIDressSkill = 2
		}

		private class CanvasSet
		{
			public CanvasGroup Group;

			public bool DefultRayHit;

			public CanvasSet(CanvasGroup group, bool def)
			{
			}
		}

		[SerializeField]
		private PointUI pointUI;

		[SerializeField]
		private CanvasGroup skillBtnCanvasGroup;

		[SerializeField]
		private CanvasGroup trickSkillCommondCanvasGroup;

		[SerializeField]
		private CanvasGroup trickSkillInfoCanvasGroup;

		private TutorialCommon.TutorialDanceStep nowType;

		private List<CanvasSet> targets;

		private List<bool> targetsLaycastDefs;

		private List<PointUI.Parts> targetParts;

		public void SetUIType(bool isCleared)
		{
		}

		public void AlphaChange(float alpha)
		{
		}

		public void AlphaChange(UIState state, float alpha)
		{
		}

		public float GetNowUIAlpha(UIState state)
		{
			return 0f;
		}
	}
}
