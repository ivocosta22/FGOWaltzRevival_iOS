using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Common;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;

namespace Dress.Core.Sound
{
	public class SongPlayer
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPreload_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public SongConstants id;

			public SongType type;

			public SongPlayer _003C_003E4__this;

			public float startTime;

			private string _003CfilePath_003E5__2;

			private CriAtomExAcb _003Cacb_003E5__3;

			private UniTask<uint>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private UniTask<CriAtomExPlayback>.Awaiter _003C_003Eu__3;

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
		private sealed class _003C_003Ec__DisplayClass24_0
		{
			public uint bindId;

			internal bool _003CbindCpk_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CbindCpk_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<uint> _003C_003Et__builder;

			public SongPlayer _003C_003E4__this;

			public SoundResourceType resourceType;

			public string name;

			private _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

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
		private struct _003CWaitSongPlay_003Ed__37 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SongPlayer _003C_003E4__this;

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
		private struct _003CSongFade_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SongPlayer _003C_003E4__this;

			public float time;

			private float _003Cstart_003E5__2;

			private int _003Cend_003E5__3;

			private float _003Cr_003E5__4;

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

		private readonly CriAtomExPlayer player;

		private CriAtomCuePath cuePath;

		private CriAtomExPlayback playback;

		private CriAtomEx.WaveformInfo waveformInfo;

		private CriFsBinder binder;

		private readonly Subject<bool> onPausedSubject;

		private IDisposable updateDisposable;

		private Subject<long> onUpdatedSubject;

		private long prevTime;

		public bool isFadeExternal;

		private const float fadeTime = 1000f;

		private const float fadeInterval = 100f;

		private static SongPlayer instance;

		public CriAtomCuePath CuePath
		{
			get
			{
				return default(CriAtomCuePath);
			}
		}

		public IObservable<bool> OnPaused
		{
			get
			{
				return null;
			}
		}

		public IObservable<long> OnUpdated
		{
			get
			{
				return null;
			}
		}

		public static SongPlayer Instance
		{
			get
			{
				return null;
			}
		}

		public void Release()
		{
		}

		private void Dispose()
		{
		}

		public UniTask<bool> Preload(SongConstants id, SongType type, float startTime = 0f)
		{
			return default(UniTask<bool>);
		}

		private UniTask<uint> bindCpk(string name, SoundResourceType resourceType)
		{
			return default(UniTask<uint>);
		}

		public void Play()
		{
		}

		public void Start()
		{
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

		public void UpdateAll()
		{
		}

		public void SetVolume(float volume)
		{
		}

		public float GetVolume()
		{
			return 0f;
		}

		public float Length()
		{
			return 0f;
		}

		public IDisposable BindFrameProvider(FrameProvider provider)
		{
			return null;
		}

		public void ReleaseFrameProvider(IDisposable dis)
		{
		}

		public CriAtomExPlayer.Status GetStatus()
		{
			return CriAtomExPlayer.Status.Stop;
		}

		public UniTask WaitSongPlay()
		{
			return default(UniTask);
		}

		public UniTask SongFade(float time)
		{
			return default(UniTask);
		}

		public void ResetPrevTime()
		{
		}
	}
}
