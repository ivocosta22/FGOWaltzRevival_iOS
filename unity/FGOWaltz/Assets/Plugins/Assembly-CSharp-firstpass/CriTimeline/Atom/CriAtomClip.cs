using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Atom
{
	public class CriAtomClip : PlayableAsset, ITimelineClipAsset
	{
		public string cueSheet;

		public string cueName;

		public bool stopWithoutRelease;

		public bool muted;

		public bool ignoreBlend;

		public CriAtomBehaviour templateBehaviour;

		[SerializeField]
		[HideInInspector]
		private double clipDuration;

		public ClipCaps clipCaps
		{
			get
			{
				return ClipCaps.None;
			}
		}

		public override double duration
		{
			get
			{
				return 0.0;
			}
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return default(Playable);
		}

		public void SetClipDuration(double clipDuration)
		{
		}
	}
}
