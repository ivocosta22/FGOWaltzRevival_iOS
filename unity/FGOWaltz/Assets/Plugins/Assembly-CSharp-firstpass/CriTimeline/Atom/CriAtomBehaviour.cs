using System;
using UnityEngine.Playables;

namespace CriTimeline.Atom
{
	[Serializable]
	public class CriAtomBehaviour : PlayableBehaviour
	{
		public float volume;

		public float pitch;

		public float AISACValue;

		private static int cPreviewStopTimeMs;

		private CriAtomExAcb m_acb;

		private string m_lastCueSheetName;

		private bool _IsClipPlaying;

		private double _CueLength;

		public CriAtomExPlayback playback { get; private set; }

		public bool IsClipPlaying
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		public double CueLength
		{
			get
			{
				return 0.0;
			}
			private set
			{
			}
		}

		public override void OnGraphStop(Playable playable)
		{
		}

		public void Play(CriAtomSource atomSource, CriAtomClipPlayConfig config)
		{
		}

		public void PreviewPlay(Guid trackId, bool instantStop, CriAtomClipPlayConfig config)
		{
		}

		private void WaitAndStop()
		{
		}

		public void Stop(bool noReleaseTime = false)
		{
		}

		private double GetCueLengthSec(CriAtomExAcb acb, string cueName)
		{
			return 0.0;
		}
	}
}
