using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Data;
using Dress.Scenes.Dance;
using Dress.UI.Modal;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class QuestSettingScene : HomeModalLayerController<int>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__17 : IAsyncStateMachine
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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRequestUserAuthorizationDialog_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public Action<bool> resCallback;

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
		private struct _003COpen_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public QuestSettingScene _003C_003E4__this;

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
		private struct _003CClose_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public QuestSettingScene _003C_003E4__this;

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

		[CompilerGenerated]
		private readonly bool EnabledCloseOnBackdropTapped__BackingField;

		[SerializeField]
		private Button infoButton;

		[SerializeField]
		private Transform[] costumeSlot;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Button backdropButton;

		[SerializeField]
		private Button startButton;

		[SerializeField]
		protected GameObject costumeBannerPrefab;

		[SerializeField]
		protected DanceProgramSetting setting;

		[SerializeField]
		protected DressSetting dressSetting;

		protected const int CostumeMax = 4;

		protected CostumeBanner[] costumes;

		private Animator animator;

		private BoolReactiveProperty isOpened;

		protected static bool isOpenCostumeChange;

		private static bool enable;

		internal override bool EnabledCloseOnBackdropTapped
		{
			[CompilerGenerated]
			get
			{
				return EnabledCloseOnBackdropTapped__BackingField;
			}
		}

		public static UniTask<HomeModalLayerController<int>> Create()
		{
			return default(UniTask<HomeModalLayerController<int>>);
		}

		protected virtual void Initialize()
		{
		}

		protected void InitializeCostumeChangeButton(CostumeBanner costume)
		{
		}

		protected void UpdateBunner(int playMode)
		{
		}

		protected virtual Action CreateCloseLoadingAction()
		{
			return null;
		}

		protected virtual void SaveSetting()
		{
		}

		protected virtual bool ARModeCheck()
		{
			return false;
		}

		protected virtual bool RequestUserAuthorizationCheck()
		{
			return false;
		}

		protected virtual UniTask RequestUserAuthorizationDialog(Action<bool> resCallback)
		{
			return default(UniTask);
		}

		public static DanceSceneParameter GetDanceSceneParameter(QuestMasterData masterData, QuestData quest)
		{
			return null;
		}

		protected override void Awake()
		{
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
