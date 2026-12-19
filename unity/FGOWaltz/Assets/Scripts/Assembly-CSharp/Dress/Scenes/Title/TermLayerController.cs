using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.UI.Modal;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Title
{
	public class TermLayerController : ModalLayerController<bool>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ModalLayerController<bool>> _003C_003Et__builder;

			public int sortingOrderAddition;

			public string text;

			public string title;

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
		private readonly bool EnabledCloseOnBackdropTapped__BackingField;

		[SerializeField]
		private Button consentButton;

		[SerializeField]
		private Button cancelButton;

		[SerializeField]
		private TextMeshProUGUI text;

		[SerializeField]
		private TextMeshProUGUI title;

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

		public static UniTask<ModalLayerController<bool>> Create(int sortingOrderAddition = 0, string text = null, string title = null)
		{
			return default(UniTask<ModalLayerController<bool>>);
		}
	}
}
