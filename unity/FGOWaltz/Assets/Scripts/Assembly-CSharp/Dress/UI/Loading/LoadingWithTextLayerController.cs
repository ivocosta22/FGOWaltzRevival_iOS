using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.UI.Common.SnapScroll;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.UI.Loading
{
	public class LoadingWithTextLayerController : LoadingLayerController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COpen_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingWithTextLayerController _003C_003E4__this;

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
		private SnapScrollView view;

		[SerializeField]
		private GameObject viewTextPrefab;

		[SerializeField]
		private GameObject rightArrow;

		[SerializeField]
		private GameObject leftArrow;

		public override int Priority
		{
			get
			{
				return 0;
			}
		}

		public void SetText(string[] text)
		{
		}

		public void OnPageChangedCallback()
		{
		}

		public override UniTask Open()
		{
			return default(UniTask);
		}
	}
}
