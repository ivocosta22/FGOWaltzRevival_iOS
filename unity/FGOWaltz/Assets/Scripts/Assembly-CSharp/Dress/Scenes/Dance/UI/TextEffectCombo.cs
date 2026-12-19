using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using DG.Tweening;
using Dress.Scenes.Dance.Notes;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class TextEffectCombo : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CActivate_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TextEffectCombo _003C_003E4__this;

			public int combo;

			public NoteBase noteBase;

			public Color color;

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

		[SerializeField]
		private Text comboText;

		private Vector3 posTmp;

		private DOTweenAnimation[] animes;

		private bool pause;

		private const float posionPlusY = 100f;

		private void Awake()
		{
		}

		public UniTask Activate(int combo, NoteBase noteBase, CancellationToken token, Color color = default(Color))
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
