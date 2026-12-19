using System;
using Dress.Core.Common;
using Dress.Core.Input;
using Dress.Scenes.Dance.Phase;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class DanceTrickSkillInfoUI : MonoBehaviour
	{
		[Serializable]
		private class DanceTrickSkillInfoUIParts
		{
			private enum State
			{
				NONE = 0,
				DEFULT = 1,
				ACTIVE = 2,
				RECHARGE = 3
			}

			[SerializeField]
			private Image charaIconImage;

			[SerializeField]
			private Image activeImage;

			[SerializeField]
			private Image activeImage2;

			[SerializeField]
			private Image rechargeImage;

			[SerializeField]
			private Text countText;

			[SerializeField]
			private GameObject activeObj;

			[SerializeField]
			private ParticleSystem particle;

			[SerializeField]
			private Image arrow;

			[SerializeField]
			private Image arrowDark;

			private State nowState;

			private int endFrame;

			private int startFrame;

			private int comboCount;

			private int rechargeCombo;

			private int oneBeatFrame;

			private Action effectDelayAction;

			public void Initialize(int bpm, string actorId)
			{
			}

			public bool Active(int startFrame, int endFrame, int rechargeCombo)
			{
				return false;
			}

			public void Update(int frame, bool isEffect)
			{
			}

			private void ActiveUpdate(int nowFrame)
			{
			}

			private void RechargeUpdate(bool isEffect)
			{
			}

			public void AddCombo(int num = 1)
			{
			}

			public bool IsActive()
			{
				return false;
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
		}

		[SerializeField]
		private DanceTrickSkillInfoUIParts upArrow;

		[SerializeField]
		private DanceTrickSkillInfoUIParts leftArrow;

		[SerializeField]
		private DanceTrickSkillInfoUIParts rightArrow;

		private DancePhasePlay phase;

		private FrameProvider frameProvider;

		private int pauseFrame;

		private int pauseTmpFrame;

		private bool pasvPause;

		private CanvasGroup canvasGroup;

		private void Awake()
		{
		}

		public void Initialize(DancePhasePlay phase, FrameProvider frameProvider, int bpm, bool[] actives, string[] actorIDs)
		{
		}

		public void Active(InputDirection direction, int endFrame, int rechargeCombo)
		{
		}

		public void Active(DanceTrickDir arrow, int endFrame, int rechargeCombo)
		{
		}

		public bool IsActive(InputDirection direction)
		{
			return false;
		}

		private DanceTrickDir ConvertDirection(InputDirection direction)
		{
			return DanceTrickDir.UP;
		}

		public void AddCombo(int num = 1)
		{
		}

		private DanceTrickSkillInfoUIParts GetUI(DanceTrickDir arrow)
		{
			return null;
		}

		public void UIVisible(bool visible)
		{
		}

		public void PasvPause()
		{
		}

		public void Pause()
		{
		}

		public void PasvResume()
		{
		}

		public void Resume()
		{
		}
	}
}
