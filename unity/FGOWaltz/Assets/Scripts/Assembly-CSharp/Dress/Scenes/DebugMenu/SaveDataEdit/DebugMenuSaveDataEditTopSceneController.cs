using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.SceneManagement;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.SaveDataEdit
{
	public class DebugMenuSaveDataEditTopSceneController : SceneController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnCreateScene_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuSaveDataEditTopSceneController _003C_003E4__this;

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
		private Button backButton;

		[SerializeField]
		private Button userDataEditButton;

		[SerializeField]
		private Button questDataEditButton;

		[SerializeField]
		private Button prologoueClearButton;

		[SerializeField]
		private Button chaptor1ClearButton;

		[SerializeField]
		private Button chaptor2ClearButton;

		[SerializeField]
		private Button chaptor3ClearButton;

		[SerializeField]
		private Button epilogueClearButton;

		[SerializeField]
		private Button allQuestClearButton;

		[SerializeField]
		private Button allQuestNowOpenButton;

		[SerializeField]
		private Button allCfOpenButton;

		[SerializeField]
		private Button dpMaxButton;

		[SerializeField]
		private Button deleteButton;

		[SerializeField]
		private Button existsResourceDownloadButton;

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

		internal override UniTask OnCreateScene()
		{
			return default(UniTask);
		}
	}
}
