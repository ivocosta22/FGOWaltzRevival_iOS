using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core;
using Dress.Core.Common;
using Dress.Core.Graphics;
using Dress.Core.Input;
using Dress.DressSkill;
using Dress.PasvSkill;
using Dress.Scenes.Dance.Effects;
using Dress.Scenes.Dance.Model;
using Dress.Scenes.Dance.Notes;
using Dress.Scenes.Dance.UI;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.Timeline;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhasePlayDressSkill : MonoBehaviour, IDisposable
	{
		private enum State
		{
			IN_CROSS_FADE = 0,
			IN = 1,
			PLAY = 2,
			OUT = 3,
			OUT_CROSS_FADE = 4,
			END = 5
		}

		private class DressAnimeTimeline
		{
			public int InPlayFrame;

			public int FadeInFrame;

			public int FadeOutFrame;

			public List<FrameSubscriber> CharaSubscriber;

			public FrameSubscriber CameraSubscriber;

			public FrameSubscriber MasterSubscriber;

			public DanceHeadPositionList HeadList;

			public int ClipInFrame;

			public int EffectPlayFrame;

			public int EffectDelayFrame;

			public int EndVoicePreFrame;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass67_0
		{
			public DancePhasePlay phase;

			public DancePhasePlayDressSkill _003C_003E4__this;

			public PointUI pointUI;

			internal void _003CInitialize_003Eb__0(Unit _)
			{
			}

			internal void _003CInitialize_003Eb__1(int _)
			{
			}

			internal void _003CInitialize_003Eb__2(int _)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__67 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlay phase;

			public DancePhasePlayDressSkill _003C_003E4__this;

			public PointUI pointUI;

			private _003C_003Ec__DisplayClass67_0 _003C_003E8__1;

			private UniTask.Awaiter _003C_003Eu__1;

			private Dictionary<int, DressSkillSetting>.Enumerator _003C_003E7__wrap1;

			private KeyValuePair<int, DressSkillSetting> _003Cpair_003E5__3;

			private DressAnimeTimeline _003Ct_003E5__4;

			private TimelineAsset _003Ctimeline_003E5__5;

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
		private struct _003CCreateMaster_003Ed__70 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayDressSkill _003C_003E4__this;

			public bool isFemale;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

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
		private struct _003CNoteInit_003Ed__72 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayDressSkill _003C_003E4__this;

			public string[] noteJson;

			private object _003C_003Eu__1;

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
		private sealed class _003C_003Ec__DisplayClass79_0
		{
			public Func<bool> played;

			internal bool _003CPlayInFacialVoice_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlayInFacialVoice_003Ed__79 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayDressSkill _003C_003E4__this;

			private _003C_003Ec__DisplayClass79_0 _003C_003E8__1;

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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass80_0
		{
			public Func<bool> played;

			internal bool _003CPlayOutFacialVoice_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlayOutFacialVoice_003Ed__80 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayDressSkill _003C_003E4__this;

			private _003C_003Ec__DisplayClass80_0 _003C_003E8__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CEffectInitialize_003Ed__100 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayDressSkill _003C_003E4__this;

			public DressSkillSetting setting;

			private List<string> _003CfollowTargetNames_003E5__2;

			private List<PasvSkillEffectController> _003Cctrs_003E5__3;

			private PasvSkillSetting.PasvEffectSetting[] _003CeffectSetting_003E5__4;

			private int _003Ci_003E5__5;

			private string _003CattacheTargetName_003E5__6;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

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
		private DressSkillButton dressSkillButton;

		[SerializeField]
		private CameraWorker cameraWorker;

		private const int endFrameBuf = 3;

		private DancePhasePlay phase;

		private PointUI pointUI;

		private State prevState;

		private State state;

		private int initFrame;

		private int stateFrame;

		private int[] durationFrames;

		private int animeClipInFrame;

		private Dictionary<int, DressAnimeTimeline> timeLines;

		private DressAnimeTimeline nowSelectTimeLine;

		private DanceHeadPositionList nowHeadPositionLine;

		[SerializeField]
		private Transform noteRootTransform;

		[SerializeField]
		private Transform noteRootPoolTransform;

		[SerializeField]
		private Transform textEffectComboRootPool;

		[SerializeField]
		private Transform particleRootPool;

		[SerializeField]
		private DanceUICanvasController uiController;

		private Score[] scores;

		private Score nowScore;

		private readonly List<Note> tmpNotes;

		private NotePool tapNotePool;

		private TextEffectComboPool textEffectComboPool;

		private ParticlePool hitParticlePool;

		private ParticlePool hitParticleScreenPool;

		private int combo;

		private int initCombo;

		private int initTension;

		private bool isTensionLevelUp;

		private int skillLevel;

		private DanceSetting.PointTable pointTable;

		private Dictionary<int, DressSkillSetting> dressSkillSettingDic;

		private Dictionary<int, int> dressSkillOverridePerfect;

		private GameObject masterHand;

		private Animator masterAnimator;

		private Vector3[] masterHandDefPos;

		private int playEndSeFrame;

		private AnimationClip facialClip;

		private bool isOutFadeStart;

		private DanceCameraController chainCam;

		[SerializeField]
		private GameObject tapNotePrefab;

		[SerializeField]
		private GameObject hitParticlePrefab;

		[SerializeField]
		private GameObject hitParticleScreenPrefab;

		[SerializeField]
		private Sprite noteOutSprite;

		[SerializeField]
		private Sprite noteInSprite;

		private CustomPostProcessSetting mainPPSettingBackup;

		private CustomPostProcessSetting mapPPSettingBackup;

		private Dictionary<int, PasvSkillEffectParentController> effectCtrs;

		private Dictionary<string, Transform> attacheTargets;

		private PasvSkillEffectParentController nowEffectCtr;

		private int effectStopFrame;

		private int nowFrame;

		private ReactiveProperty<ActorController> currentActor;

		private List<ActorController> actors;

		private ActorController nowActor;

		private int nowActorIndex;

		private Action effectDelayAction;

		[SerializeField]
		private ParticleSystem buttonParticle;

		[SerializeField]
		private GameObject textEffectComboPrefab;

		private Vector3 headPositionTmp;

		private Vector3 plusPosition;

		[SerializeField]
		private int notePoolCount;

		private bool isNeedRestore;

		private bool isNeedRestoreFirest;

		public UniTask Initialize(DancePhasePlay phase, PointUI pointUI)
		{
			return default(UniTask);
		}

		private void ChangeDressSkillState()
		{
		}

		private void PlaySkillButtonSe(int level)
		{
		}

		private UniTask CreateMaster(bool isFemale)
		{
			return default(UniTask);
		}

		public int GetDressSkillLevel(int tentionLevel)
		{
			return 0;
		}

		private UniTask NoteInit(string[] noteJson)
		{
			return default(UniTask);
		}

		public void Setup()
		{
		}

		public bool PlayLoop()
		{
			return false;
		}

		private void StoreDressSkillParam()
		{
		}

		private void StateFirst()
		{
		}

		private void ResistDressSkillSubscriber()
		{
		}

		private void RestoreDressSkillSubscriber(bool withVoice)
		{
		}

		private UniTask PlayInFacialVoice()
		{
			return default(UniTask);
		}

		private UniTask PlayOutFacialVoice()
		{
			return default(UniTask);
		}

		private void StateLoop(int elapsed)
		{
		}

		private void ForceFinish()
		{
		}

		private void Finish()
		{
		}

		public bool AddTension(int num = 1)
		{
			return false;
		}

		public bool IsFinishTensionUp()
		{
			return false;
		}

		public void PerfectMissionEffectActive()
		{
		}

		public void Dispose()
		{
		}

		public void UpdateCamera(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		public void UpdateCameraPosition(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		private void CalcAdjustHeadPostion(DanceHeadPositionList headPositionList, int frame, ref Vector3 position, bool isRoot)
		{
		}

		private void GetNormalCamera(int level, int tension, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		public void SetDressSkillButtonVisible(bool visible)
		{
		}

		private void CreateNote(Note note)
		{
		}

		public void OnTapped(TouchData touchData)
		{
		}

		private void TappedNote(TapNote note, TouchData touchData, bool isScreenTap, bool firstNote)
		{
		}

		private void TappedNoteImpl(TapNote note, bool isScreenTap, TextEffectComboPool textEffectPool, bool isHitParticle, DanceSetting.PointData pointData, bool firstNote)
		{
		}

		private void NoteEffect(TapNote note, bool isScreenTap, TextEffectComboPool textEffectPool, bool isHitParticle, bool firstNote)
		{
		}

		private void ReleasedHoldNoteImpl(TapNote note, bool isScreenTap, bool forceMiss)
		{
		}

		public bool HitDressSkillButton(Vector3 pos)
		{
			return false;
		}

		private UniTask EffectInitialize(DressSkillSetting setting, string charaNo)
		{
			return default(UniTask);
		}

		private void AttacheTargetInitialize()
		{
		}

		private void GetTargetTrans(List<string> targetNames)
		{
		}

		private void UpdateNowActorIndex()
		{
		}

		public void PauseEffect()
		{
		}

		public void ResumeEffect()
		{
		}

		private void SetPostProcessSetting(DressSkillSetting setting)
		{
		}

		private void ResetPostProcessSetting()
		{
		}

		public void ChargeEffectPlay()
		{
		}
	}
}
