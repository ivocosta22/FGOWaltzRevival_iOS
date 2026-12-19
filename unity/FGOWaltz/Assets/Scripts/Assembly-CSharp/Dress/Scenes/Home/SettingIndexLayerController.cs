using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.UI.Modal;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Home
{
	public class SettingIndexLayerController : HomeModalLayerController<int>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__19 : IAsyncStateMachine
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
		private struct _003CdoClose_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SettingIndexLayerController _003C_003E4__this;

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
		private struct _003CRequestClose_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SettingIndexLayerController _003C_003E4__this;

			public int result;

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
		private RectTransform scrollView;

		[SerializeField]
		private RectTransform content;

		[SerializeField]
		private Button closeButton;

		[SerializeField]
		private Button masterProfileButton;

		[SerializeField]
		private Button gameOptionButton;

		[SerializeField]
		private Button favoriteDressButton;

		[SerializeField]
		private GameObject favoriteDressButtonNew;

		[SerializeField]
		private Button informationButton;

		[SerializeField]
		private Button termsButton;

		[SerializeField]
		private Button rightNotationButton;

		[SerializeField]
		private Button goToTitleButton;

		private bool initFlag;

		private bool closeing;

		private bool buttonwait;

		internal override bool EnabledCloseOnBackdropTapped
		{
			[CompilerGenerated]
			get
			{
				return EnabledCloseOnBackdropTapped__BackingField;
			}
		}

		protected override void Awake()
		{
		}

		private void Update()
		{
		}

		public static UniTask<HomeModalLayerController<int>> Create()
		{
			return default(UniTask<HomeModalLayerController<int>>);
		}

		private void doOpen()
		{
		}

		private UniTask doClose()
		{
			return default(UniTask);
		}

		internal override UniTask Open()
		{
			return default(UniTask);
		}

		internal override UniTask RequestClose(int result)
		{
			return default(UniTask);
		}
	}
}
