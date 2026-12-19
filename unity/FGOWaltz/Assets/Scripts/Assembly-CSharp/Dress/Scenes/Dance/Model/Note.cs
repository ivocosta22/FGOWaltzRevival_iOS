using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance.Model
{
	[Serializable]
	public class Note
	{
		public enum Type
		{
			TAP = 1,
			SLIDE = 2,
			HOLD = 3,
			SCENE_RETURN = 99
		}

		public enum Recommend
		{
			NONE = 0,
			UP = 1,
			DOWN = 2,
			RIGHT = 3,
			LEFT = 4
		}

		[Serializable]
		public class CollisionScale
		{
			public int frame;

			public float scale;

			public CollisionScale(int frame, float scale)
			{
			}
		}

		public Type type;

		public Vector3 pos;

		public int[] viewFrames;

		public float[] viewSizes;

		public Dictionary<NoteJudge, int> judgeFrames;

		public CollisionScale[] collisionScales;

		public Recommend recommend;

		[CompilerGenerated]
		private readonly int OriginalFrame__BackingField;

		public Vector3 posMovePass;

		public Vector3 posMoveEnd;

		public int OriginalFrameEnd;

		public static Vector3 illegalPos;

		private Spline splineX;

		private Spline splineY;

		public int OriginalFrame
		{
			[CompilerGenerated]
			get
			{
				return OriginalFrame__BackingField;
			}
		}

		public int StartFrame
		{
			get
			{
				return 0;
			}
		}

		public int EndFrame
		{
			get
			{
				return 0;
			}
		}

		public Note(int frame, Type type, float x, float y, float z, int[] viewFrames, float[] viewSizes, Dictionary<NoteJudge, int> judgeFrames, CollisionScale[] collisionScales, Recommend recommend)
		{
		}

		public Note(int frame, Type type, List<float> p1, int[] viewFrames, float[] viewSizes, Dictionary<NoteJudge, int> judgeFrames, CollisionScale[] collisionScales, Recommend recommend, List<float> p2, List<float> p3, int frameEnd)
		{
		}

		public Note(int frame, Type type)
		{
		}

		public NoteJudge JudgeFrom(int frame)
		{
			return NoteJudge.PERFECT;
		}

		public bool NoProcessBeforeJudgeFrom(int frame, out NoteJudge hitJudge)
		{
			hitJudge = default(NoteJudge);
			return false;
		}

		public NoteJudge HoldJudgeFrom(int frame)
		{
			return NoteJudge.PERFECT;
		}

		public float GetCollisionScale(int frame)
		{
			return 0f;
		}

		public override string ToString()
		{
			return null;
		}

		public bool IsNoteDisplayed(int currentFrame)
		{
			return false;
		}

		public bool IsNoteDisplayedWide(int startFrame, int endFrame)
		{
			return false;
		}

		public ValueTuple<float, float, bool> GetNoteSize(int frame)
		{
			return default(ValueTuple<float, float, bool>);
		}

		private void CheckAndMakeSplineTable()
		{
		}

		public Vector3 GetNoteMovingAxis(int frame)
		{
			return default(Vector3);
		}

		public bool GetNoteMovingNormal(int frame, ref Vector3 tmp)
		{
			return false;
		}

		public void ClearSpline()
		{
		}
	}
}
