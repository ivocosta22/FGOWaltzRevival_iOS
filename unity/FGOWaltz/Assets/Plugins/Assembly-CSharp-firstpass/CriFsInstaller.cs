using System;
using System.Runtime.InteropServices;

public class CriFsInstaller : CriDisposable
{
	public enum Status
	{
		Stop = 0,
		Busy = 1,
		Complete = 2,
		Error = 3
	}

	private enum CopyPolicy
	{
		Always = 0
	}

	private byte[] installBuffer;

	private GCHandle installBufferGch;

	private IntPtr handle;

	public override void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}

	public void Copy(CriFsBinder binder, string srcPath, string dstPath, int installBufferSize)
	{
	}

	public void Stop()
	{
	}

	public Status GetStatus()
	{
		return Status.Stop;
	}

	public float GetProgress()
	{
		return 0f;
	}

	public static void ExecuteMain()
	{
	}

	~CriFsInstaller()
	{
	}

	[PreserveSig]
	private static extern int criFsInstaller_ExecuteMain();

	[PreserveSig]
	private static extern int criFsInstaller_Create(out IntPtr installer, CopyPolicy option);

	[PreserveSig]
	private static extern int criFsInstaller_Destroy(IntPtr installer);

	[PreserveSig]
	private static extern int criFsInstaller_Copy(IntPtr installer, IntPtr binder, string src_path, string dst_path, IntPtr buffer, long buffer_size);

	[PreserveSig]
	private static extern int criFsInstaller_Stop(IntPtr installer);

	[PreserveSig]
	private static extern int criFsInstaller_GetStatus(IntPtr installer, out Status status);

	[PreserveSig]
	private static extern int criFsInstaller_GetProgress(IntPtr installer, out float progress);
}
