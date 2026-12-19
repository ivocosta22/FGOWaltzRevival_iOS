using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DG.Tweening;
using Dress.PasvSkill;
using Dress.Scenes.Dance.Notes;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class TextEffectTensionRatio : MonoBehaviour
	{
		[Serializable]
		private class TextSet
		{
			public Text TensionText;

			public Text PerText;

			public Text TensionText2;

			public Text PerText2;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CActivate_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TextEffectTensionRatio _003C_003E4__this;

			public NoteBase noteBase;

			public PasvSkillSetting.PasvSkillType skillType;

			public int ratio;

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
		private Transform textPerTrans;

		[SerializeField]
		private Transform text2PerTrans;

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

		private Vector3 posTmp;

		[SerializeField]
		private BufIconPasvSkill bufIcon;

		private List<BufIconPasvSkill> iconStack;

		private const int stackCount = 6;

		[SerializeField]
		private DOTweenAnimation[] anims;

		private bool pause;

		[SerializeField]
		private float plusPosY;

		private Sequence mySequence;

		private void Awake()
		{
		}

		public UniTask Activate(NoteBase noteBase, int ratio, List<PasvSkillSetting.PasvSkillType> pasvActiveList, NoteJudge judge, PasvSkillSetting.PasvSkillType skillType)
		{
			return default(UniTask);
		}

		private void ChangeShowText(TextSet textSet, bool isShow)
		{
		}

		private void ChangeAlphaText(Text text, bool isShow)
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
