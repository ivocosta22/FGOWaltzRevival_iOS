using System;
using System.Runtime.InteropServices;

public class CriAtomExSoundObject : CriDisposable
{
	[StructLayout((LayoutKind)0, Size = 8)]
	private struct Config
	{
		public bool enableVoiceLimitScope;

		public bool enableCategoryCueLimitScope;
	}

	private IntPtr handle;

	public IntPtr nativeHandle
	{
		get
		{
			return (IntPtr)0;
		}
	}

	public CriAtomExSoundObject(bool enableVoiceLimitScope, bool enableCategoryCueLimitScope)
	{
	}

	public override void Dispose()
	{
	}

	public void AddPlayer(CriAtomExPlayer player)
	{
	}

	public void DeletePlayer(CriAtomExPlayer player)
	{
	}

	public void DeleteAllPlayers()
	{
	}

	~CriAtomExSoundObject()
	{
	}

	[PreserveSig]
	private static extern IntPtr criAtomExSoundObject_Create(ref Config config, IntPtr work, int work_size);

	[PreserveSig]
	private static extern void criAtomExSoundObject_Destroy(IntPtr soundObject);

	[PreserveSig]
	private static extern void criAtomExSoundObject_AddPlayer(IntPtr soundObject, IntPtr player);

	[PreserveSig]
	private static extern void criAtomExSoundObject_DeletePlayer(IntPtr soundObject, IntPtr player);

	[PreserveSig]
	private static extern void criAtomExSoundObject_DeleteAllPlayers(IntPtr soundObject);
}
