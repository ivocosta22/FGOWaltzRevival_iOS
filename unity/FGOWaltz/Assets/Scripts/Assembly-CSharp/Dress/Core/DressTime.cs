using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Network;
using UniRx.Async;
using UniRx.Async.CompilerServices;

namespace Dress.Core
{
	public static class DressTime
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGetDateTime_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<DateTime> _003C_003Et__builder;

			private long _003CserverTime_003E5__2;

			private long _003CnowTime_003E5__3;

			private VersionCheckRequester _003Crequest_003E5__4;

			private UniTask<VersionCheckData>.Awaiter _003C_003Eu__1;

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

		public static long ServerTime { get; private set; }

		public static long DebugServerTime { get; set; }

		public static long LocalTime { get; private set; }

		public static void SetServerTime(long time)
		{
		}

		public static UniTask<DateTime> GetDateTime()
		{
			return default(UniTask<DateTime>);
		}

		public static bool IsOnlineTime()
		{
			return false;
		}
	}
}
