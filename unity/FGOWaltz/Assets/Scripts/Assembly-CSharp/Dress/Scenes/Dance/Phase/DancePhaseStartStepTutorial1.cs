using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core.Graphics.ScreenEffect;
using Dress.Core.Sound;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhaseStartStepTutorial1 : DancePhaseStartStep
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitPlayFirstVoice_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public int timeMillSec;

			public ActorController actor;

			public VoiceConstants voice;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CShowTutorialWindow_003Ed__4 : IAsyncStateMachine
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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass6_0
		{
			public Func<bool> played;

			public DancePhasePlayPause pauseComponent;

			internal bool _003CPlayStartVoice_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlayStartVoice_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayPause pauseComponent;

			public ActorController actor;

			private _003C_003Ec__DisplayClass6_0 _003C_003E8__1;

			private UniTask<Func<bool>>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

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

		public override void PlayFirstVoice(ActorController actor, VoiceConstants voice, int timeMillSec)
		{
		}

		private UniTask WaitPlayFirstVoice(ActorController actor, VoiceConstants voice, int timeMillSec)
		{
			return default(UniTask);
		}

		public override VoiceConstants GetStartVoiceConstants(int questId, string charaNo)
		{
			return VoiceConstants.NONE;
		}

		public override void SetUIState(DancePhasePlay playComponent, GameObject panelObj)
		{
		}

		public override UniTask ShowTutorialWindow(ScreenEffectCrossFade crossFade)
		{
			return default(UniTask);
		}

		public override void SetPause(DancePhasePlayPause pauseComponent)
		{
		}

		public override UniTask PlayStartVoice(ActorController actor, DancePhasePlayPause pauseComponent, int questId, string charaNo)
		{
			return default(UniTask);
		}
	}
}
