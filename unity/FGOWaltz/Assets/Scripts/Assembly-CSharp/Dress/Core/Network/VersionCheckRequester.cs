using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine.Networking;

namespace Dress.Core.Network
{
	public class VersionCheckRequester
	{
		[Serializable]
		private class PostContents
		{
			public string platform;

			public string version;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRequestAsync_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<VersionCheckData> _003C_003Et__builder;

			public VersionCheckRequester _003C_003E4__this;

			private UnityWebRequest _003Crequest_003E5__2;

			private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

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

		public bool IsRequest { get; private set; }

		public bool IsError { get; private set; }

		public bool IsDone { get; private set; }

		public long ResponseTime { get; private set; }

		public UniTask<VersionCheckData> RequestAsync()
		{
			return default(UniTask<VersionCheckData>);
		}
	}
}
