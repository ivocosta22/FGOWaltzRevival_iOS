using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Dress.Core.Common;
using Dress.Core.SceneManagement;
using Dress.Scenes.Dance;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class DanceHeadPositionRecorderSceneController : SceneController
{
	[Serializable]
	public class DanceHeadPositionSet
	{
		public string name;

		public bool useOldModel;

		public bool hasRootTop;

		public AnimationClip animationClip;

		public DanceHeadPositionList danceHeadPositionList;

		public AnimationClip orgAnimationClip;
	}

	private enum State
	{
		NONE = 0,
		RECORDING = 1,
		CHECKING = 2
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnCreateScene_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DanceHeadPositionRecorderSceneController _003C_003E4__this;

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
	private struct _003CProcess_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DanceHeadPositionRecorderSceneController _003C_003E4__this;

		public List<int> targets;

		private int _003CtargetFrameRate_003E5__2;

		private int _003CvSyncCount_003E5__3;

		private List<int>.Enumerator _003C_003E7__wrap3;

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
	private struct _003CProcessImpl_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DanceHeadPositionRecorderSceneController _003C_003E4__this;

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
	private DanceHeadPositionSet[] danceHeadPositionSets;

	[SerializeField]
	private GameObject panelObject;

	[SerializeField]
	private GameObject newCharaObject;

	[SerializeField]
	private GameObject oldCharaObject;

	[SerializeField]
	private GameObject orgCharaObject;

	[SerializeField]
	private Button submitButton;

	[SerializeField]
	private Dropdown selectDropdown;

	[SerializeField]
	private Toggle checkToggle;

	[SerializeField]
	private Toggle speedToggle;

	[SerializeField]
	private Toggle headPosToggle;

	[SerializeField]
	private Toggle orgCharaToggle;

	[SerializeField]
	private Button pauseButton;

	[SerializeField]
	private Text frameCountText;

	[SerializeField]
	private Transform headPosAdjTransform;

	[SerializeField]
	private Transform headPosOrgTransform;

	private State state;

	private TimelineAsset timeline;

	private FrameProvider frameProvider;

	private int frameCount;

	private int endFrame;

	private DanceHeadPositionSet headPositionSet;

	private Transform headTransform;

	private Transform rootTransform;

	private DanceHeadPositionList tmpHeadPositionList;

	private int hitMissCount;

	private int posMissCount;

	private Vector3 tmpVector3;

	private Vector3 tmpVector3_2;

	private readonly StringBuilder sb;

	private Transform orgCharaHeadTransform;

	private Transform orgCharaRootTransform;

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

	internal override UniTask OnCreateScene()
	{
		return default(UniTask);
	}

	private UniTask Process(List<int> targets)
	{
		return default(UniTask);
	}

	private UniTask ProcessImpl()
	{
		return default(UniTask);
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}
}
