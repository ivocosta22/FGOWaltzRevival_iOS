using System.Runtime.InteropServices;

public static class CriAtomExLatencyEstimator
{
	public enum Status
	{
		Stop = 0,
		Processing = 1,
		Done = 2,
		Error = 3
	}

	[StructLayout((LayoutKind)0, Size = 8)]
	public struct EstimatorInfo
	{
		public Status status;

		public uint estimated_latency;
	}

	public static void InitializeModule()
	{
	}

	public static void FinalizeModule()
	{
	}

	public static EstimatorInfo GetCurrentInfo()
	{
		return default(EstimatorInfo);
	}

	[PreserveSig]
	private static extern void criAtomLatencyEstimator_Initialize_ANDROID();

	[PreserveSig]
	private static extern void criAtomLatencyEstimator_Finalize_ANDROID();

	[PreserveSig]
	private static extern EstimatorInfo criAtomLatencyEstimator_GetCurrentInfo_ANDROID();
}
