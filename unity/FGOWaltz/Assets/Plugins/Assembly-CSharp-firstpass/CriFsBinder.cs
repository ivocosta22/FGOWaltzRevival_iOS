using System;
using System.Runtime.InteropServices;

public class CriFsBinder : CriDisposable
{
	public enum Status
	{
		None = 0,
		Analyze = 1,
		Complete = 2,
		Unbind = 3,
		Removed = 4,
		Invalid = 5,
		Error = 6
	}

	[StructLayout((LayoutKind)0, Size = 48)]
	public struct ContentsFileInfo
	{
		public readonly string directory;

		public readonly string fileName;

		public uint readSize;

		public uint extractSize;

		public ulong offset;

		public int fileId;

		private string userStr;

		public ContentsFileInfo(byte[] data, int startIndex)
		{
			directory = null;
			fileName = null;
			readSize = 0u;
			extractSize = 0u;
			offset = 0uL;
			fileId = 0;
			userStr = null;
		}
	}

	private IntPtr handle;

	public IntPtr nativeHandle
	{
		get
		{
			return (IntPtr)0;
		}
	}

	public override void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}

	public uint BindCpk(CriFsBinder srcBinder, string path)
	{
		return 0u;
	}

	public uint BindDirectory(CriFsBinder srcBinder, string path)
	{
		return 0u;
	}

	public uint BindFile(CriFsBinder srcBinder, string path)
	{
		return 0u;
	}

	public uint BindFileSection(CriFsBinder srcBinder, string path, ulong offset, int size, string sectionName)
	{
		return 0u;
	}

	public static void Unbind(uint bindId)
	{
	}

	public static Status GetStatus(uint bindId)
	{
		return Status.None;
	}

	public long GetFileSize(string path)
	{
		return 0L;
	}

	public long GetFileSize(int id)
	{
		return 0L;
	}

	public bool GetContentsFileInfo(string path, out ContentsFileInfo info)
	{
		info = default(ContentsFileInfo);
		return false;
	}

	public bool GetContentsFileInfo(int id, out ContentsFileInfo info)
	{
		info = default(ContentsFileInfo);
		return false;
	}

	public static bool GetContentsFileInfoByIndex(uint bindId, int index, int numFiles, out ContentsFileInfo[] info)
	{
		info = null;
		return false;
	}

	public static int GetNumContentsFiles(uint bindId)
	{
		return 0;
	}

	public static void SetPriority(uint bindId, int priority)
	{
	}

	~CriFsBinder()
	{
	}

	[PreserveSig]
	private static extern uint criFsBinder_Create(out IntPtr binder);

	[PreserveSig]
	private static extern uint criFsBinder_Destroy(IntPtr binder);

	[PreserveSig]
	private static extern uint criFsBinder_BindCpk(IntPtr binder, IntPtr srcBinder, string path, IntPtr work, int worksize, out uint bindId);

	[PreserveSig]
	private static extern uint criFsBinder_BindDirectory(IntPtr binder, IntPtr srcBinder, string path, IntPtr work, int worksize, out uint bindId);

	[PreserveSig]
	private static extern uint criFsBinder_BindFile(IntPtr binder, IntPtr srcBinder, string path, IntPtr work, int worksize, out uint bindId);

	[PreserveSig]
	private static extern uint criFsBinder_BindFileSection(IntPtr binder, IntPtr srcBinder, string path, ulong offset, int size, string sectionName, IntPtr work, int worksize, out uint bindId);

	[PreserveSig]
	private static extern int criFsBinder_Unbind(uint bindId);

	[PreserveSig]
	private static extern int criFsBinder_GetStatus(uint bindId, out Status status);

	[PreserveSig]
	private static extern int criFsBinder_GetFileSize(IntPtr binder, string path, out long size);

	[PreserveSig]
	private static extern int criFsBinder_GetFileSizeById(IntPtr binder, int id, out long size);

	[PreserveSig]
	private static extern int criFsBinder_SetPriority(uint bindId, int priority);

	[PreserveSig]
	private static extern int criFsBinder_GetContentsFileInfo(IntPtr binder, string path, IntPtr info);

	[PreserveSig]
	private static extern int criFsBinder_GetContentsFileInfoById(IntPtr binder, int id, IntPtr info);

	[PreserveSig]
	private static extern int criFsBinder_GetContentsFileInfoByIndex(uint id, int index, IntPtr info, int num);

	[PreserveSig]
	private static extern int CRIWARE0CF3A524(uint id);
}
