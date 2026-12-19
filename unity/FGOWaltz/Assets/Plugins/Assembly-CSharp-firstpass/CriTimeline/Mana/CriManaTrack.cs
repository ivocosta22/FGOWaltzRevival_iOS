using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Mana
{
	public class CriManaTrack : TrackAsset
	{
		public readonly Guid guid;

		private static Dictionary<int, Guid> bindDict;

		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			return default(Playable);
		}

		private void OnDestroy()
		{
		}

		private static void RemoveTrackFromBindDict(CriManaTrack trackAsset)
		{
		}
	}
}
