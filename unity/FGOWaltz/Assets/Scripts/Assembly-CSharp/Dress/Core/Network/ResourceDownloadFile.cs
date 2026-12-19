using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine.Networking;

namespace Dress.Core.Network
{
	public class ResourceDownloadFile : ResourceDownloadBase
	{
		[Serializable]
		private class InfoData
		{
			public string hash;

			public long size;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCheck_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public ResourceDownloadFile _003C_003E4__this;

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
		private struct _003CDownload_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public ResourceDownloadFile _003C_003E4__this;

			private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

			private FileStream _003Cfs_003E5__2;

			private Task _003Ctask_003E5__3;

			private TaskAwaiter _003C_003Eu__2;

			private UniTask<bool>.Awaiter _003C_003Eu__3;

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

		private UnityWebRequest request;

		private string path;

		private string hash;

		public ResourceDownloadFile(string path, string hash, long size)
		{
		}

		public override void Dispose()
		{
		}

		public override UniTask<bool> Check()
		{
			return default(UniTask<bool>);
		}

		public override UniTask<bool> Download()
		{
			return default(UniTask<bool>);
		}

		public override float GetDownloadProgress()
		{
			return 0f;
		}

		private string GetDataFileName()
		{
			return null;
		}

		private string GetInfoFileName()
		{
			return null;
		}
	}
}
