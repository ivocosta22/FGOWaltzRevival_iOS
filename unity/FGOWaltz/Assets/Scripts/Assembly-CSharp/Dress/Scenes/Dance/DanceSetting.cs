using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Data;
using Dress.Core.Sound;
using Dress.DressSkill;
using Dress.PasvSkill;
using Dress.Scenes.Dance.Model;
using OneLine;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	[CreateAssetMenu]
	public class DanceSetting : ScriptableObject
	{
		[Serializable]
		public class NoteAdjust
		{
			[SerializeField]
			private int judgeFrameAdjustPerfect;

			[SerializeField]
			private int judgeFrameAdjustGreat;

			[SerializeField]
			private int judgeFrameAdjustGood;

			[SerializeField]
			private int judgeFrameAdjustMiss;

			private NoteSetting noteSetting;

			internal void SetNoteSetting(NoteSetting setting)
			{
				noteSetting = setting;
			}

			// global NoteSetting windows plus this song's per-judge adjustment (ported from the ISIL)
			public Dictionary<NoteJudge, int> GetJudgeFrames(int beatFrames)
			{
				var d = new Dictionary<NoteJudge, int>(noteSetting.GetJudgeFrames(beatFrames));
				d[NoteJudge.PERFECT] += judgeFrameAdjustPerfect;
				d[NoteJudge.GREAT] += judgeFrameAdjustGreat;
				d[NoteJudge.GOOD] += judgeFrameAdjustGood;
				d[NoteJudge.MISS] += judgeFrameAdjustMiss;
				return d;
			}

			public int[] GetViewFrames(int beatFrames)
			{
				return noteSetting.GetViewFrames(beatFrames);
			}

			public NoteSetting Setting => noteSetting;

			public float[] GetViewSize()
			{
				return null;
			}

			public Note.CollisionScale[] GetCollisionScales()
			{
				return null;
			}
		}

		[Serializable]
		public class DanceSettingNoteSet
		{
			[SerializeField]
			public SettingDifficulty difficulty;

			[SerializeField]
			public int noteHideDurationFrame;

			[SerializeField]
			public NoteAdjust tapNoteAdjust;

			[SerializeField]
			public NoteAdjust hightouchNoteAdjust;
		}

		[Serializable]
		public class PointData
		{
			public NoteJudge judge;

			public Note.Type type;

			public NoteJudgeTiming timing;

			public int normal;

			public int screen;

			public bool perfect;

			public bool combo;
		}

		[Serializable]
		public class PointTable
		{
			public Difficulty difficulty;

			[OneLineWithHeader]
			public PointData[] list;

			public PointData GetData(NoteJudge judge, Note.Type type = Note.Type.TAP, NoteJudgeTiming timing = NoteJudgeTiming.TAP)
			{
				foreach (var d in list)
					if (d.judge == judge && d.type == type && d.timing == timing)
						return d;
				return null;
			}
		}

		[Serializable]
		public class TensionZoomData
		{
			public int point;

			public float dollyRatio;
		}

		[Serializable]
		public class TensionZoomTable
		{
			public int minLevel;

			public int maxLevel;

			[OneLineWithHeader]
			public TensionZoomData[] list;
		}

		[Serializable]
		public class TensionZoomAdjustData
		{
			[SerializeField]
			private Vector3 normalPosition;

			[SerializeField]
			private Vector3 normalRotation;

			[SerializeField]
			private Vector3 dollyPosition;

			[SerializeField]
			private Vector3 dollyRotation;

			public Vector3 GetPosition(float ratio)
			{
				return default(Vector3);
			}

			public Quaternion GetRotation(float ratio)
			{
				return default(Quaternion);
			}
		}

		[Serializable]
		public class TensionUpSceneLevel
		{
			public int minLevel;

			public int maxLevel;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CReadSettingsInitialization_003Ed__66 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<DanceSetting> _003C_003Et__builder;

			public int songId;

			public Difficulty difficulty;

			private DanceSetting _003CsettingData_003E5__2;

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

		[Separator]
		[SerializeField]
		public SongConstants songId;

		[SerializeField]
		public int startFrame;

		[SerializeField]
		public int endFrame;

		[SerializeField]
		public int danceStartFrame;

		[SerializeField]
		public int bpm;

		[SerializeField]
		public int beatCount;

		[SerializeField]
		public int beatAdjustFrame;

		[Separator]
		[SerializeField]
		public List<DanceSettingNoteSet> noteSettingSets;

		[Separator]
		[SerializeField]
		private PointTable[] PointTables;

		[Separator]
		[SerializeField]
		private Vector3 appreciationPosition;

		[SerializeField]
		private Vector3 appreciationRotation;

		[Separator]
		[SerializeField]
		private TensionZoomTable[] tensionZoomTables;

		[SerializeField]
		private int tensionZoomMoveFrame;

		[SerializeField]
		private AnimationCurve tensionZoomMoveCurve;

		[SerializeField]
		private TensionZoomAdjustData tensionZoomAdjust;

		[Separator]
		[SerializeField]
		private Beat tensionUpSceneInCameraMoveBeat;

		[SerializeField]
		private float tensionUpSceneInCameraMoveLength;

		[SerializeField]
		private AnimationCurve tensionUpSceneInCameraMoveCurve;

		[SerializeField]
		private Beat tensionUpSceneInCrossFadeBeat;

		[SerializeField]
		private Beat tensionUpSceneOutCameraMoveBeat;

		[SerializeField]
		private float tensionUpSceneOutCameraMoveLength;

		[SerializeField]
		private AnimationCurve tensionUpSceneOutCameraMoveCurve;

		[SerializeField]
		private Beat tensionUpSceneOutCrossFadeBeat;

		[SerializeField]
		private Beat tensionUpSceneBeat;

		[SerializeField]
		[OneLineWithHeader]
		private TensionUpSceneLevel[] tensionUpSceneLevelList;

		[Separator]
		[SerializeField]
		private CharacterVoiceDelaySetting[] tensionUpSceneVoiceDelaySettings;

		[Separator]
		[SerializeField]
		public DressSkillOverrideSet[] overrideDressSkillSettings;

		[Separator]
		[SerializeField]
		public PasvSkillOverrideSetting[] overridePasvSettings;

		[Separator]
		[SerializeField]
		public List<NoteOverrrideSettingSet> overrideNoteSettings;

		[SerializeField]
		private bool isStartEyeBlinkDisabled;

		[SerializeField]
		private bool isResultEyeBlinkDisabled;

		public static readonly MasterDataCache<int, DanceSetting> Cache;

		public int TensionZoomMoveFrame
		{
			get
			{
				return 0;
			}
		}

		public AnimationCurve TensionZoomMoveCurve
		{
			get
			{
				return null;
			}
		}

		public TensionZoomAdjustData TensionZoomAdjust
		{
			get
			{
				return null;
			}
		}

		public Beat TensionUpSceneInCameraMoveBeat
		{
			get
			{
				return null;
			}
		}

		public float TensionUpSceneInCameraMoveLength
		{
			get
			{
				return 0f;
			}
		}

		public AnimationCurve TensionUpSceneInCameraMoveCurve
		{
			get
			{
				return null;
			}
		}

		public Beat TensionUpSceneInCrossFadeBeat
		{
			get
			{
				return null;
			}
		}

		public Beat TensionUpSceneOutCameraMoveBeat
		{
			get
			{
				return null;
			}
		}

		public float TensionUpSceneOutCameraMoveLength
		{
			get
			{
				return 0f;
			}
		}

		public AnimationCurve TensionUpSceneOutCameraMoveCurve
		{
			get
			{
				return null;
			}
		}

		public Beat TensionUpSceneOutCrossFadeBeat
		{
			get
			{
				return null;
			}
		}

		public Beat TensionUpSceneBeat
		{
			get
			{
				return null;
			}
		}

		public bool IsStartEyeBlinkDisabled
		{
			get
			{
				return false;
			}
		}

		public bool IsResultEyeBlinkDisabled
		{
			get
			{
				return false;
			}
		}

		public int GetNoteHideDurationFrame(Difficulty difficulty)
		{
			return 0;
		}

		// a set for this difficulty, else the ALL set (Rebuild port)
		public NoteAdjust GetNoteAdjust(Difficulty difficulty, bool isHighttouch)
		{
			DanceSettingNoteSet found = null;
			foreach (var s in noteSettingSets)
			{
				if ((int)s.difficulty == (int)difficulty) { found = s; break; }
				if (s.difficulty == SettingDifficulty.ALL && found == null) found = s;
			}
			if (found == null) return null;
			return isHighttouch ? found.hightouchNoteAdjust : found.tapNoteAdjust;
		}

		public PointTable GetPointTable(Difficulty difficulty)
		{
			foreach (var t in PointTables)
				if (t.difficulty == difficulty)
					return t;
			return null;
		}

		public Vector3 GetAppreciationPosition()
		{
			return default(Vector3);
		}

		public Quaternion GetAppreciationRotation()
		{
			return default(Quaternion);
		}

		public float GetTensionZoomRatio(int level, int point)
		{
			return 0f;
		}

		public int GetTensionUpSceneLevel(int level)
		{
			return 0;
		}

		public float GetTensionUpVoiceDelayFrame(string charaId, VoiceConstants voice)
		{
			return 0f;
		}

		public static UniTask<DanceSetting> ReadSettingsInitialization(int songId, Difficulty difficulty = Difficulty.NORMAL)
		{
			return default(UniTask<DanceSetting>);
		}

		public void SaveToJson()
		{
		}

		public Dictionary<int, int> GetDressSkillOverrideTriggerPerfectCounts(string charaNo, Difficulty difficulty)
		{
			return null;
		}

		public int GetDressSkillOverrideTriggerPerfectCount(string charaNo, Difficulty difficulty, int level)
		{
			return 0;
		}

		public PasvSkillOverrideSetting GetPasvSkillOverrideSetting(int id, Difficulty difficulty)
		{
			return null;
		}

		public NoteSetting GetNoteSetting(Difficulty difficulty, bool isHighttouch)
		{
			if (overrideNoteSettings == null) return null;
			foreach (var s in overrideNoteSettings)
			{
				if ((int)s.difficulty != (int)difficulty && s.difficulty != SettingDifficulty.ALL) continue;
				if (isHighttouch && s.isOverrideHighttouchNoteSetting) return s.hightouchNote;
				if (!isHighttouch && s.isOverrideNoteSetting) return s.tapNote;
			}
			return null;
		}
	}
}
