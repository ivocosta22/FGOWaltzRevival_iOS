using System;
using System.Runtime.InteropServices;

public class CriAtomExOutputAnalyzer : CriDisposable
{
	public delegate void PcmCaptureCallback(float[] dataL, float[] dataR, int numChannels, int numData);

	[StructLayout((LayoutKind)0, Size = 24)]
	public struct Config
	{
		public bool enableLevelmeter;

		public bool enableSpectrumAnalyzer;

		public bool enablePcmCapture;

		public bool enablePcmCaptureCallback;

		public int numSpectrumAnalyzerBands;

		public int numCapturedPcmSamples;
	}

	protected delegate void InternalPcmCaptureCallback(IntPtr dataL, IntPtr dataR, int numChannels, int numData);

	public const int MaximumSpectrumBands = 512;

	protected IntPtr handle;

	protected CriAtomExPlayer player;

	protected string busName;

	protected int numBands;

	protected int numCapturedPcmSamples;

	protected PcmCaptureCallback userPcmCaptureCallback;

	protected float[] dataL;

	protected float[] dataR;

	protected const int pcmCapturerNumMaxData = 512;

	protected static IntPtr InternalCallbackFunctionPointer;

	protected static InternalPcmCaptureCallback DelegateObject;

	protected static float[] DataL;

	protected static float[] DataR;

	protected static PcmCaptureCallback UserPcmCaptureCallback;

	public IntPtr nativeHandle
	{
		get
		{
			return (IntPtr)0;
		}
	}

	public CriAtomExOutputAnalyzer(Config config)
	{
	}

	public override void Dispose()
	{
	}

	protected void Dispose(bool disposing)
	{
	}

	public bool AttachExPlayer(CriAtomExPlayer player)
	{
		return false;
	}

	public void DetachExPlayer()
	{
	}

	public bool AttachDspBus(string busName)
	{
		return false;
	}

	public void DetachDspBus()
	{
	}

	public float GetRms(int channel)
	{
		return 0f;
	}

	public void GetSpectrumLevels(ref float[] levels)
	{
	}

	public void GetPcmData(ref float[] data, int ch)
	{
	}

	public void SetPcmCaptureCallback(PcmCaptureCallback callback)
	{
	}

	public void ExecutePcmCaptureCallback()
	{
	}

	[Obsolete]
	public void ExecutePcmCaptureCallback(PcmCaptureCallback callback)
	{
	}

	protected CriAtomExOutputAnalyzer()
	{
	}

	~CriAtomExOutputAnalyzer()
	{
	}

	protected void InitializeWithConfig(Config config)
	{
	}

	private static void Callback(IntPtr ptrL, IntPtr ptrR, int numChannels, int numData)
	{
	}

	[PreserveSig]
	protected static extern IntPtr criAtomExOutputAnalyzer_Create([In] ref Config config);

	[PreserveSig]
	protected static extern void criAtomExOutputAnalyzer_Destroy(IntPtr analyzer);

	[PreserveSig]
	protected static extern void criAtomExOutputAnalyzer_AttachExPlayer(IntPtr analyzer, IntPtr player);

	[PreserveSig]
	protected static extern void criAtomExOutputAnalyzer_DetachExPlayer(IntPtr analyzer, IntPtr player);

	[PreserveSig]
	protected static extern void criAtomExOutputAnalyzer_AttachDspBusByName(IntPtr analyzer, string busName);

	[PreserveSig]
	protected static extern void criAtomExOutputAnalyzer_DetachDspBusByName(IntPtr analyzer, string busName);

	[PreserveSig]
	protected static extern float criAtomExOutputAnalyzer_GetRms(IntPtr analyzer, int channel);

	[PreserveSig]
	protected static extern IntPtr criAtomExOutputAnalyzer_GetSpectrumLevels(IntPtr analyzer);

	[PreserveSig]
	protected static extern IntPtr criAtomExOutputAnalyzer_GetPcmData(IntPtr analyzer, int ch);

	[PreserveSig]
	protected static extern void criAtomExOutputAnalyzer_ExecuteQueuedPcmCapturerCallbacks(IntPtr analyzer, IntPtr callback);
}
