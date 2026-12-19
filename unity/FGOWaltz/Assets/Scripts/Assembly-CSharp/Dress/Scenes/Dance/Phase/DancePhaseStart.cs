using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Dress.Character;
using Dress.Core.Common;
using Dress.Core.Graphics.ScreenEffect;
using Dress.Scenes.Dance.UI;
using Dress.Scenes.Tutorial;
using Dress.UI.Modal;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhaseStart : DancePhaseBase
	{
		public enum TUTORIAL
		{
			NONE = 0,
			TUTORIAL1 = 1,
			TUTORIAL3 = 2,
			TUTORIAL4 = 3,
			TUTORIAL5 = 4
		}

		private enum State
		{
			NONE = 0,
			START_ENTER = 1,
			START_WAIT = 2,
			BRIDGE = 3,
			EXIT = 4
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseStart _003C_003E4__this;

			private UniTask<DanceStartSetting>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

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
		private struct _003CPlay_003Ed__32 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseStart _003C_003E4__this;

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
		private struct _003CPlayStartEnter_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseStart _003C_003E4__this;

			private bool _003CanimWait_003E5__2;

			private UniTask<int>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass35_0
		{
			public bool fadeWait;

			public DancePhaseStart _003C_003E4__this;

			internal void _003CPlayStartWait_003Eb__0()
			{
			}

			internal void _003CPlayStartWait_003Eb__1(long _)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlayStartWait_003Ed__35 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseStart _003C_003E4__this;

			private _003C_003Ec__DisplayClass35_0 _003C_003E8__1;

			private Animation _003CstartButtonAnim_003E5__2;

			private UniTask<int>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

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
		private struct _003CReShowTutoDialog_003Ed__36 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseStart _003C_003E4__this;

			public TutorialConstants startPage;

			public TutorialConstants endPage;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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
		private struct _003CPlayBridge_003Ed__37 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseStart _003C_003E4__this;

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
		private struct _003CCreateMasterHand_003Ed__40 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public bool isFemale;

			public DancePhaseStart _003C_003E4__this;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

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
		private struct _003C_003CInitialize_003Eb__30_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DancePhaseStart _003C_003E4__this;

			private UniTask<HomeModalLayerController<int>>.Awaiter _003C_003Eu__1;

			private ModalLayerController<int> _003C_003E7__wrap1;

			private CancellationTokenSource _003C_003E7__wrap2;

			private UniTask.Awaiter _003C_003Eu__2;

			private UniTask<int>.Awaiter _003C_003Eu__3;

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
		private DancePhasePlay dancePhasePlay;

		[SerializeField]
		private DanceCameraController normalCameraController;

		[SerializeField]
		private Button startButton;

		[SerializeField]
		private Button gameOptionButton;

		[SerializeField]
		private ScreenEffectCrossFade crossFade;

		[SerializeField]
		private Button fullScreenTapButton;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private float uiFadeinSpeed;

		[SerializeField]
		private InfoPanelComponent infoPanel;

		private GameObject masterHand;

		private IKAttachController ikAttachController;

		private Vector3 masterHandPosition;

		private DancePhaseStartStep step;

		private bool skipAdmission;

		private AutoIdle autoIdleComponent;

		[SerializeField]
		private DancePhasePlay playComponent;

		[SerializeField]
		private DanceUICanvasController uiController;

		[SerializeField]
		private DancePhasePlayPause pauseComponent;

		private DanceStartSetting startSetting;

		private float startTime;

		private int nowFrame;

		private FrameSubscriber charaSubscriber;

		private FrameSubscriber cameraSubscriber;

		private FrameSubscriber masterSubscriber;

		private ModalLayerController<int> optionDialog;

		private bool isOpenOption;

		private State state;

		private Vector3 headPosAdj;

		public override UniTask Initialize()
		{
			return default(UniTask);
		}

		private void InitializeStep()
		{
		}

		public override UniTask Play()
		{
			return default(UniTask);
		}

		public UniTask PlayStartEnter()
		{
			return default(UniTask);
		}

		private void Update()
		{
		}

		public UniTask PlayStartWait()
		{
			return default(UniTask);
		}

		private UniTask ReShowTutoDialog(TutorialConstants startPage, TutorialConstants endPage)
		{
			return default(UniTask);
		}

		public UniTask PlayBridge()
		{
			return default(UniTask);
		}

		public override void UpdateCamera(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		public override void Dispose()
		{
		}

		private UniTask CreateMasterHand(bool isFemale)
		{
			return default(UniTask);
		}

		private void ReleaseMasterHand()
		{
		}
	}
}
