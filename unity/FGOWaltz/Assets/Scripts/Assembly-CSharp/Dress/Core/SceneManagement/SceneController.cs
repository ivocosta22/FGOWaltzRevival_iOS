using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Core.SceneManagement
{
	public abstract class SceneController : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnCreateScene_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
		private struct _003COnPreEnterScene_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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

		public abstract SceneHandle SceneHandle { get; }

		public abstract HeaderKind HeaderKind { get; }

		public abstract FooterKind FooterKind { get; }

		public abstract int ScreenNameId { get; }

		public virtual IBgmOperator BgmOperator
		{
			get
			{
				return null;
			}
		}

		public virtual bool IsHistoryTerminator
		{
			get
			{
				return false;
			}
		}

		internal virtual UniTask OnCreateScene()
		{
			return default(UniTask);
		}

		internal virtual UniTask OnPreEnterScene()
		{
			return default(UniTask);
		}

		internal virtual void OnEnterScene()
		{
		}

		internal virtual void OnExitScene()
		{
		}

		internal virtual UniTask OnDestroyScene()
		{
			return default(UniTask);
		}
	}
	public abstract class SceneController<T> : SceneController where T : ISceneParameter
	{
		protected T sceneParameter;

		internal void SetParameter(T sceneParameter)
		{
		}
	}
}
