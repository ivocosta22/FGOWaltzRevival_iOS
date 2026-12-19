using System;
using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Atom
{
	[Serializable]
	public class CriAtomMixerBehaviour : PlayableBehaviour
	{
		internal PlayableDirector m_Director;

		internal IEnumerable<TimelineClip> m_Clips;

		internal CriAtomSource m_Bind;

		internal string m_AisacControls;

		private const int cScratchTimeIntervalMs = 200;

		private DateTime m_lastScrubTime;

		public Guid m_Guid { get; private set; }

		private static bool IsEditor
		{
			get
			{
				return false;
			}
		}

		public override void OnPlayableCreate(Playable playable)
		{
		}

		public override void OnGraphStop(Playable playable)
		{
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
		}
	}
}
