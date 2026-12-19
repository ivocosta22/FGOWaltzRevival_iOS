using System;
using Dress.Core.Input;
using Dress.Scenes.Dance.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.Notes
{
	public class TapNote : NoteBase
	{
		public enum State
		{
			NONE = -1,
			START = 0,
			WAIT = 1,
			END = 2,
			VANISH = 3,
			HOLD = 997,
			HOLDEND = 998,
			HOLDVANISH = 999
		}

		[SerializeField]
		private GameObject bestObject;

		[SerializeField]
		private GameObject frameObject;

		private RectTransform bestRectTransform;

		private readonly float[] bestScales;

		private Vector3 bestScaleTmp;

		private Material bestMaterial;

		private RectTransform frameRectTransform;

		private readonly float[] frameScales;

		private Vector3 frameScaleTmp;

		private Material frameMaterial;

		[SerializeField]
		private GameObject holdObject;

		[SerializeField]
		private Image bestImage;

		[SerializeField]
		private Image frameImage;

		[SerializeField]
		private Image holdImage;

		[SerializeField]
		private Image baseImage;

		[SerializeField]
		private SlideMesh slideComponent;

		private readonly float[] collisionRadiuses;

		private float collisionRadius;

		[SerializeField]
		private float collisionScale;

		private TouchData touchData;

		private bool isScreenHold;

		private Action<TapNote, bool, bool> releasedHoldNoteImpl;

		private Vector2 adjustTemp;

		public bool IsCollision
		{
			get
			{
				return false;
			}
		}

		public int TapFrame { get; private set; }

		public int HoldFrame
		{
			get
			{
				return 0;
			}
		}

		public bool IsTap
		{
			get
			{
				return false;
			}
		}

		private void Awake()
		{
		}

		protected override void ActivateImpl()
		{
		}

		public override void ChangeSprite(Sprite bestSprite, Sprite frameSprite)
		{
		}

		protected override void DisactivateImpl()
		{
		}

		public void StartHold(TouchData data, bool isScreenTap, Action<TapNote, bool, bool> releasedImpl)
		{
		}

		public void ResetHold()
		{
		}

		protected override bool UpdateImpl()
		{
			return false;
		}

		private bool HoldNoteHold()
		{
			return false;
		}

		private bool StateCheckOnUpdate(ref State state, ref int stateFrame, ref int stateElapsed, ref float fillAmount)
		{
			return false;
		}

		private void UpdateOnUpdate(State state, int stateFrame, int stateElapsed, float fillAmount)
		{
		}

		private void HoldStatusCheckOnUpdate(State state)
		{
		}

		private float UpdateRingView(GameObject ringObject, bool visible, float ratio, float min, float max, AnimationCurve curve, Vector3 tmp)
		{
			return 0f;
		}

		private float CalcRingScale(float ratio, float min, float max, AnimationCurve curve)
		{
			return 0f;
		}

		public override bool CheckHit(Vector2 pos, bool isHoldCheck = false)
		{
			return false;
		}

		private Vector2 AdjustAxis(Vector2 pos)
		{
			return default(Vector2);
		}

		public NoteJudge Judge()
		{
			return NoteJudge.PERFECT;
		}

		public bool NoProcessBeforeJudge(out NoteJudge judge)
		{
			judge = default(NoteJudge);
			return false;
		}

		public NoteJudge JudgeHoldStart()
		{
			return NoteJudge.PERFECT;
		}

		public bool NoProcessBeforeJudgeHoldStart(out NoteJudge judge)
		{
			judge = default(NoteJudge);
			return false;
		}

		public NoteJudge JudgeHoldEnd()
		{
			return NoteJudge.PERFECT;
		}

		public Note.Type GetNoteType()
		{
			return (Note.Type)0;
		}
	}
}
