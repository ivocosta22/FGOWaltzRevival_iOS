using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.SceneManagement;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Dress.Core
{
	public class UnhandledErrorHandlerService : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COpenErrorDialog_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UnhandledErrorHandlerService _003C_003E4__this;

			public int errorCode;

			private UniTask<int>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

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

		[NonSerialized]
		public SceneHandle ReturnToSceneHandle;

		[SerializeField]
		private bool enabledForceReturnTitle;

		private bool isHandlingManagedError;

		public bool LogHandlerPause;

		private ReactiveProperty<bool> isInterrupted;

		public IReadOnlyReactiveProperty<bool> IsInterrupted
		{
			get
			{
				return null;
			}
		}

		public static UnhandledErrorHandlerService Instance { get; private set; }

		private void Awake()
		{
		}

		private void SetupErrorHandling()
		{
		}

		private void TeardownErrorHandling()
		{
		}

		private void OnUniRxUnhandledException(Exception ex)
		{
		}

		private void OnUniTaskUnhandledException(Exception ex)
		{
		}

		private static void OnResourceManagerException(AsyncOperationHandle asyncOperationHandle, Exception ex)
		{
		}

		private void HandleException(Exception ex)
		{
		}

		private void OnUnityLogMessage(string condition, string stackTrace, LogType type)
		{
		}

		private static string ToDebugMessage(string message, string stackTrace)
		{
			return null;
		}

		private UniTask OpenErrorDialog(int errorCode, Func<string> debugMessage)
		{
			return default(UniTask);
		}
	}
}
