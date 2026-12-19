using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.UI.Common;
using Dress.UI.Common.SnapScroll;
using Dress.UI.Modal;
using TMPro;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.MasterProfile
{
	public class SelectGenderLayerController : ModalLayerController<Unit>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__12 : IAsyncStateMachine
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
		private SnapScrollView view;

		[SerializeField]
		private Button cancelButton;

		[SerializeField]
		private Button decideButton;

		[SerializeField]
		private Button rightArrow;

		[SerializeField]
		private Button leftArrow;

		[SerializeField]
		private OkNgDialog dialog;

		[SerializeField]
		private TextMeshProUGUI information;

		private bool initFlag;

		private bool touchwait;

		protected override void Awake()
		{
		}

		private int getSelectGender()
		{
			return 0;
		}

		private void Start()
		{
		}

		public static UniTask<ModalLayerController<Unit>> Create()
		{
			return default(UniTask<ModalLayerController<Unit>>);
		}
	}
}
