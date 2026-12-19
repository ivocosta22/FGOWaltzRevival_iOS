using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Network;
using Dress.Core.SceneManagement;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Title
{
	public class VersionCheckSceneController : SceneController
	{
		private enum State
		{
			VERSION_CHECK = 0,
			DOWNLOAD_CHECK = 1,
			DOWNLOAD = 2,
			EXIT = 3,
			EXIT_TITLE = 4,
			EXIT_RETRY = 5
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CProcess_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public VersionCheckSceneController _003C_003E4__this;

			private State _003Cstate_003E5__2;

			private UniTask<int>.Awaiter _003C_003Eu__1;

			private UniTask<State>.Awaiter _003C_003Eu__2;

			private UniTask.Awaiter _003C_003Eu__3;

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
		private struct _003CProcessVersionCheck_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<State> _003C_003Et__builder;

			public VersionCheckSceneController _003C_003E4__this;

			private VersionCheckRequester _003Cverchk_003E5__2;

			private int _003CretryCount_003E5__3;

			private UniTask<VersionCheckData>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private UniTask<int>.Awaiter _003C_003Eu__3;

			private UniTask<Vuforia.VuforiaUnity.InitError>.Awaiter _003C_003Eu__4;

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
		private struct _003CProcessDownloadCheck_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<State> _003C_003Et__builder;

			public VersionCheckSceneController _003C_003E4__this;

			private UniTask<bool> _003Ctask_003E5__2;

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
		private struct _003CProcessDownload_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<State> _003C_003Et__builder;

			public VersionCheckSceneController _003C_003E4__this;

			private UniTask<bool> _003Ctask_003E5__2;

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
		private GameObject progressBarObject;

		[SerializeField]
		private Image progressGageImage;

		[SerializeField]
		private TextMeshProUGUI progressText;

		public static string[] AttentionStrings;

		private VersionCheckData versionCheckData;

		private ResourceDownloader resourceDownloader;

		private bool onEnter;

		public override SceneHandle SceneHandle
		{
			get
			{
				return SceneHandle.DebugMenuTop;
			}
		}

		public override HeaderKind HeaderKind
		{
			get
			{
				return HeaderKind.None;
			}
		}

		public override FooterKind FooterKind
		{
			get
			{
				return FooterKind.None;
			}
		}

		public override int ScreenNameId
		{
			get
			{
				return 0;
			}
		}

		public override IBgmOperator BgmOperator
		{
			get
			{
				return null;
			}
		}

		internal override void OnEnterScene()
		{
		}

		internal override UniTask OnCreateScene()
		{
			return default(UniTask);
		}

		internal override UniTask OnDestroyScene()
		{
			return default(UniTask);
		}

		private UniTask Process()
		{
			return default(UniTask);
		}

		private void ChangeHomeSceneAndForget()
		{
		}

		private UniTask<State> ProcessVersionCheck()
		{
			return default(UniTask<State>);
		}

		private UniTask<State> ProcessDownloadCheck()
		{
			return default(UniTask<State>);
		}

		private UniTask<State> ProcessDownload()
		{
			return default(UniTask<State>);
		}

		private void UpdateProgressBar(float progress)
		{
		}

		private int CompareVersion(string v1, string v2)
		{
			return 0;
		}

		protected bool UserAuthorizationWebCamCheck()
		{
			return false;
		}
	}
}
