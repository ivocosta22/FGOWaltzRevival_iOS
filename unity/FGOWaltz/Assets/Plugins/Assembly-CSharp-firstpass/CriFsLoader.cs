using System;
using System.Runtime.InteropServices;

public class CriFsLoader : CriDisposable
{
	public enum Status
	{
		Stop = 0,
		Loading = 1,
		Complete = 2,
		Error = 3
	}

	private IntPtr handle;

	private GCHandle dstGch;

	private GCHandle srcGch;

	public override void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}

	public void Load(CriFsBinder binder, string path, long fileOffset, long loadSize, byte[] buffer)
	{
	}

	public void LoadById(CriFsBinder binder, int id, long fileOffset, long loadSize, byte[] buffer)
	{
	}

	public void LoadWithoutDecompression(CriFsBinder binder, string path, long fileOffset, long loadSize, byte[] buffer)
	{
	}

	public void LoadWithoutDecompressionById(CriFsBinder binder, int id, long fileOffset, long loadSize, byte[] buffer)
	{
	}

	public void DecompressData(long srcSize, byte[] srcBuffer, long dstSize, byte[] dstBuffer)
	{
	}

	public void Stop()
	{
	}

	public Status GetStatus()
	{
		return Status.Stop;
	}

	public void SetReadUnitSize(int unit_size)
	{
	}

	~CriFsLoader()
	{
	}

	[PreserveSig]
	private static extern int criFsLoader_Create(out IntPtr loader);

	[PreserveSig]
	private static extern int criFsLoader_Destroy(IntPtr loader);

	[PreserveSig]
	private static extern int criFsLoader_Load(IntPtr loader, IntPtr binder, string path, long offset, long load_size, IntPtr buffer, long buffer_size);

	[PreserveSig]
	private static extern int criFsLoader_LoadById(IntPtr loader, IntPtr binder, int id, long offset, long load_size, IntPtr buffer, long buffer_size);

	[PreserveSig]
	private static extern int criFsLoader_Stop(IntPtr loader);

	[PreserveSig]
	private static extern int criFsLoader_GetStatus(IntPtr loader, out Status status);

	[PreserveSig]
	private static extern int criFsLoader_SetReadUnitSize(IntPtr loader, long unit_size);

	[PreserveSig]
	private static extern int criFsLoader_LoadWithoutDecompression(IntPtr loader, IntPtr binder, string path, long offset, long load_size, IntPtr buffer, long buffer_size);

	[PreserveSig]
	private static extern int criFsLoader_LoadWithoutDecompressionById(IntPtr loader, IntPtr binder, int id, long offset, long load_size, IntPtr buffer, long buffer_size);

	[PreserveSig]
	private static extern int criFsLoader_DecompressData(IntPtr loader, IntPtr src, long src_size, IntPtr dst, long dst_size);
}
