using System.Collections.Generic;
using UnityEngine;

namespace Dress.Scenes.Dance.Effects
{
	public class PasvSkillEffectParentController
	{
		private int showCount;

		private float destroyTime;

		private const float destroyTimeBuf = 0.6f;

		private List<PasvSkillEffectController> ctrs;

		public float DestroyTime
		{
			get
			{
				return 0f;
			}
		}

		public PasvSkillEffectParentController(List<PasvSkillEffectController> ctrs)
		{
		}

		public bool IsShow()
		{
			return false;
		}

		public float Show()
		{
			return 0f;
		}

		public void Hide()
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public void LateUpdate()
		{
		}

		public void ChangeTargetTrans(int index, Dictionary<string, Transform> targets)
		{
		}

		public List<string> GetFollowTargetNames()
		{
			return null;
		}
	}
}
