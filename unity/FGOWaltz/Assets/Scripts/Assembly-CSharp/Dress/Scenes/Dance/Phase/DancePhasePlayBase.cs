using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core.Common;
using Dress.Core.Sound;
using Dress.Scenes.Dance.Model;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.Timeline;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhasePlayBase : DancePhaseBase
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayBase _003C_003E4__this;

			private UniTask<Score>.Awaiter _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitializeSongPreload_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayBase _003C_003E4__this;

			public int startFrame;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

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
		private struct _003CPlay_003Ed__34 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayBase _003C_003E4__this;

			private float _003CdeltaTime_003E5__2;

			private int _003CsongLengthFrame_003E5__3;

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
		protected DanceCameraController[] cameraControllers;

		[SerializeField]
		protected TimelineAsset timeline;

		protected readonly CompositeDisposable disposables;

		protected Score score;

		protected SongPlayer songPlayer;

		protected FrameProvider frameProvider;

		protected List<FrameSubscriber> frameSubscribers;

		protected int prevFrame;

		private int beatFrameCount;

		private int prevBeat;

		private Subject<int> onBeattedSubject;

		[SerializeField]
		private int endMargin;

		private float masterVolume;

		private SerialDisposable disposable;

		public bool IsPlaying;

		public Action SongLoadEndCallback;

		public Score Score
		{
			get
			{
				return null;
			}
		}

		public TimelineAsset Timeline
		{
			get
			{
				return null;
			}
		}

		public SongPlayer SongPlayer
		{
			get
			{
				return null;
			}
		}

		public FrameProvider FrameProvider
		{
			get
			{
				return null;
			}
		}

		public int PrevFrame
		{
			get
			{
				return 0;
			}
		}

		public IObservable<int> OnBeatted
		{
			get
			{
				return null;
			}
		}

		public override UniTask Initialize()
		{
			return default(UniTask);
		}

		private bool IsPreBGM(int frame)
		{
			return false;
		}

		private void SetMuteIfPreBGM(bool isPre)
		{
		}

		private void OnEnable()
		{
		}

		public void SetMasterVolume(float volume)
		{
		}

		public UniTask InitializeSongPreload(int startFrame)
		{
			return default(UniTask);
		}

		public override UniTask Play()
		{
			return default(UniTask);
		}

		public virtual bool IsLeftTask()
		{
			return false;
		}

		public virtual bool IsPauseState()
		{
			return false;
		}

		public virtual void PlayLoop()
		{
		}

		public override void UpdateCamera(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		public override void Dispose()
		{
		}

		public void SongDispose()
		{
		}

		public DanceCameraController GetCamera(DanceCameraType type)
		{
			return null;
		}

		public FrameSubscriber AddActorFrameSubscriber(ActorController actor, bool active = false, TimelineAsset timeline = null, float offsetTime = 0f)
		{
			return null;
		}

		public FrameSubscriber AddCameraFrameSubscriber(DanceCameraType type, bool active = false, TimelineAsset timeline = null, float offsetTime = 0f)
		{
			return null;
		}

		public FrameSubscriber AddFrameSubscriber(Animator anim, string streamName, bool active = false, TimelineAsset timeline = null, float offsetTime = 0f)
		{
			return null;
		}

		public void RemoveFrameSubscriber(FrameSubscriber subscriber)
		{
		}

		public void SetAllFrameSubscriberActive(bool active)
		{
		}

		public bool IsPlayModeNormal()
		{
			return false;
		}

		public bool IsPlayModeAR()
		{
			return false;
		}
	}
}
