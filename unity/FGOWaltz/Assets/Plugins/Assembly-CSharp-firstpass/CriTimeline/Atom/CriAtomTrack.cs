using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Atom
{
	public class CriAtomTrack : TrackAsset
	{
		public string m_AisacControls;

		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject owner, int inputCount)
		{
			return default(Playable);
		}
	}
}
