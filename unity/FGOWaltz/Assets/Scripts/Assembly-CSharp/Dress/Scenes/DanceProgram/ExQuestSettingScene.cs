using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Data;
using Dress.Core.Sound;
using Dress.UI.Modal;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.DanceProgram
{
	public class ExQuestSettingScene : QuestSettingScene
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<HomeModalLayerController<int>> _003C_003Et__builder;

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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass17_0
		{
			public UserSaveData userData;

			public int unlockDp;

			public QuestData quest;

			public int id;

			public float ratio;

			public int nextRatio;

			public int nextId;

			public UnlockConfirmWindow window;

			public string title;

			public int result;

			internal void _003CDisplayUnlockWindow_003Eb__0()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDisplayUnlockWindow_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public int unlockDp;

			public QuestData quest;

			public int id;

			public string title;

			public ExQuestSettingScene _003C_003E4__this;

			private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

			private UniTask<UnlockConfirmWindow>.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

			private UniTask<ModalLayerController<int>>.Awaiter _003C_003Eu__3;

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
		private struct _003CRequestUserAuthorizationDialog_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ExQuestSettingScene _003C_003E4__this;

			public Action<bool> resCallback;

			private object _003C_003Eu__1;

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
		private struct _003COpen_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ExQuestSettingScene _003C_003E4__this;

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
		private struct _003CClose_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ExQuestSettingScene _003C_003E4__this;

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

		public static string[] CustomizeFactorTitle;

		[SerializeField]
		private GameObject[] customSettings;

		[SerializeField]
		private GameObject[] playModeSettings;

		[SerializeField]
		private QuestToggleGroup playModeToggle;

		[SerializeField]
		private string[] playModeDescription;

		[SerializeField]
		private GameObject[] servantSettings;

		[SerializeField]
		private QuestToggleGroup servantToggle;

		[SerializeField]
		private GameObject[] mapSettings;

		[SerializeField]
		private QuestToggleGroup mapToggle;

		[SerializeField]
		private QuestToggleGroup musicModeToggle;

		private BGMChanger bgmChanger;

		private AnimationEffectPlayer firstNewEffect;

		private SongConstants songId;

		private bool delayClose;

		private PermissionApplicationFocusHandler focusHander;

		public new static UniTask<HomeModalLayerController<int>> Create()
		{
			return default(UniTask<HomeModalLayerController<int>>);
		}

		protected override void Initialize()
		{
		}

		private UniTask<int> DisplayUnlockWindow(int id, int unlockDp, string title, QuestData quest)
		{
			return default(UniTask<int>);
		}

		private void DisplayNewEffect(Transform parent)
		{
		}

		protected override Action CreateCloseLoadingAction()
		{
			return null;
		}

		protected override void SaveSetting()
		{
		}

		protected override bool ARModeCheck()
		{
			return false;
		}

		protected override bool RequestUserAuthorizationCheck()
		{
			return false;
		}

		protected bool UserAuthorizationWebCamCheck()
		{
			return false;
		}

		protected override UniTask RequestUserAuthorizationDialog(Action<bool> resCallback)
		{
			return default(UniTask);
		}

		internal override UniTask Open()
		{
			return default(UniTask);
		}

		internal override UniTask Close()
		{
			return default(UniTask);
		}

		public override void Dispose()
		{
		}
	}
}
