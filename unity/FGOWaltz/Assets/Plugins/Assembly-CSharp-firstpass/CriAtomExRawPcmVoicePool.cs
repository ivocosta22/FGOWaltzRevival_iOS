using System;
using System.Runtime.InteropServices;

public class CriAtomExRawPcmVoicePool : CriAtomExVoicePool
{
	public enum RawPcmFormat
	{
		Sint16 = 0,
		Float32 = 1
	}

	[StructLayout((LayoutKind)0, Size = 20)]
	protected struct RawPcmPlayerConfig
	{
		public RawPcmFormat format;

		public int maxChannels;

		public int maxSamplingRate;

		public int soundRendererType;

		public int decodeLatency;
	}

	[StructLayout((LayoutKind)0, Size = 28)]
	protected struct RawPcmVoicePoolConfig
	{
		public uint identifier;

		public int numVoices;

		public RawPcmPlayerConfig playerConfig;
	}

	public CriAtomExRawPcmVoicePool(int numVoices, int maxChannels, int maxSamplingRate, RawPcmFormat format, uint identifier = 0u)
	{
	}

	[PreserveSig]
	private static extern IntPtr criAtomExVoicePool_AllocateRawPcmVoicePool(ref RawPcmVoicePoolConfig config, IntPtr work, int work_size);
}
