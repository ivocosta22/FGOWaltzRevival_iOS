using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Core.Sound
{
	public class BgmManager : IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlay_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public BgmConstants id;

			public BgmManager _003C_003E4__this;

			private CriAtomCuePath _003CcuePath_003E5__2;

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

		private CriFsBinder binder;

		private bool isBind;

		private readonly CriAtomExPlayer player;

		private CriAtomCuePath currentCuePath;

		private readonly Subject<bool> onPaused;

		public static BgmManager Instance { get; private set; }

		public IObservable<bool> OnPaused
		{
			get
			{
				return null;
			}
		}

		private BgmManager()
		{
		}

		public static void Initialize(GameObject prefab)
		{
		}

		private void bindCpk(SoundResourceType resourceType, string cpk)
		{
		}

		public void BindReleaseCpk()
		{
		}

		public void Dispose()
		{
		}

		public UniTask Play(BgmConstants id)
		{
			return default(UniTask);
		}

		public void Stop()
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public void SetVolume(float volume)
		{
		}

		public CriAtomExPlayer.Status GetStatus()
		{
			return CriAtomExPlayer.Status.Stop;
		}
	}
}
