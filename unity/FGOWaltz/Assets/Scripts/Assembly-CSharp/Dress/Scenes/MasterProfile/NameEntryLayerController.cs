using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.UI.Common;
using Dress.UI.Modal;
using TMPro;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.MasterProfile
{
	public class NameEntryLayerController : ModalLayerController<Unit>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ModalLayerController<Unit>> _003C_003Et__builder;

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

		[SerializeField]
		private GameObject nameEntryTitle;

		[SerializeField]
		private GameObject namaeHenkouTitle;

		[SerializeField]
		private TMP_InputField inputField;

		[SerializeField]
		private Button decideButton;

		[SerializeField]
		private Button cancelButton;

		[SerializeField]
		private OkNgDialog dialog;

		[SerializeField]
		private TextMeshProUGUI informationText;

		private int nameLimit;

		private string masterName;

		private bool inputSelect;

		internal override bool EnabledCloseOnBackdropTapped
		{
			get
			{
				return false;
			}
		}

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private char ValidateInput(string text, int index, char addedChar)
		{
			return '\0';
		}

		public bool IsDisplayable(char character)
		{
			return false;
		}

		private string getInputText()
		{
			return null;
		}

		public static UniTask<ModalLayerController<Unit>> Create()
		{
			return default(UniTask<ModalLayerController<Unit>>);
		}
	}
}
