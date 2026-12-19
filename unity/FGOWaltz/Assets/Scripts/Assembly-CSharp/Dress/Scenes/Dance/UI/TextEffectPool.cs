using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Dress.Scenes.Dance.Notes;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UniRx.Toolkit;
using UnityEngine;

namespace Dress.Scenes.Dance.UI
{
	public class TextEffectPool : ObjectPool<TextEffect>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreateImpl_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TextEffectPool _003C_003E4__this;

			public float zoom;

			public NoteBase noteBase;

			public CancellationToken token;

			private TextEffect _003Cv_003E5__2;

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

		public TextEffectPool(Transform rootPoolTransform, GameObject prefab)
		{
		}

		protected override TextEffect CreateInstance()
		{
			return null;
		}

		public void Create(NoteBase noteBase, float zoom, CancellationToken token)
		{
		}

		private UniTask CreateImpl(NoteBase noteBase, float zoom, CancellationToken token)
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
