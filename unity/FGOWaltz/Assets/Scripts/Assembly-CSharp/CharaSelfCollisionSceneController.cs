using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Common;
using Dress.Core.SceneManagement;
using Dress.Scenes.DebugMenu.DanceViewer;
using OneLine;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class CharaSelfCollisionSceneController : SceneController
{
	[Serializable]
	private class ActorData
	{
		public string name;

		public bool isRecording;

		public GameObject actor;

		public CharaHandPositionList[] handPosListes;

		[HideInInspector]
		public GameObject[] hands;

		[HideInInspector]
		public CharaHandPositionRecorder[] recorders;

		[HideInInspector]
		public CharaHandPositionAdjuster adjuster;

		[HideInInspector]
		public CharaHandPositionList tmpHandPosList;
	}

	[Serializable]
	private class AnimationData
	{
		public bool enabled;

		public AnimationClip charaAnimationClip;

		public AnimationClip cameraAnimationClip;
	}

	private enum State
	{
		NONE = 0,
		RUNNING = 1
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProcess_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CharaSelfCollisionSceneController _003C_003E4__this;

		private int _003CanimIdx_003E5__2;

		private int _003CtargetFrameRate_003E5__3;

		private int _003CvSyncCount_003E5__4;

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

	[SerializeField]
	private bool recording;

	[SerializeField]
	private DebugSongPausePanelController pausePanelController;

	[SerializeField]
	private Button pauseButton;

	[SerializeField]
	private GameObject cameraRig;

	[SerializeField]
	private GameObject debugObj1;

	[SerializeField]
	private GameObject debugObj2;

	[SerializeField]
	private bool debugObjEnabled;

	[SerializeField]
	[OneLine]
	private AnimationData[] animations;

	[SerializeField]
	private ActorData[] actors;

	private State state;

	private int endFrame;

	private FrameProvider frameProvider;

	private TimelineAsset timeline;

	private int frameCount;

	private bool pause;

	private readonly Vector3[] tmpVectors;

	private readonly Quaternion[] tmpQuaternions;

	public override SceneHandle SceneHandle
	{
		get
		{
			return SceneHandle.DebugMenuTop;
		}
	}

	public override HeaderKind HeaderKind
	{
		get
		{
			return HeaderKind.None;
		}
	}

	public override FooterKind FooterKind
	{
		get
		{
			return FooterKind.None;
		}
	}

	public override int ScreenNameId
	{
		get
		{
			return 0;
		}
	}

	internal override void OnEnterScene()
	{
	}

	private UniTask Process()
	{
		return default(UniTask);
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}
}
