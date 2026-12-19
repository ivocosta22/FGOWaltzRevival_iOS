using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DG.Tweening;
using Dress.PasvSkill;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class TextEffectPointUITensionRatio : MonoBehaviour
	{
		[Serializable]
		private class TextSet
		{
			public Text TensionText;

			public Text TensionText2;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CActivate_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TextEffectPointUITensionRatio _003C_003E4__this;

			public int ratio;

			public PasvSkillSetting.PasvSkillType skillType;

			public NoteJudge judge;

			public List<PasvSkillSetting.PasvSkillType> pasvActiveList;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private TextSet[] texts;

		[SerializeField]
		private GameObject zoomRoot;

		[SerializeField]
		private float[] zoomAssessment;

		[SerializeField]
		private float cutWidthSize;

		[SerializeField]
		private float buffAnimDelay;

		[SerializeField]
		private float buffAnimSpeed;

		[SerializeField]
		private float buffFadeAnimSpeed;

		[SerializeField]
		private Vector3 resetLocalDefPos;

		[SerializeField]
		private BufIconPasvSkill bufIcon;

		private List<BufIconPasvSkill> iconStack;

		private const int stackCount = 6;

		[SerializeField]
		private DOTweenAnimation[] anims;

		[SerializeField]
		private DOTweenAnimation hideAnims;

		[SerializeField]
		private CanvasGroup hideCanvas;

		private bool pause;

		public bool IsShow;

		private int preRatio;

		private Sequence mySequence;

		private void Awake()
		{
		}

		public UniTask Activate(int ratio, List<PasvSkillSetting.PasvSkillType> pasvActiveList, NoteJudge judge, PasvSkillSetting.PasvSkillType skillType)
		{
			return default(UniTask);
		}

		private void ChangeShowText(TextSet textSet, bool isShow)
		{
		}

		private void ChangeAlphaText(Text text, bool isShow)
		{
		}

		public void Show()
		{
		}

		public void Hide(bool immediate = false)
		{
		}

		private void PasvIconActiveChange(List<PasvSkillSetting.PasvSkillType> pasvActiveList, float xofs)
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
