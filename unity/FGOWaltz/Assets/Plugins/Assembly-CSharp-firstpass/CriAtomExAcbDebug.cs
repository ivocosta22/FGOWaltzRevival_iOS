using System;
using System.Runtime.InteropServices;

public static class CriAtomExAcbDebug
{
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct AcbInfo
	{
		public string name;

		public uint size;

		public uint version;

		public CriAtomEx.CharacterEncoding characterEncoding;

		public float volume;

		public int numCues;
	}

	[StructLayout((LayoutKind)0, Size = 32)]
	private struct AcbInfoForMarshaling
	{
		public IntPtr namePtr;

		public uint size;

		public uint version;

		public CriAtomEx.CharacterEncoding characterEncoding;

		public float volume;

		public int numCues;

		public void Convert(out AcbInfo x)
		{
			x = default(AcbInfo);
		}
	}

	public static bool GetAcbInfo(CriAtomExAcb acb, out AcbInfo acbInfo)
	{
		acbInfo = default(AcbInfo);
		return false;
	}

	[PreserveSig]
	private static extern int criAtomExAcb_GetAcbInfo(IntPtr acbHn, out AcbInfoForMarshaling acbInfo);
}
