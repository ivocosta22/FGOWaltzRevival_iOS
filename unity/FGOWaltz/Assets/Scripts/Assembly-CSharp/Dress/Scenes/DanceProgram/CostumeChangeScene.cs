using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Scenes.Dance;
using Dress.UI.Modal;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class CostumeChangeScene : HomeModalLayerController<int>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<HomeModalLayerController<int>> _003C_003Et__builder;

			public int slotNo;

			public Action<string> onClose;

			public int songId;

			public Difficulty difficulty;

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
		private struct _003COpen_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public CostumeChangeScene _003C_003E4__this;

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
		private struct _003CClose_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public CostumeChangeScene _003C_003E4__this;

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
		private TextMeshProUGUI title;

		[SerializeField]
		private TextMeshProUGUI description;

		[SerializeField]
		private Transform selectedArea;

		[SerializeField]
		private GameObject gridView;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Button backdropButton;

		[SerializeField]
		private Button decideButton;

		[SerializeField]
		private GameObject costumeBannerPrefab;

		[SerializeField]
		private GameObject iconTemplatePrefab;

		[SerializeField]
		private GameObject equipIconPrefab;

		[SerializeField]
		private GameObject slotNumberPrefab;

		[SerializeField]
		private GameObject unequipButtonPrefab;

		[SerializeField]
		private DanceProgramSetting setting;

		[SerializeField]
		private DressSetting dressSetting;

		private string selectedId;

		private CostumeIcon selectedIcon;

		private GameObject equipIcon;

		private GameObject unequipButton;

		private Animator animator;

		private static bool enable;

		internal override bool EnabledCloseOnBackdropTapped
		{
			[CompilerGenerated]
			get
			{
				return EnabledCloseOnBackdropTapped__BackingField;
			}
		}

		public Button DecideButton
		{
			get
			{
				return null;
			}
		}

		public static UniTask<HomeModalLayerController<int>> Create(int slotNo, Action<string> onClose, int songId, Difficulty difficulty)
		{
			return default(UniTask<HomeModalLayerController<int>>);
		}

		private void Initialize(int slotNo, Action<string> onClose, int songId, Difficulty difficulty)
		{
		}

		private void Equip(string id, CostumeIcon icon)
		{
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
