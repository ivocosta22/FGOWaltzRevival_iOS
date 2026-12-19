using System;
using System.Collections.Generic;

namespace CriTimeline.Atom
{
	public class CriAtomTimelinePreviewer : IDisposable
	{
		private struct PlayerSource
		{
			public readonly CriAtomExPlayer player;

			public readonly CriAtomEx3dSource source3d;

			public PlayerSource(CriAtomEx3dListener listener)
			{
				player = null;
				source3d = null;
			}
		}

		private static CriAtomTimelinePreviewer instance;

		private CriAtom atom;

		private string lastAcfFile;

		private Dictionary<string, CriAtomExAcb> acbTable;

		private Dictionary<Guid, PlayerSource> playerTable;

		private CriAtomEx3dListener listener3d;

		public static CriAtomTimelinePreviewer Instance
		{
			get
			{
				return null;
			}
		}

		public static bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		public static void InstanceDispose()
		{
		}

		public CriAtomExPlayer GetPlayer(Guid trackId)
		{
			return null;
		}

		public void SetCue(Guid trackId, CriAtomExAcb acb, string cueName)
		{
		}

		public CriAtomExAcb GetAcb(string cueSheetName)
		{
			return null;
		}

		public CriAtomExPlayback Play(Guid trackId)
		{
			return default(CriAtomExPlayback);
		}

		public void StopTrack(Guid trackId, bool stopWithoutRelease = true)
		{
		}

		public void StopAllTracks(bool stopWithoutRelease = true)
		{
		}

		public void SetStartTime(Guid trackId, long startTimeMs)
		{
		}

		public void SetVolume(Guid trackId, float volume)
		{
		}

		public void SetPitch(Guid trackId, float pitch)
		{
		}

		public void SetAISAC(Guid trackId, string controlName, float value)
		{
		}

		public void PlayerUpdateParameter(Guid trackId, CriAtomExPlayback atomExPlayback)
		{
		}

		~CriAtomTimelinePreviewer()
		{
		}

		public void Dispose()
		{
		}

		private void Dispose(bool disposing)
		{
		}
	}
}
