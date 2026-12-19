using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Tutorial
{
	public class TutorialManager
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreateScreenMask_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TutorialManager _003C_003E4__this;

			private UniTask<TutorialScreenMaskController>.Awaiter _003C_003Eu__1;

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
		private struct _003CDisplayPageView_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TutorialConstants startStep;

			public TutorialConstants nextStep;

			public bool isCloseFirst;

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

		private TutorialScreenMaskController mask;

		private static TutorialManager instance;

		public TutorialConstants Step
		{
			get
			{
				return TutorialConstants.NONE;
			}
		}

		public bool IsFirstHomeScene
		{
			get
			{
				return false;
			}
		}

		public bool IsRestrictAttention
		{
			get
			{
				return false;
			}
		}

		public bool IsRestrictBackHome
		{
			get
			{
				return false;
			}
		}

		public bool IsRestrictQuestInfo
		{
			get
			{
				return false;
			}
		}

		public bool IsSkipQuestSetting
		{
			get
			{
				return false;
			}
		}

		public static TutorialManager Instance
		{
			get
			{
				return null;
			}
		}

		public bool IsFinishStep(TutorialConstants step)
		{
			return false;
		}

		public void SetScreenMask(TutorialConstants step, RectTransform target)
		{
		}

		public UniTask CreateScreenMask()
		{
			return default(UniTask);
		}

		public UniTask DisplayPageView(TutorialConstants startStep, TutorialConstants nextStep, bool isCloseFirst = false)
		{
			return default(UniTask);
		}
	}
}
