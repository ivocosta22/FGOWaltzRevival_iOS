using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Mana
{
	[Serializable]
	public class CriManaMixerBehaviour : PlayableBehaviour
	{
		private enum MovieMixerState
		{
			Preloading = 0,
			Ready = 1,
			Playing = 2,
			Stopping = 3,
			Stopped = 4,
			Seeking = 5,
			SeekStopping = 6,
			SeekStopped = 7
		}

		private enum ClipState
		{
			Idle = 0,
			Prepare = 1,
			Play = 2,
			Seek = 3
		}

		internal PlayableDirector m_PlayableDirector;

		internal IEnumerable<TimelineClip> m_clips;

		internal CriManaMovieMaterial m_boundMovieMaterial;

		private static double cPreloadTimeSec;

		private Guid? m_lastClipId;

		private MovieMixerState m_movieMixerState;

		private static bool IsEditMode
		{
			get
			{
				return false;
			}
		}

		private bool PlayMovie(CriManaClip clipAsset, int startFrame)
		{
			return false;
		}

		private bool PrepareMovie(CriManaClip clipAsset)
		{
			return false;
		}

		private bool StopMovie()
		{
			return false;
		}

		private bool StopForSeekMovie()
		{
			return false;
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
		}

		private IEnumerator seekPlaybackEnumerator()
		{
			return null;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
		}

		public override void OnGraphStart(Playable playable)
		{
		}

		public override void OnGraphStop(Playable playable)
		{
		}

		public override void OnPlayableCreate(Playable playable)
		{
		}

		public override void OnPlayableDestroy(Playable playable)
		{
		}
	}
}
