using System;
using System.Runtime.InteropServices;

public static class CriAtomExBeatSync
{
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct Info
	{
		public IntPtr playerHn;

		public uint playbackId;

		public uint barCount;

		public uint beatCount;

		public float beatProgress;

		public float bpm;

		public uint numBeats;
	}

	public delegate void CbFunc(ref Info info);

	public static void SetCallback(CbFunc func)
	{
	}
}
