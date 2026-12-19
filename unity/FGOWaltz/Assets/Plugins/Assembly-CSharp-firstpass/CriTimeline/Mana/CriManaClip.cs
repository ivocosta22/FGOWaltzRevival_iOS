using System;
using System.Runtime.InteropServices;
using CriMana;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Mana
{
	public class CriManaClip : PlayableAsset, ITimelineClipAsset
	{
		[StructLayout((LayoutKind)0, Size = 36)]
		private struct MovieInfoStruct
		{
			public uint width;

			public uint height;

			public uint dispWidth;

			public uint dispHeight;

			public uint framerateN;

			public uint framerateD;

			public uint totalFrames;

			public CodecType _codecType;

			public CodecType _alphaCodecType;
		}

		public readonly Guid guid;

		public string m_moviePath;

		public bool m_loopWithinClip;

		[SerializeField]
		private double m_movieFrameRate;

		[SerializeField]
		private double m_clipDuration;

		public CriManaBehaviour m_manaBehaviour;

		private MovieInfoStruct? m_movieInfoStruct;

		public ClipCaps clipCaps
		{
			get
			{
				return ClipCaps.None;
			}
		}

		public bool IsMovieInfoReady
		{
			get
			{
				return false;
			}
		}

		public override double duration
		{
			get
			{
				return 0.0;
			}
		}

		private MovieInfoStruct? StructToMovieInfo(MovieInfo movieInfo)
		{
			return null;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return default(Playable);
		}

		public void ReplaceMovieInfo(MovieInfo movieInfo)
		{
		}

		public int GetSeekFrame(double seekTimeSec, bool loop)
		{
			return 0;
		}
	}
}
