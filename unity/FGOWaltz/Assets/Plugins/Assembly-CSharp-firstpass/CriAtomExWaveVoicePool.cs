using System;
using System.Runtime.InteropServices;

public class CriAtomExWaveVoicePool : CriAtomExVoicePool
{
	public CriAtomExWaveVoicePool(int numVoices, int maxChannels, int maxSamplingRate, bool streamingFlag, uint identifier = 0u)
	{
	}

	[PreserveSig]
	private static extern IntPtr criAtomExVoicePool_AllocateWaveVoicePool(ref VoicePoolConfig config, IntPtr work, int work_size);
}
