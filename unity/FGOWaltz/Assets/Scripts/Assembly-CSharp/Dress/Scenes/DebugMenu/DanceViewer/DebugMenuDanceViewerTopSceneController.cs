using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.SceneManagement;
using Dress.Scenes.DebugMenu.Common;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.DanceViewer
{
	public class DebugMenuDanceViewerTopSceneController : SceneController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CAwake_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuDanceViewerTopSceneController _003C_003E4__this;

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
		private struct _003C_003CAwake_003Eb__25_1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuDanceViewerTopSceneController _003C_003E4__this;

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
		private DebugAssetList debugAssetList;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Button submitButton;

		[SerializeField]
		private Dropdown songDropdown;

		[SerializeField]
		private Dropdown charaDropdown;

		[SerializeField]
		private Dropdown mapDropdown;

		[SerializeField]
		private Dropdown cameraDropdown;

		[SerializeField]
		private Toggle loopToggle;

		[SerializeField]
		private Toggle gridToggle;

		[SerializeField]
		private Toggle headAdjustPosToggle;

		private static int songSelect;

		private static int charaSelect;

		private static int mapSelect;

		private static int cameraSelect;

		private static bool loopEnabled;

		private static bool gridEnabled;

		private static bool headAdjustPosEnabled;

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

		private void Awake()
		{
		}
	}
}
