using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using DG.Tweening;
using Dress.Scenes.Dance.Notes;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance.UI
{
	public class TextEffect : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CActivate_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public NoteBase noteBase;

			public TextEffect _003C_003E4__this;

			public float zoom;

			public CancellationToken token;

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

		private Vector3 posTmp;

		private DOTweenAnimation[] animes;

		[SerializeField]
		private float movePlusY;

		[SerializeField]
		private float moveMaxPlusY;

		private void Awake()
		{
		}

		public UniTask Activate(NoteBase noteBase, CancellationToken token, float zoom = 1f)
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
