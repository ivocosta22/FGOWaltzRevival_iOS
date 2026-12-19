using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Graphics.ScreenEffect;
using Dress.Scenes.Dance.UI;
using Dress.Scenes.DanceProgram;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhasePlayPause : MonoBehaviour, IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayPause _003C_003E4__this;

			public DancePhasePlay phase;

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
		private struct _003CResumeProcess_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DancePhasePlayPause _003C_003E4__this;

			public bool skipChangeSongStatus;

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

		[SerializeField]
		private GameObject canvasObject;

		[SerializeField]
		private Button pauseButton;

		[SerializeField]
		private GameObject pausePanelObject;

		[SerializeField]
		private Button resumeButton;

		[SerializeField]
		private Button resetButton;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private InfoPanelComponent infoPanel;

		private QuestInfoWindow questInfoWindow;

		[SerializeField]
		private ScreenEffectBlur screenEffectBlur;

		private const int screenEffectBlurFrame = 1;

		[SerializeField]
		private Image pauseBackImg;

		private int pauseBackImgIndex;

		private DancePhasePlay dancePlayPhase;

		private bool isPauseWait;

		private bool isTimelinePlaying;

		private DanceUICanvasController.UIState preUIState;

		private float preAlpha;

		private DancePhasePlay.State nowState;

		private bool isButtonEnable;

		private bool isCancelButtonEnable;

		public ScreenEffectBlur EffectBlur
		{
			get
			{
				return null;
			}
		}

		public bool isPaused { get; private set; }

		public UniTask Initialize(DancePhasePlay phase)
		{
			return default(UniTask);
		}

		public void Dispose()
		{
		}

		private void Update()
		{
		}

		private void PauseWorld(bool isPause, bool skipChangeSongStatus = false)
		{
		}

		private void PauseProcess(bool skipChangeSongStatus)
		{
		}

		private void ResumeProcess(bool skipChangeSongStatus)
		{
		}

		public void SetButtonActive(bool active)
		{
		}

		public void SetTimelinePlaying(bool playing)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
