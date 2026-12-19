using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class CriAtomEx3dSource : CriDisposable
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

	public void SetOrientation(Vector3 front, Vector3 top)
	{
	}

	public void SetConeOrientation(float x, float y, float z)
	{
	}

	public void SetConeParameter(float insideAngle, float outsideAngle, float outsideVolume)
	{
	}

	public void SetMinMaxDistance(float minDistance, float maxDistance)
	{
	}

	public void SetInteriorPanField(float sourceRadius, float interiorDistance)
	{
	}

	public void SetDopplerFactor(float dopplerFactor)
	{
	}

	public void SetVolume(float volume)
	{
	}

	public void SetMaxAngleAisacDelta(float maxDelta)
	{
	}

	public void SetAttenuationDistanceSetting(bool flag)
	{
	}

	public bool GetAttenuationDistanceSetting()
	{
		return false;
	}

	~CriAtomEx3dSource()
	{
	}

	[PreserveSig]
	private static extern IntPtr criAtomEx3dSource_Create(ref Config config, IntPtr work, int work_size);

	[PreserveSig]
	private static extern void criAtomEx3dSource_Destroy(IntPtr ex_3d_source);

	[PreserveSig]
	private static extern void criAtomEx3dSource_Update(IntPtr ex_3d_source);

	[PreserveSig]
	private static extern void criAtomEx3dSource_ResetParameters(IntPtr ex_3d_source);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetPosition(IntPtr ex_3d_source, ref CriAtomExVector position);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetVelocity(IntPtr ex_3d_source, ref CriAtomExVector velocity);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetOrientation(IntPtr ex_3d_source, ref CriAtomExVector front, ref CriAtomExVector top);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetConeOrientation(IntPtr ex_3d_source, ref CriAtomExVector cone_orient);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetConeParameter(IntPtr ex_3d_source, float inside_angle, float outside_angle, float outside_volume);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetMinMaxAttenuationDistance(IntPtr ex_3d_source, float min_distance, float max_distance);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetInteriorPanField(IntPtr ex_3d_source, float source_radius, float interior_distance);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetDopplerFactor(IntPtr ex_3d_source, float doppler_factor);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetVolume(IntPtr ex_3d_source, float volume);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetMaxAngleAisacDelta(IntPtr ex_3d_source, float max_delta);

	[PreserveSig]
	private static extern void criAtomEx3dSource_SetAttenuationDistanceSetting(IntPtr ex_3d_source, bool flag);

	[PreserveSig]
	private static extern bool criAtomEx3dSource_GetAttenuationDistanceSetting(IntPtr ex_3d_source);
}
