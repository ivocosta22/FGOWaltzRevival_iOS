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
	public class TextEffectComboPool : ObjectPool<TextEffectCombo>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreateImpl_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TextEffectComboPool _003C_003E4__this;

			public int combo;

			public NoteBase noteBase;

			public CancellationToken token;

			private TextEffectCombo _003Cv_003E5__2;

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

		public TextEffectComboPool(Transform rootPoolTransform, GameObject prefab)
		{
		}

		protected override TextEffectCombo CreateInstance()
		{
			return null;
		}

		public void Create(int combo, NoteBase noteBase, CancellationToken token)
		{
		}

		private UniTask CreateImpl(int combo, NoteBase noteBase, CancellationToken token)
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
