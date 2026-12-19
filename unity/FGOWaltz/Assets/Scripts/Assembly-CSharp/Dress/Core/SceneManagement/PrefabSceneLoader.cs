using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;

namespace Dress.Core.SceneManagement
{
	public class PrefabSceneLoader : SceneLoader
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<SceneController> _003C_003Et__builder;

			public PrefabSceneLoader _003C_003E4__this;

			private UniTask<UnityEngine.SceneManagement.Scene>.Awaiter _003C_003Eu__1;

			private UniTask<UnityEngine.GameObject>.Awaiter _003C_003Eu__2;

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

		private readonly string prefabPathWithExtension;

		public PrefabSceneLoader(SceneHandle sceneHandle, string prefabPathWithExtension)
			: base(SceneHandle.DebugMenuTop)
		{
		}

		public override UniTask<SceneController> Load()
		{
			return default(UniTask<SceneController>);
		}

		public override UniTask Unload(SceneController controller)
		{
			return default(UniTask);
		}

		public override string GetPath()
		{
			return null;
		}
	}
}
