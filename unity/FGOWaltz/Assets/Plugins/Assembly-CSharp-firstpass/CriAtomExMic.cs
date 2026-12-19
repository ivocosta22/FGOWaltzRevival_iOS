using System;
using System.Runtime.InteropServices;

public class CriAtomExMic : CriDisposable
{
	[StructLayout((LayoutKind)0, Size = 2060)]
	public struct DeviceInfo
	{
		public string deviceId;

		public string deviceName;

		public uint deviceFlags;

		public int maxChannels;

		public int maxSamplingRate;
	}

	[StructLayout((LayoutKind)0, Size = 40)]
	public struct Config
	{
		public string deviceId;

		public uint flags;

		public int numChannels;

		public int samplingRate;

		public uint frameSize;

		public uint bufferingTime;

		public IntPtr context;

		public static Config Default
		{
			get
			{
				return default(Config);
			}
		}
	}

	public class Effect
	{
		public IntPtr handle { get; private set; }

		public IntPtr afxInstance { get; private set; }

		public Effect(IntPtr handle, IntPtr afxInstance)
		{
		}
	}

	private const string errorInvalidHandle = "[CRIWARE] Invalid native handle of CriAtomMic.";

	private const string errorAlreadyInitialized = "[CRIWARE] CriAtomMic module is already initialized.";

	private const string errorNotInitialized = "[CRIWARE] CriAtomMic module is not initialized.";

	private IntPtr handle;

	private IntPtr[] bufferPointers;

	private CriAudioWriteStream outputWriteStream;

	public static bool isInitialized { get; private set; }

	public static void InitializeModule()
	{
	}

	public static void FinalizeModule()
	{
	}

	public static DeviceInfo[] GetDevices()
	{
		return null;
	}

	public static DeviceInfo? GetDefaultDevice()
	{
		return null;
	}

	public static bool IsFormatSupported(Config config)
	{
		return false;
	}

	public static CriAtomExMic Create(Config? config = null)
	{
		return null;
	}

	private CriAtomExMic(IntPtr handle)
	{
	}

	public override void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}

	public void Start()
	{
	}

	public void Stop()
	{
	}

	public int GetNumChannels()
	{
		return 0;
	}

	public int GetSamplingRate()
	{
		return 0;
	}

	public uint GetNumBufferredSamples()
	{
		return 0u;
	}

	public uint ReadData(float[] bufferMono)
	{
		return 0u;
	}

	public uint ReadData(float[] bufferL, float[] bufferR)
	{
		return 0u;
	}

	public void SetOutputWriteStream(CriAudioWriteStream stream)
	{
	}

	public CriAudioReadStream GetOutputReadStream()
	{
		return null;
	}

	public Effect AttachEffect(IntPtr afxInterface, float[] configParameters)
	{
		return null;
	}

	public void DetachEffect(Effect effect)
	{
	}

	public void SetEffectParameter(Effect effect, int parameterIndex, float parameterValue)
	{
	}

	public float GetEffectParameter(Effect effect, int parameterIndex)
	{
		return 0f;
	}

	public void SetEffectBypass(Effect effect, bool bypass)
	{
	}

	public void UpdateEffectParameters(Effect effect)
	{
	}

	[PreserveSig]
	private static extern void criAtomMicUnity_Initialize();

	[PreserveSig]
	private static extern void criAtomMicUnity_Finalize();

	[PreserveSig]
	private static extern int criAtomMic_GetNumDevices();

	[PreserveSig]
	private static extern bool criAtomMic_GetDevice(int index, out DeviceInfo info);

	[PreserveSig]
	private static extern bool criAtomMic_GetDefaultDevice(out DeviceInfo info);

	[PreserveSig]
	private static extern bool criAtomMic_IsFormatSupported([In] ref Config config);

	[PreserveSig]
	private static extern IntPtr criAtomMic_Create([In] ref Config config, IntPtr work, int work_size);

	[PreserveSig]
	private static extern void criAtomMic_Destroy(IntPtr mic);

	[PreserveSig]
	private static extern void criAtomMic_Start(IntPtr mic);

	[PreserveSig]
	private static extern void criAtomMic_Stop(IntPtr mic);

	[PreserveSig]
	private static extern int criAtomMic_GetNumChannels(IntPtr mic);

	[PreserveSig]
	private static extern int criAtomMic_GetSamplingRate(IntPtr mic);

	[PreserveSig]
	private static extern uint criAtomMic_GetNumBufferredSamples(IntPtr mic);

	[PreserveSig]
	private static extern uint criAtomMic_ReadData(IntPtr mic, IntPtr[] data, uint num_samples);

	[PreserveSig]
	private static extern void criAtomMic_SetOutputWriteStream(IntPtr mic, IntPtr stream_cbfunc, IntPtr stream_ptr);

	[PreserveSig]
	private static extern IntPtr criAtomMic_GetOutputReadStream();

	[PreserveSig]
	private static extern int criAtomMic_CalculateWorkSizeForEffect(IntPtr mic, IntPtr afx_interface, float[] config_parameters, uint num_config_parameters);

	[PreserveSig]
	private static extern IntPtr criAtomMic_AttachEffect(IntPtr mic, IntPtr afx_interface, float[] config_parameters, uint num_config_parameters, IntPtr work, int work_size);

	[PreserveSig]
	private static extern void criAtomMic_DetachEffect(IntPtr mic, IntPtr effect);

	[PreserveSig]
	private static extern IntPtr criAtomMic_GetEffectInstance(IntPtr mic, IntPtr effect);

	[PreserveSig]
	private static extern void criAtomMic_SetEffectBypass(IntPtr mic, IntPtr effect, bool bypass);

	[PreserveSig]
	private static extern void criAtomMic_SetEffectParameter(IntPtr mic, IntPtr effect, uint parameter_index, float parameter_value);

	[PreserveSig]
	private static extern float criAtomMic_GetEffectParameter(IntPtr mic, IntPtr effect, uint parameter_index);

	[PreserveSig]
	private static extern void criAtomMic_UpdateEffectParameters(IntPtr mic, IntPtr effect);
}
