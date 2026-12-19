using System;
using System.Runtime.InteropServices;

public class CriFsWebInstaller : CriDisposable
{
	public enum Status
	{
		Stop = 0,
		Busy = 1,
		Complete = 2,
		Error = 3
	}

	public enum Error
	{
		None = 0,
		Timeout = 1,
		Memory = 2,
		LocalFs = 3,
		DNS = 4,
		Connection = 5,
		SSL = 6,
		HTTP = 7,
		Internal = 8
	}

	[StructLayout((LayoutKind)0, Size = 32)]
	public struct StatusInfo
	{
		public Status status;

		public Error error;

		public int httpStatusCode;

		public long contentsSize;

		public long receivedSize;
	}

	[StructLayout((LayoutKind)0, Size = 48)]
	public struct ModuleConfig
	{
		public uint numInstallers;

		public string proxyHost;

		public ushort proxyPort;

		public string userAgent;

		public uint inactiveTimeoutSec;

		public bool allowInsecureSSL;

		public bool crcEnabled;

		public ModulePlatformConfig platformConfig;
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	public struct ModulePlatformConfig
	{
		public byte reserved;

		public static ModulePlatformConfig defaultConfig
		{
			get
			{
				return default(ModulePlatformConfig);
			}
		}
	}

	public const int InvalidHttpStatusCode = -1;

	public const long InvalidContentsSize = -1L;

	private IntPtr handle;

	public static bool isInitialized { get; private set; }

	public static bool isCrcEnabled { get; private set; }

	public static ModuleConfig defaultModuleConfig
	{
		get
		{
			return default(ModuleConfig);
		}
	}

	~CriFsWebInstaller()
	{
	}

	public override void Dispose()
	{
	}

	public void Copy(string url, string dstPath)
	{
	}

	public void Stop()
	{
	}

	public StatusInfo GetStatusInfo()
	{
		return default(StatusInfo);
	}

	public bool GetCRC32(out uint ret_val)
	{
		ret_val = default(uint);
		return false;
	}

	public static void InitializeModule(ModuleConfig config)
	{
	}

	public static void FinalizeModule()
	{
	}

	public static void ExecuteMain()
	{
	}

	public static bool SetRequestHeader(string field, string value)
	{
		return false;
	}

	private void Dispose(bool disposing)
	{
	}

	[PreserveSig]
	private static extern int criFsWebInstaller_Initialize([In] ref ModuleConfig config);

	[PreserveSig]
	private static extern int criFsWebInstaller_Finalize();

	[PreserveSig]
	private static extern int criFsWebInstaller_ExecuteMain();

	[PreserveSig]
	private static extern int criFsWebInstaller_Create(out IntPtr installer);

	[PreserveSig]
	private static extern int criFsWebInstaller_Destroy(IntPtr installer);

	[PreserveSig]
	private static extern int criFsWebInstaller_Copy(IntPtr installer, string url, string dstPath);

	[PreserveSig]
	private static extern int criFsWebInstaller_Stop(IntPtr installer);

	[PreserveSig]
	private static extern int criFsWebInstaller_GetStatusInfo(IntPtr installer, out StatusInfo status);

	[PreserveSig]
	private static extern int criFsWebInstaller_GetCRC32(IntPtr installer, out uint crc32);

	[PreserveSig]
	private static extern int criFsWebInstaller_SetRequestHeader(string field, string value);
}
