using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.SceneManagement;
using Dress.Scenes.DebugMenu.Common;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.MeetTest
{
	public class MeetTestSceneController : SceneController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnCreateScene_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public MeetTestSceneController _003C_003E4__this;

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
		private struct _003CsetupMeetDropdown_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public MeetTestSceneController _003C_003E4__this;

			public int defaultValue;

			private UniTask<Dress.Scenes.Home.MeetConditionSetting>.Awaiter _003C_003Eu__1;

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
		private Dropdown meetDropdown;

		[SerializeField]
		private Dropdown charDropdown;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Button decideButton;

		private static int meetSelected;

		private static int charSelected;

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

		public override bool IsHistoryTerminator
		{
			get
			{
				return false;
			}
		}

		internal override UniTask OnCreateScene()
		{
			return default(UniTask);
		}

		private UniTask setupMeetDropdown(int defaultValue)
		{
			return default(UniTask);
		}

		private void setupCharDropdown(int defaultValue)
		{
		}

		internal override UniTask OnDestroyScene()
		{
			return default(UniTask);
		}

		internal override void OnEnterScene()
		{
		}
	}
}
