using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core;
using Dress.Core.Graphics;
using Dress.Scenes.Dance.Phase;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.DanceViewer
{
	public class DebugMenuDanceViewerDancePhasePlay : DancePhasePlayBase
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlay_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuDanceViewerDancePhasePlay _003C_003E4__this;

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
		private struct _003CInitialize_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuDanceViewerDancePhasePlay _003C_003E4__this;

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
		private struct _003C_003CInitialize_003Eb__19_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuDanceViewerDancePhasePlay _003C_003E4__this;

			public int frame;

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
		private Button pauseButton;

		[SerializeField]
		private DebugSongTimePanelController songTimePanelController;

		[SerializeField]
		private DebugSongPausePanelController songPausePanelController;

		[SerializeField]
		private Button panelVisibleButton;

		[SerializeField]
		private Transform headPosOrgTransform;

		[SerializeField]
		private Transform headPosAdjTransform;

		[SerializeField]
		private DancePhasePlayTensionUpScene.EffectData[] tensionUpEffects;

		private bool loopEnabled;

		private GameObject particleRootObject;

		private GameObject lightRootObject;

		private CameraWorker cameraWorker;

		private CustomPostProcessSetting mainPPSettingBackup;

		private CustomPostProcessSetting mapPPSettingBackup;

		private Vector3 headPosOrgPosition;

		private Vector3 headPosAdjPosition;

		public void SetLoop(bool enabled)
		{
		}

		private void Awake()
		{
		}

		public override UniTask Play()
		{
			return default(UniTask);
		}

		private void Update()
		{
		}

		public override UniTask Initialize()
		{
			return default(UniTask);
		}

		public override void Dispose()
		{
		}

		public override void UpdateCamera(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		private void SetPostProcessSetting(DancePhasePlayTensionUpScene.EffectData effectData)
		{
		}

		private void ResetPostProcessSetting()
		{
		}
	}
}
