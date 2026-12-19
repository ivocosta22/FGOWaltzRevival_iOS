using System.Runtime.InteropServices;

public static class CriAtomExDebug
{
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct ResourcesInfo
	{
		public CriAtomEx.ResourceUsage virtualVoiceUsage;

		public CriAtomEx.ResourceUsage sequenceUsage;

		public CriAtomEx.ResourceUsage sequenceTrackUsage;

		public CriAtomEx.ResourceUsage sequenceTrackItemUsage;
	}

	public static void GetResourcesInfo(out ResourcesInfo resourcesInfo)
	{
		resourcesInfo = default(ResourcesInfo);
	}

	[PreserveSig]
	private static extern void criAtomExDebug_GetResourcesInfo(out ResourcesInfo resourcesInfo);
}
