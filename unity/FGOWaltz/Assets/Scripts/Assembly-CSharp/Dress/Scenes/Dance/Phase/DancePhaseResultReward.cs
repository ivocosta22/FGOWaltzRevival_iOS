using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using DG.Tweening;
using Dress.Character;
using Dress.Core.Data;
using Dress.Core.Sound;
using Dress.Scenes.Dance.Model;
using Dress.Scenes.DanceProgram;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhaseResultReward : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass35_0
		{
			public float volume;

			public DancePhaseResultReward _003C_003E4__this;

			internal float _003CPlay_003Eb__0()
			{
				return 0f;
			}

			internal void _003CPlay_003Eb__1(float x)
			{
			}

			internal void _003CPlay_003Eb__2()
			{
			}

			internal void _003CPlay_003Eb__3()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlay_003Ed__35 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseResultReward _003C_003E4__this;

			private _003C_003Ec__DisplayClass35_0 _003C_003E8__1;

			private bool _003CisNormalPlay_003E5__2;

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
		private struct _003CPlayOpenWindow_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseResultReward _003C_003E4__this;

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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass39_0
		{
			public DancePhaseResultReward _003C_003E4__this;

			public string animLabel;

			internal bool _003CPlayRank_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlayRank_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseResultReward _003C_003E4__this;

			private _003C_003Ec__DisplayClass39_0 _003C_003E8__1;

			private int _003Ceval_003E5__2;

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
		private struct _003CPlayMission_003Ed__40 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseResultReward _003C_003E4__this;

			private QuestMissionData[] _003Cdata_003E5__2;

			private int _003Cj_003E5__3;

			private bool _003CnewRecordSound_003E5__4;

			private int _003CmaxCount_003E5__5;

			private int _003CstepCount_003E5__6;

			private int _003Ci_003E5__7;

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
		private struct _003CPlayDP_003Ed__42 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseResultReward _003C_003E4__this;

			private List<MissionPoint.PointData> _003CdpList_003E5__2;

			private int _003CtotalDP_003E5__3;

			private int _003Ci_003E5__4;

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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass45_0
		{
			public DancePhaseResultReward _003C_003E4__this;

			public CancellationTokenSource cancellationTokenSource;

			internal bool _003CPlayWaitButton_003Eb__1(Unit _)
			{
				return false;
			}

			internal void _003CPlayWaitButton_003Eb__2(Unit _)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlayWaitButton_003Ed__45 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseResultReward _003C_003E4__this;

			private _003C_003Ec__DisplayClass45_0 _003C_003E8__1;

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
		private struct _003CPlayCloseWindow_003Ed__46 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseResultReward _003C_003E4__this;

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
		private struct _003CWaitSkipFrame_003Ed__47 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhaseResultReward _003C_003E4__this;

			public int frame;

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
		private GameObject missionList;

		[SerializeField]
		private MissionPanel[] missionTable;

		[SerializeField]
		private GameObject dpObject;

		[SerializeField]
		private GameObject dpList;

		[SerializeField]
		private Button nextButton;

		[SerializeField]
		private Animation resultWindowAnimation;

		[SerializeField]
		private string animationOpenLabel;

		[SerializeField]
		private string animationCloseLabel;

		[SerializeField]
		private string[] animationEvalLabel;

		[SerializeField]
		private VoiceConstants[] resultVoice;

		[SerializeField]
		private Text getDPNum;

		[SerializeField]
		private Text dpNum;

		[SerializeField]
		private GameObject[] group;

		private MissionPoint missionPoint;

		[SerializeField]
		private Button backdropTap;

		[SerializeField]
		private GameObject windowBase;

		private DancePhasePlay dancePlayPhase;

		protected CancellationToken cancellationToken;

		protected CancellationToken waitCancellationToken;

		protected CancellationToken closeCancellationToken;

		protected DanceSceneParameter parameter;

		protected ReactiveProperty<ActorController> currentActor;

		private bool playedNewRecordSE;

		[SerializeField]
		private int missionActiveWaitFrame;

		[SerializeField]
		private int gageWaitFrame;

		[SerializeField]
		private int nextMissionWaitFrame;

		[SerializeField]
		private int nextDPWaitFrame;

		private Tween voiceFadeTween;

		public CancellationToken CancellationToken
		{
			get
			{
				return default(CancellationToken);
			}
		}

		public DanceSceneParameter Parameter
		{
			get
			{
				return null;
			}
		}

		public ReactiveProperty<ActorController> CurrentActor
		{
			get
			{
				return null;
			}
		}

		public void Setup(MissionPoint missionPoint, CancellationToken cancellationToken, DanceSceneParameter parameter, ReactiveProperty<ActorController> currentActor, DancePhasePlay phase)
		{
		}

		public UniTask Play()
		{
			return default(UniTask);
		}

		public void StopVoice()
		{
		}

		private void OnDisable()
		{
		}

		private UniTask PlayOpenWindow()
		{
			return default(UniTask);
		}

		private UniTask PlayRank()
		{
			return default(UniTask);
		}

		private UniTask PlayMission()
		{
			return default(UniTask);
		}

		private void DisplayMissionGauge(QuestMissionData[] data, int i, int j, ref bool sound)
		{
		}

		private UniTask PlayDP()
		{
			return default(UniTask);
		}

		private void DisplayDP(int point, MissionPoint.RatingType rating)
		{
		}

		private void DisplayDPNum(int point)
		{
		}

		private UniTask PlayWaitButton()
		{
			return default(UniTask);
		}

		private UniTask PlayCloseWindow()
		{
			return default(UniTask);
		}

		private UniTask WaitSkipFrame(int frame)
		{
			return default(UniTask);
		}
	}
}
