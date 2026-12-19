using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Athena.Utility;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Athena.Asset.Loader
{
	public class CpkAssetCachingResource : WebAssetCacherOperationBase
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDecryptAsyncAssetPathTarget_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CpkAssetCachingResource _003C_003E4__this;

			private FileStream _003C_003E7__wrap1;

			private SeekableAesStream _003Ccryptor_003E5__3;

			private byte[] _003Cread_003E5__4;

			private TaskAwaiter<int> _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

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

		private static readonly string CPK_HEADER;

		private string assetPath;

		private string loadPath;

		public override void Start(ProvideHandle provideHandle)
		{
		}

		public string GetLoadPath()
		{
			return null;
		}

		protected override void BeginOperation()
		{
		}

		protected override void OnWebRequestResultSucceed()
		{
		}

		protected override void OnWebRequestResultFailed()
		{
		}

		public bool CheckCRC()
		{
			return false;
		}

		private bool isCacheEcrypted()
		{
			return false;
		}

		private void DecryptAsyncAssetPathTarget()
		{
		}

		private void CompleteOp()
		{
		}
	}
}
