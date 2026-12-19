using System.Runtime.InteropServices;

public static class CriFsPlugin
{
	private static int initializationCount;

	private static bool isConfigured;

	public static int defaultInstallBufferSize;

	public static int installBufferSize;

	public static bool isInitialized
	{
		get
		{
			return false;
		}
	}

	public static void SetConfigParameters(int num_loaders, int num_binders, int num_installers, int argInstallBufferSize, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check)
	{
	}

	public static void SetConfigAdditionalParameters_ANDROID(int device_read_bps)
	{
	}

	public static void SetMemoryFileSystemThreadPriorityExperimentalAndroid(int prio)
	{
	}

	public static void SetDataDecompressionThreadPriorityExperimentalAndroid(int prio)
	{
	}

	public static void InitializeLibrary()
	{
	}

	public static bool IsLibraryInitialized()
	{
		return false;
	}

	public static void FinalizeLibrary()
	{
	}

	[PreserveSig]
	private static extern void CRIWAREB37DBD37(int num_loaders, int num_binders, int num_installers, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check);

	[PreserveSig]
	private static extern void CRIWARE5607FE7A();

	[PreserveSig]
	public static extern bool CRIWAREB2EB8B5F();

	[PreserveSig]
	private static extern void CRIWARE1692E4D8();

	[PreserveSig]
	public static extern uint CRIWARE48587738();

	[PreserveSig]
	public static extern uint criFsLoader_GetRetryCount();

	[PreserveSig]
	public static extern int criFs_GetNumBinds(ref int cur, ref int max, ref int limit);

	[PreserveSig]
	public static extern int criFs_GetNumUsedLoaders(ref int cur, ref int max, ref int limit);

	[PreserveSig]
	public static extern int criFs_GetNumUsedInstallers(ref int cur, ref int max, ref int limit);

	[PreserveSig]
	private static extern void criFsUnity_SetConfigAdditionalParameters_ANDROID(int device_read_bps);

	[PreserveSig]
	public static extern void criFsUnity_SetMemoryFileSystemThreadPriority_ANDROID(int prio);

	[PreserveSig]
	public static extern void criFsUnity_SetDataDecompressionThreadPriority_ANDROID(int prio);
}
