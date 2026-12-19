using System;
using System.Runtime.InteropServices;

public class CriAtomEx3dListener : CriDisposable
{
	[StructLayout((LayoutKind)0, Size = 4)]
	public struct Config
	{
		public int reserved;
	}

	[StructLayout((LayoutKind)0, Size = 12)]
	private struct CriAtomExVector
	{
		public float x;

		public float y;

		public float z;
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

	public void Update()
	{
	}

	public void ResetParameters()
	{
	}

	public void SetPosition(float x, float y, float z)
	{
	}

	public void SetVelocity(float x, float y, float z)
	{
	}

	public void SetOrientation(float fx, float fy, float fz, float ux, float uy, float uz)
	{
	}

	[Obsolete]
	public void SetDistanceFactor(float distanceFactor)
	{
	}

	public void SetDopplerMultiplier(float dopplerMultiplier)
	{
	}

	public void SetFocusPoint(float x, float y, float z)
	{
	}

	public void SetDistanceFocusLevel(float distanceFocusLevel)
	{
	}

	public void SetDirectionFocusLevel(float directionFocusLevel)
	{
	}

	~CriAtomEx3dListener()
	{
	}

	[PreserveSig]
	private static extern IntPtr criAtomEx3dListener_Create(ref Config config, IntPtr work, int work_size);

	[PreserveSig]
	private static extern void criAtomEx3dListener_Destroy(IntPtr ex_3d_listener);

	[PreserveSig]
	private static extern void criAtomEx3dListener_Update(IntPtr ex_3d_listener);

	[PreserveSig]
	private static extern void criAtomEx3dListener_ResetParameters(IntPtr ex_3d_listener);

	[PreserveSig]
	private static extern void criAtomEx3dListener_SetPosition(IntPtr ex_3d_listener, ref CriAtomExVector position);

	[PreserveSig]
	private static extern void criAtomEx3dListener_SetVelocity(IntPtr ex_3d_listener, ref CriAtomExVector velocity);

	[PreserveSig]
	private static extern void criAtomEx3dListener_SetOrientation(IntPtr ex_3d_listener, ref CriAtomExVector front, ref CriAtomExVector top);

	[PreserveSig]
	private static extern void criAtomEx3dListener_SetDistanceFactor(IntPtr ex_3d_listener, float distance_factor);

	[PreserveSig]
	private static extern void criAtomEx3dListener_SetDopplerMultiplier(IntPtr ex_3d_listener, float doppler_multiplier);

	[PreserveSig]
	private static extern void criAtomEx3dListener_SetFocusPoint(IntPtr ex_3d_listener, ref CriAtomExVector focus_point);

	[PreserveSig]
	private static extern void criAtomEx3dListener_SetDistanceFocusLevel(IntPtr ex_3d_listener, float distance_focus_level);

	[PreserveSig]
	private static extern void criAtomEx3dListener_SetDirectionFocusLevel(IntPtr ex_3d_listener, float direction_focus_level);
}
