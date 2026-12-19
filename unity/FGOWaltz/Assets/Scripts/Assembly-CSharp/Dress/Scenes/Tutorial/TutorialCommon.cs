using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;

namespace Dress.Scenes.Tutorial
{
	public class TutorialCommon
	{
		public enum TutorialDanceStep
		{
			STEP1 = 0,
			STEP2 = 1,
			STEP3 = 2,
			STEP4 = 3,
			ALL = 4
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CChangeSceneTutorialDance_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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

		public UniTask ChangeSceneTutorialDance()
		{
			return default(UniTask);
		}

		public TutorialDanceStep GetTutorialDanceStep(bool isNowStageDanceClear)
		{
			return TutorialDanceStep.STEP1;
		}
	}
}
