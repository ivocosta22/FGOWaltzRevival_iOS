using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UniRx.Toolkit;
using UnityEngine;

namespace Dress.Scenes.Dance.UI
{
	public class ParticlePool : ObjectPool<ParticleSystem>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreateImpl_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ParticlePool _003C_003E4__this;

			public Vector3 pos;

			public Quaternion rot;

			public CancellationToken token;

			private ParticleSystem _003Cv_003E5__2;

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

		private readonly Transform rootPoolTransform;

		private readonly GameObject prefab;

		private bool pause;

		public ParticlePool(Transform rootPoolTransform, GameObject prefab)
		{
		}

		protected override ParticleSystem CreateInstance()
		{
			return null;
		}

		protected override void OnBeforeRent(ParticleSystem instance)
		{
		}

		protected override void OnBeforeReturn(ParticleSystem instance)
		{
		}

		public void Create(Vector3 pos, Quaternion rot, CancellationToken token)
		{
		}

		private UniTask CreateImpl(Vector3 pos, Quaternion rot, CancellationToken token)
		{
			return default(UniTask);
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}
	}
}
