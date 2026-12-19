using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core.Common;
using Dress.Core.Data;
using Dress.Core.Graphics.ScreenEffect;
using Dress.Core.Input;
using Dress.Scenes.Dance.Model;
using Dress.Scenes.Dance.UI;
using Dress.Scenes.Tutorial;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhasePlay : DancePhasePlayBase
	{
		public enum State
		{
			NONE = 0,
			PAUSE = 1,
			NORMAL = 2,
			TENSION_UP_SCENE = 3,
			DRESS_SKILL = 4
		}

		public enum UIState
		{
			UINone = 0,
			UIDisplay = 1,
			UITensionup = 2
		}

		public class GestureCut : IDisposable
		{
			public void Dispose()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__44 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlay _003C_003E4__this;

			private List<UniTask> _003CwaitList_003E5__2;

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
		private struct _003CPlay_003Ed__45 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlay _003C_003E4__this;

			private UserSaveData _003CuserData_003E5__2;

			private GestureCut _003C_003E7__wrap2;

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
		private struct _003CSetCharacterScaleDelta_003Ed__77 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlay _003C_003E4__this;

			public float zoomDelta;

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
		private struct _003CResetCharacterScale_003Ed__78 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlay _003C_003E4__this;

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
		private struct _003CSetCharacterScale_003Ed__79 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlay _003C_003E4__this;

			public Vector3 zoom;

			private ActorController _003CactiveActor_003E5__2;

			private UniTask<int>.Awaiter _003C_003Eu__1;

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

		[SerializeField]
		private TouchInput touchInput;

		[SerializeField]
		private DancePhasePlayPause playPause;

		[SerializeField]
		private DancePhasePlayNormal playNormal;

		[SerializeField]
		private DancePhasePlayTensionUpScene playTensionUpScene;

		[SerializeField]
		private DancePhasePlayDressSkill playDressSkill;

		[SerializeField]
		private ScreenEffectCrossFade crossFade;

		[SerializeField]
		private DanceUICanvasController uiController;

		[SerializeField]
		private PasvSkillTrickEffectManager pasvSkillTrickEffectManager;

		[SerializeField]
		private PointUI pointUI;

		private IDisposable touchInputDisposable;

		[CompilerGenerated]
		private readonly PointModel PointModel__BackingField;

		[CompilerGenerated]
		private readonly List<GameObject> LoadResources__BackingField;

		[SerializeField]
		private MissionPoint missionPoint;

		public bool ComboPause;

		public bool TrickPause;

		public bool DressSkillPause;

		public bool TensionBuffPause;

		public bool MissionClearSePause;

		private TutorialCommon tutorialCommon;

		private State nextState;

		private State state;

		private State prevState;

		private State prevRunState;

		private int[] missionClearPlaySeCount;

		private static bool isCharaScaling;

		public ScreenEffectCrossFade CrossFade
		{
			get
			{
				return null;
			}
		}

		public PointModel PointModel
		{
			[CompilerGenerated]
			get
			{
				return PointModel__BackingField;
			}
		}

		public List<GameObject> LoadResources
		{
			[CompilerGenerated]
			get
			{
				return LoadResources__BackingField;
			}
		}

		public List<FrameSubscriber> FrameSubscribers
		{
			get
			{
				return null;
			}
		}

		public DancePhasePlayNormal PlayNormal
		{
			get
			{
				return null;
			}
		}

		public DancePhasePlayDressSkill PlayDressSkill
		{
			get
			{
				return null;
			}
		}

		public DancePhasePlayPause PlayPause
		{
			get
			{
				return null;
			}
		}

		public DanceUICanvasController UIController
		{
			get
			{
				return null;
			}
		}

		public bool IsStateChangeing
		{
			get
			{
				return false;
			}
		}

		public override UniTask Initialize()
		{
			return default(UniTask);
		}

		public override UniTask Play()
		{
			return default(UniTask);
		}

		private void CheckMissionPoint()
		{
		}

		private void CheckAndSavePlayData(int questId)
		{
		}

		private void SaveTutorial()
		{
		}

		public override void PlayLoop()
		{
		}

		private void CheckMissionClearPlaySeAll(bool noStateCheck)
		{
		}

		private void CheckMissionClearPlaySe(QuestMissionData data, int num, int no)
		{
		}

		public override bool IsLeftTask()
		{
			return false;
		}

		public override bool IsPauseState()
		{
			return false;
		}

		public override void UpdateCamera(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		public override void Dispose()
		{
		}

		public void SetNextState(State state)
		{
		}

		public State GetState()
		{
			return State.NONE;
		}

		public State GetPrevState()
		{
			return State.NONE;
		}

		public State GetPrevRunState()
		{
			return State.NONE;
		}

		private void Update()
		{
		}

		public void SetUIState(UIState state)
		{
		}

		private void SetTutorialUIVisible(bool isTension)
		{
		}

		public void PauseUI()
		{
		}

		public void ResumeUI()
		{
		}

		public void PasvPause()
		{
		}

		public void DressSkillUIHide()
		{
		}

		public void DressSkillUIShow()
		{
		}

		public void PasvResume()
		{
		}

		public void AddCombo(int num = 1)
		{
		}

		private void DebugKey()
		{
		}

		private int[] GetCustomizeFactorRewardIds(bool isARMode)
		{
			return null;
		}

		private void CustomizeFactorFirstPlayUpdate(bool isARMode)
		{
		}

		private List<CustomizeFactorId> GetCustomizeFactorIds()
		{
			return null;
		}

		private T ConvertEnum<T>(int i)
		{
			return default(T);
		}

		public UniTask SetCharacterScaleDelta(float zoomDelta)
		{
			return default(UniTask);
		}

		public UniTask ResetCharacterScale()
		{
			return default(UniTask);
		}

		public UniTask SetCharacterScale(Vector3 zoom)
		{
			return default(UniTask);
		}

		private void SetComponentsEnabled<T>(ActorController a, bool enabled) where T : MonoBehaviour
		{
		}

		private void ComponentsReset<T>(ActorController a) where T : MonoBehaviour
		{
		}
	}
}
