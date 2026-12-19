using System;
using System.Collections.Generic;
using Dress.Scenes.Dance.Model;
using OneLine;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	[Serializable]
	public class NoteSetting
	{
		[Separator]
		[SerializeField]
		private float viewSizeStart;

		[SerializeField]
		private float viewSizeMiddle;

		[SerializeField]
		private float viewSizeEnd;

		[SerializeField]
		private AnimationCurve viewSizeCurveStart;

		[SerializeField]
		private AnimationCurve viewSizeCurveEnd;

		private float[] viewSizes;

		[Separator]
		[SerializeField]
		private bool isBeatBasedJudge;

		[SerializeField]
		private float viewBeatStart;

		[SerializeField]
		private float viewBeatWait;

		[SerializeField]
		private float viewBeatEnd;

		[SerializeField]
		private float viewBeatVanish;

		[SerializeField]
		private int viewFrameStart;

		[SerializeField]
		private int viewFrameWait;

		[SerializeField]
		private int viewFrameEnd;

		[SerializeField]
		private int viewFrameVanish;

		private int[] viewFrames;

		[Separator]
		[SerializeField]
		private float judgeBeatPerfect;

		[SerializeField]
		private float judgeBeatGreat;

		[SerializeField]
		private float judgeBeatGood;

		[SerializeField]
		private float judgeBeatMiss;

		[SerializeField]
		private int judgeFramePerfect;

		[SerializeField]
		private int judgeFrameGreat;

		[SerializeField]
		private int judgeFrameGood;

		[SerializeField]
		private int judgeFrameMiss;

		private Dictionary<NoteJudge, int> judgeFrames;

		[Separator]
		[SerializeField]
		public Note.CollisionScale[] collisionScales;

		public AnimationCurve ViewSizeCurveStart => viewSizeCurveStart;

		public AnimationCurve ViewSizeCurveEnd => viewSizeCurveEnd;

		public float[] GetViewSizes()
		{
			return null;
		}

		// Ported from the ISIL (Rebuild): beat-based settings scale by the song's frames per beat
		// (DressHelper.BeatToFrame: 3600 / bpm), truncating like the original's FCVTZS.
		public int[] GetViewFrames(int beatFrames)
		{
			if (isBeatBasedJudge)
				return new[] { (int)(float)(viewBeatStart * beatFrames), (int)(float)(viewBeatWait * beatFrames), (int)(float)(viewBeatEnd * beatFrames), (int)(float)(viewBeatVanish * beatFrames) };
			return new[] { viewFrameStart, viewFrameWait, viewFrameEnd, viewFrameVanish };
		}

		public Dictionary<NoteJudge, int> GetJudgeFrames(int beatFrames)
		{
			if (isBeatBasedJudge)
				return new Dictionary<NoteJudge, int>
				{
					[NoteJudge.PERFECT] = (int)(float)(judgeBeatPerfect * beatFrames),
					[NoteJudge.GREAT] = (int)(float)(judgeBeatGreat * beatFrames),
					[NoteJudge.GOOD] = (int)(float)(judgeBeatGood * beatFrames),
					[NoteJudge.MISS] = (int)(float)(judgeBeatMiss * beatFrames),
				};
			return new Dictionary<NoteJudge, int>
			{
				[NoteJudge.PERFECT] = judgeFramePerfect, [NoteJudge.GREAT] = judgeFrameGreat,
				[NoteJudge.GOOD] = judgeFrameGood, [NoteJudge.MISS] = judgeFrameMiss,
			};
		}

		public float ViewSizeStart => viewSizeStart;
		public float ViewSizeMiddle => viewSizeMiddle;
		public float ViewSizeEnd => viewSizeEnd;

		public void ResetCache()
		{
		}
	}
}
