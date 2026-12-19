using System;
using System.Runtime.InteropServices;

[StructLayout((LayoutKind)0, Size = 4)]
public struct CriAtomExPlayback
{
	public enum Status
	{
		Prep = 1,
		Playing = 2,
		Removed = 3
	}

	[StructLayout((LayoutKind)0, Size = 24)]
	public struct TrackInfo
	{
		public uint id;

		public CriAtomEx.CueType sequenceType;

		public IntPtr playerHn;

		public ushort trackNo;

		public ushort reserved;
	}

	public const uint invalidId = uint.MaxValue;

	public uint id { get; private set; }

	public Status status
	{
		get
		{
			return (Status)0;
		}
	}

	public long time
	{
		get
		{
			return 0L;
		}
	}

	public long timeSyncedWithAudio
	{
		get
		{
			return 0L;
		}
	}

	public CriAtomExPlayback(uint id)
	{
		this.id = 0u;
	}

	public void Stop(bool ignoresReleaseTime)
	{
	}

	public void Pause()
	{
	}

	public void Resume(CriAtomEx.ResumeMode mode)
	{
	}

	public bool IsPaused()
	{
		return false;
	}

	public bool GetFormatInfo(out CriAtomEx.FormatInfo info)
	{
		info = default(CriAtomEx.FormatInfo);
		return false;
	}

	public Status GetStatus()
	{
		return (Status)0;
	}

	public long GetTime()
	{
		return 0L;
	}

	public long GetTimeSyncedWithAudio()
	{
		return 0L;
	}

	public bool GetNumPlayedSamples(out long numSamples, out int samplingRate)
	{
		numSamples = default(long);
		samplingRate = default(int);
		return false;
	}

	public long GetSequencePosition()
	{
		return 0L;
	}

	public int GetCurrentBlockIndex()
	{
		return 0;
	}

	public bool GetTrackInfo(out TrackInfo info)
	{
		info = default(TrackInfo);
		return false;
	}

	public bool GetBeatSyncInfo(out CriAtomExBeatSync.Info info)
	{
		info = default(CriAtomExBeatSync.Info);
		return false;
	}

	public void SetNextBlockIndex(int index)
	{
	}

	public void Stop()
	{
	}

	public void StopWithoutReleaseTime()
	{
	}

	public void Pause(bool sw)
	{
	}

	[PreserveSig]
	private static extern void criAtomExPlayback_Stop(uint id);

	[PreserveSig]
	private static extern void criAtomExPlayback_StopWithoutReleaseTime(uint id);

	[PreserveSig]
	private static extern void criAtomExPlayback_Pause(uint id, bool sw);

	[PreserveSig]
	private static extern void criAtomExPlayback_Resume(uint id, CriAtomEx.ResumeMode mode);

	[PreserveSig]
	private static extern bool criAtomExPlayback_IsPaused(uint id);

	[PreserveSig]
	private static extern Status criAtomExPlayback_GetStatus(uint id);

	[PreserveSig]
	private static extern bool criAtomExPlayback_GetFormatInfo(uint id, out CriAtomEx.FormatInfo info);

	[PreserveSig]
	private static extern long criAtomExPlayback_GetTime(uint id);

	[PreserveSig]
	private static extern long criAtomExPlayback_GetTimeSyncedWithAudio(uint id);

	[PreserveSig]
	private static extern bool criAtomExPlayback_GetNumPlayedSamples(uint id, out long num_samples, out int sampling_rate);

	[PreserveSig]
	private static extern long criAtomExPlayback_GetSequencePosition(uint id);

	[PreserveSig]
	private static extern void criAtomExPlayback_SetNextBlockIndex(uint id, int index);

	[PreserveSig]
	private static extern int criAtomExPlayback_GetCurrentBlockIndex(uint id);

	[PreserveSig]
	private static extern bool criAtomExPlayback_GetPlaybackTrackInfo(uint id, out TrackInfo info);

	[PreserveSig]
	private static extern bool criAtomExPlayback_GetBeatSyncInfo(uint id, out CriAtomExBeatSync.Info info);
}
