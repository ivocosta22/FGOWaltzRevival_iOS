using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;

namespace Dress.Core.Network
{
	internal class ResourceDownloader : IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCheck_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public ResourceDownloader _003C_003E4__this;

			public VersionCheckData.AssetsData[] assets;

			private List<ResourceDownloadBase> _003Ccheckes_003E5__2;

			private List<ResourceDownloadBase>.Enumerator _003C_003E7__wrap2;

			private ResourceDownloadBase _003Ccheck_003E5__4;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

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
		private struct _003CDownload_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public ResourceDownloader _003C_003E4__this;

			private long _003CtotalSize_003E5__2;

			private List<ResourceDownloadBase>.Enumerator _003C_003E7__wrap2;

			private ResourceDownloadBase _003Cdownload_003E5__4;

			private UniTask<bool> _003Ct_003E5__5;

			private float _003Cp_003E5__6;

			private UniTask<int>.Awaiter _003C_003Eu__1;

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

		private List<ResourceDownloadBase> downloads;

		public int Count { get; private set; }

		public float Progress { get; private set; }

		public void Dispose()
		{
		}

		public UniTask<bool> Check(VersionCheckData.AssetsData[] assets)
		{
			return default(UniTask<bool>);
		}

		public UniTask<bool> Download()
		{
			return default(UniTask<bool>);
		}

		public long GetDownloadTotalSize()
		{
			return 0L;
		}

		public long GetDownloadTotalCount()
		{
			return 0L;
		}
	}
}
