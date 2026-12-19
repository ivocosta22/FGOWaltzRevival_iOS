using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Scenes.Dance.Phase;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.AR
{
	public class ARUIController : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ARUIController _003C_003E4__this;

			public DancePhaseAR phase;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWhiteFade_003Ed__40 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public float alpha;

			public ARUIController _003C_003E4__this;

			public float duration;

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
		private Button arBackButton;

		[SerializeField]
		private Button arStepBackButton;

		[SerializeField]
		private Button arDecisionButton;

		[SerializeField]
		private Button arResetZoomButton;

		[SerializeField]
		private GameObject[] arStep;

		[SerializeField]
		private TextMeshProUGUI arText;

		[SerializeField]
		private GameObject arUIRoot;

		[SerializeField]
		private GameObject arOutOfScope;

		[SerializeField]
		private GameObject arNavi;

		[SerializeField]
		private string arInfo1;

		[SerializeField]
		private string arInfo2;

		[SerializeField]
		private string arInfo3;

		[SerializeField]
		private CanvasGroup whiteCanvasGroup;

		[SerializeField]
		private CanvasGroup charaWhiteCanvasGroup;

		[SerializeField]
		private TextMeshProUGUI debugText;

		public GameObject PauseBlack;

		private float speed;

		private Animator[] animators;

		private DancePhaseAR phase;

		public bool IsCharaWhite;

		private Action charaFadeCallback;

		public Button ArBackButton
		{
			get
			{
				return null;
			}
		}

		public Button ArStepBackButton
		{
			get
			{
				return null;
			}
		}

		public Button ArDecisionButton
		{
			get
			{
				return null;
			}
		}

		public Button ArResetZoomButton
		{
			get
			{
				return null;
			}
		}

		public GameObject[] ArStep
		{
			get
			{
				return null;
			}
		}

		public TextMeshProUGUI ArText
		{
			get
			{
				return null;
			}
		}

		public GameObject ArUIRoot
		{
			get
			{
				return null;
			}
		}

		public GameObject ArOutOfScope
		{
			get
			{
				return null;
			}
		}

		private void Update()
		{
		}

		public UniTask Initialize(DancePhaseAR phase)
		{
			return default(UniTask);
		}

		public void ChangeArPhaseInfo(DancePhaseAR.ARPhase arPhase)
		{
		}

		public UniTask WhiteFade(float alpha, float duration)
		{
			return default(UniTask);
		}

		public void CharaFadeSet(bool isActive, Action fadeEndCallback)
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
