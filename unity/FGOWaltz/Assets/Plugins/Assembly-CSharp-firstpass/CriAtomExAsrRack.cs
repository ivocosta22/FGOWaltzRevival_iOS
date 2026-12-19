using System;
using System.Runtime.InteropServices;

public class CriAtomExAsrRack : CriDisposable
{
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct Config
	{
		public float serverFrequency;

		public int numBuses;

		public int outputChannels;

		public int outputSamplingRate;

		public CriAtomEx.SoundRendererType soundRendererType;

		public int outputRackId;

		public IntPtr context;
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	public struct PlatformConfig
	{
		public byte reserved;
	}

	public static int defaultRackId;

	private int _rackId;

	public int rackId
	{
		get
		{
			return 0;
		}
	}

	public static Config defaultConfig
	{
		get
		{
			return default(Config);
		}
	}

	public CriAtomExAsrRack(Config config, PlatformConfig platformConfig)
	{
	}

	public override void Dispose()
	{
	}

	~CriAtomExAsrRack()
	{
	}

	[PreserveSig]
	private static extern int CRIWARE04B3A4F8([In] ref Config config, [In] ref PlatformConfig platformConfig);

	[PreserveSig]
	private static extern void criAtomExAsrRack_Destroy(int rackId);

	[PreserveSig]
	private static extern void criAtomExAsrRack_AttachDspBusSetting(int rackId, string setting, IntPtr work, int workSize);

	[PreserveSig]
	private static extern void criAtomExAsrRack_DetachDspBusSetting(int rackId);

	[PreserveSig]
	private static extern void criAtomExAsrRack_ApplyDspBusSnapshot(int rackId, string snapshotName, int timeMs);
}
