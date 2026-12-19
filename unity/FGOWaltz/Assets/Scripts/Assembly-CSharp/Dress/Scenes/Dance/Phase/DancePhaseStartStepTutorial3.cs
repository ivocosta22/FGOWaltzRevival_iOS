using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Graphics.ScreenEffect;
using UniRx.Async;
using UniRx.Async.CompilerServices;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhaseStartStepTutorial3 : DancePhaseStartStep
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CShowTutorialWindow_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ScreenEffectCrossFade crossFade;

			private bool _003CisClose_003E5__2;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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

		public override UniTask ShowTutorialWindow(ScreenEffectCrossFade crossFade)
		{
			return default(UniTask);
		}

		public override void SetPause(DancePhasePlayPause pauseComponent)
		{
		}
	}
}
