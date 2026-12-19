using System;
using System.Collections.Generic;
using Dress.Core.Common;
using Dress.PasvSkill;
using Dress.Scenes.Dance.Model;
using UnityEngine;

namespace Dress.Scenes.Dance.Notes
{
	public abstract class NoteBase : MonoBehaviour
	{
		public enum NoteType
		{
			NOMAL = 0,
			TENSION_UP = 1,
			PERFECT_UP = 2,
			DRESSSKILL = 3
		}

		protected FrameProvider frameProvider;

		protected NoteSetting noteSetting;

		private NotePool notePool;

		protected Action<NoteBase, bool> onVanished;

		protected Note note;

		private Vector3 localScale;

		private NoteType noteType;

		private Vector3 lastNotePos;

		public int StartFrame { get; private set; }

		public int LivedFrame
		{
			get
			{
				return 0;
			}
		}

		public NoteType NType
		{
			get
			{
				return NoteType.NOMAL;
			}
		}

		public float BuffTension { get; private set; }

		public float BuffPerfect { get; private set; }

		public PasvSkillSetting.PasvSkillType LastPasvSkillType { get; private set; }

		public List<PasvSkillSetting.PasvSkillType> ActiveSkillTypes { get; private set; }

		public bool IsActivated
		{
			get
			{
				return false;
			}
		}

		public void Initialize(FrameProvider frameProvider, NoteSetting noteSetting, NotePool notePool, Action<NoteBase, bool> onVanished)
		{
		}

		public void Activate(Note note, NoteType noteType, Sprite inSprite, Sprite outSprite, float buffTension, float buffPerfect, PasvSkillSetting.PasvSkillType lastPasvSkillType, List<PasvSkillSetting.PasvSkillType> activeSkillTypes, int startOffsetFrame = 0)
		{
		}

		protected abstract void ActivateImpl();

		public abstract void ChangeSprite(Sprite inSprite, Sprite outSprite);

		public void Disactivate(bool touch)
		{
		}

		protected abstract void DisactivateImpl();

		private void Update()
		{
		}

		protected abstract bool UpdateImpl();

		public abstract bool CheckHit(Vector2 pos, bool isHoldCheck = false);

		public bool IsSameTimingNote(NoteBase d)
		{
			return false;
		}

		public int GetPerfectJudgeFrame()
		{
			return 0;
		}

		public Vector3 GetPos()
		{
			return default(Vector3);
		}
	}
}
