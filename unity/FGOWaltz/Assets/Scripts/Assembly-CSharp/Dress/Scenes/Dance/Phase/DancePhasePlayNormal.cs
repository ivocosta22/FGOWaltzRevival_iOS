using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Dress.Core.Input;
using Dress.Core.Sound;
using Dress.Scenes.Dance.Model;
using Dress.Scenes.Dance.Notes;
using Dress.Scenes.Dance.UI;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhasePlayNormal : MonoBehaviour, IDisposable
	{
		private class PNote
		{
			public int StartFrame;

			public int PerfectFrame;

			public bool BackTension;

			public float BuffTention;

			public float BuffPerfect;

			public PNote(int startFrame, int perfectFrame, bool isTension, float buffTention, float buffPerfect)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__74 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayNormal _003C_003E4__this;

			public DancePhasePlay phase;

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
		private struct _003CCreateParticlePool_003Ed__75 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ParticlePool> _003C_003Et__builder;

			public string path;

			public Transform root;

			public DancePhasePlayNormal _003C_003E4__this;

			private GameObject _003CtempPrefab_003E5__2;

			private ParticlePool _003Cpool_003E5__3;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private object _003C_003Eu__2;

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
		private struct _003CCreateParticlePool_003Ed__76 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ParticlePool> _003C_003Et__builder;

			public Transform root;

			public GameObject prefab;

			private ParticlePool _003Cpool_003E5__2;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreateNoteParticlePool_003Ed__77 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayNormal _003C_003E4__this;

			public Transform root;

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
		private struct _003CCreateAddNoteParticlePool_003Ed__78 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayNormal _003C_003E4__this;

			public NoteJudge judge;

			public NoteBase.NoteType noteType;

			public bool isScreen;

			public Transform root;

			private int _003Cindex_003E5__2;

			private UniTask<ParticlePool>.Awaiter _003C_003Eu__1;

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
		private struct _003CCheckNextStateTensionUpSceneWait_003Ed__85 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayNormal _003C_003E4__this;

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
		private struct _003CChangeChara_003Ed__94 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayNormal _003C_003E4__this;

			public InputDirection direction;

			public int frame;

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
		private struct _003CPlayVoiceWith_003Ed__95 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayNormal _003C_003E4__this;

			public VoiceConstants voice;

			private UniTask<Func<bool>>.Awaiter _003C_003Eu__1;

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
		private Transform noteRootTransform;

		[SerializeField]
		private Transform noteRootPoolTransform;

		[SerializeField]
		private Transform textEffectRootPool;

		[SerializeField]
		private Transform flickEffectRootPool;

		[SerializeField]
		private TextEffectTensionRatio textEffectTensionRatio;

		[SerializeField]
		private Transform particleRootPool;

		[SerializeField]
		private PasvSkillTelop skillTelop;

		[SerializeField]
		private TensionLevelUpTelop tensionTelop;

		[SerializeField]
		private DressSkillTelop dressTelop;

		[SerializeField]
		private DanceTrickSkillInfoUI trickSkillInfoUI;

		[SerializeField]
		private DanceTrickSkillCommondUI trickSkillCommondUI;

		[SerializeField]
		private SeConstants flickSE;

		private DancePhasePlay phase;

		private DanceSetting.PointTable pointTable;

		private readonly List<Note> tmpNotes;

		private int lastCheckFrame;

		private NotePool tapNotePool;

		private TextEffectPool textPerfectEffectPool;

		private TextEffectPool textGreatEffectPool;

		private ParticlePool[] flickParticlePools;

		private Dictionary<int, ParticlePool> notePools;

		private int tensionLevel;

		private int tensionPoint;

		private bool isTensionZoomMove;

		private bool isTensionZoomForce;

		private Vector3 tensionZoomPosition;

		private Quaternion tensionZoomRotation;

		private Vector3 tensionZoomScale;

		private int tensionZoomStartFrame;

		private Vector3 tensionZoomStartPosition;

		private Quaternion tensionZoomStartRotation;

		private TapNote flickCheckHitNote;

		private List<PNote> perfectCheckNotes;

		[SerializeField]
		private GameObject tapNotePrefab;

		[SerializeField]
		private Sprite noteOutSprite;

		[SerializeField]
		private Sprite noteInSprite;

		[SerializeField]
		private Sprite noteOutSpriteTension;

		[SerializeField]
		private Sprite noteInSpriteTension;

		[SerializeField]
		private Sprite noteOutSpritePerfect;

		[SerializeField]
		private Sprite noteInSpritePerfect;

		[SerializeField]
		private GameObject[] notePrefabs;

		[SerializeField]
		private GameObject[] flickPrefabs;

		private Vector3 prevPosition;

		private Quaternion prevRotation;

		[SerializeField]
		private GameObject textEffectPrefab;

		[SerializeField]
		private GameObject textEffectPrefab2;

		[SerializeField]
		private TextEffectPointUITensionRatio pointUITensionRatio;

		private int autoPassedFramePerfect;

		public Action ChangeDressEndAction;

		private bool nextTensionUpWait;

		private VoiceConstants lastTrickVoice;

		private List<VoiceConstants> targetVoices;

		private int returnFrame;

		private bool returnWaitWithPerfectNotes;

		private bool returnBackNoteTensionOnly;

		private bool perfectBuffWait;

		private CancellationTokenSource textEffectCts;

		public PasvSkillTelop SkillTelop
		{
			get
			{
				return null;
			}
		}

		public TensionLevelUpTelop TensionTelop
		{
			get
			{
				return null;
			}
		}

		public DressSkillTelop DressTelop
		{
			get
			{
				return null;
			}
		}

		public DanceTrickSkillInfoUI TrickSkillInfoUI
		{
			get
			{
				return null;
			}
		}

		public DanceTrickSkillCommondUI TrickSkillCommondUI
		{
			get
			{
				return null;
			}
		}

		public TextEffectPointUITensionRatio PointUITensionRatio
		{
			get
			{
				return null;
			}
		}

		public bool IsChangeDress { get; private set; }

		public UniTask Initialize(DancePhasePlay phase)
		{
			return default(UniTask);
		}

		private UniTask<ParticlePool> CreateParticlePool(string path, Transform root)
		{
			return default(UniTask<ParticlePool>);
		}

		private UniTask<ParticlePool> CreateParticlePool(GameObject prefab, Transform root)
		{
			return default(UniTask<ParticlePool>);
		}

		private UniTask CreateNoteParticlePool(Transform root)
		{
			return default(UniTask);
		}

		private UniTask CreateAddNoteParticlePool(NoteJudge judge, NoteBase.NoteType noteType, bool isScreen, Transform root)
		{
			return default(UniTask);
		}

		private ParticlePool GetNoteParticlePool(NoteJudge judge, NoteBase.NoteType noteType, bool isScreen)
		{
			return null;
		}

		private int GetNotePoolKey(NoteJudge judge, NoteBase.NoteType noteType, bool isScreen)
		{
			return 0;
		}

		public void PlayLoop()
		{
		}

		public void PlayLoopPerfectNotes(bool backTension)
		{
		}

		private void PerfectQueueCheck()
		{
		}

		private void CheckSetNextStateTensionUpScene()
		{
		}

		private UniTask CheckNextStateTensionUpSceneWait()
		{
			return default(UniTask);
		}

		public void TentionUpSkillActive()
		{
		}

		public void UpdateCamera(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		public void OnTapped(TouchData touchData)
		{
		}

		public void OnFlickTimeout(TouchData touchData)
		{
		}

		public void OnFlicked(TouchData touchData, InputDirection direction)
		{
		}

		public void OnFlickStart(TouchData touchData, InputDirection direction)
		{
		}

		private bool CheckTrickSkill(InputDirection direction)
		{
			return false;
		}

		private bool CheckOnlyTrickSkill(InputDirection direction)
		{
			return false;
		}

		private UniTask ChangeChara(InputDirection direction, int frame)
		{
			return default(UniTask);
		}

		private UniTask PlayVoiceWith(VoiceConstants voice)
		{
			return default(UniTask);
		}

		private int GetTrickSkillId(InputDirection direction)
		{
			return 0;
		}

		private int GetActorIndex(InputDirection direction)
		{
			return 0;
		}

		public void Dispose()
		{
		}

		private void CreateNote(Note note)
		{
		}

		public void SetTensionZoomMove(bool force = false)
		{
		}

		private void TappedNote(TapNote note, TouchData touchData, bool isScreenTap, NoteJudge overJudge = NoteJudge.MISS)
		{
		}

		private void ReleasedHoldNoteImpl(TapNote note, bool isScreenTap, bool forceMiss)
		{
		}

		private ValueTuple<bool, bool> AddTension(TapNote note, bool isScreenTap, DanceSetting.PointData pointData, DanceSetting.PointData pointData2 = null)
		{
			return default(ValueTuple<bool, bool>);
		}

		private void TappedNoteImpl(TapNote note, bool isScreenTap, bool isVoice, SeConstants seId, TextEffectPool textEffectPool, ParticlePool assessmentPool, bool isHitParticle, DanceSetting.PointData pointData, NoteJudge judge)
		{
		}

		private void NoteEffect(TapNote note, bool isScreenTap, bool isVoice, SeConstants seId, TextEffectPool textEffectPool, ParticlePool assessmentPool, bool isHitParticle, float zoom = 1f)
		{
		}

		private VoiceConstants ChoiceVoiceId(VoiceConstants[] ids, VoiceConstants prevId)
		{
			return VoiceConstants.NONE;
		}

		private void PlayFlickSE(bool flickSESetting)
		{
		}

		private void StopFlickSE(bool flickSESetting)
		{
		}

		public void SetReturnFrame(int frame, bool withNotePerfect, bool isTensionOnlyUp)
		{
		}

		public void DisactivateAllNote(bool existenceNotePerfect)
		{
		}

		public bool IsNotesLeft()
		{
			return false;
		}

		public void PauseEffect()
		{
		}

		public void ResumeEffect()
		{
		}
	}
}
