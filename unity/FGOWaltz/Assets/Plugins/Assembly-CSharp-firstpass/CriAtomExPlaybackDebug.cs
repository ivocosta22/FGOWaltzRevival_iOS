using System.Runtime.InteropServices;

public static class CriAtomExPlaybackDebug
{
	public static bool GetParameter(CriAtomExPlayback playback, CriAtomEx.Parameter parameterId, out float value)
	{
		value = default(float);
		return false;
	}

	public static bool GetParameter(CriAtomExPlayback playback, CriAtomEx.Parameter parameterId, out uint value)
	{
		value = default(uint);
		return false;
	}

	public static bool GetParameter(CriAtomExPlayback playback, CriAtomEx.Parameter parameterId, out int value)
	{
		value = default(int);
		return false;
	}

	public static bool GetAisacControl(CriAtomExPlayback playback, uint controlId, out float value)
	{
		value = default(float);
		return false;
	}

	public static bool GetAisacControl(CriAtomExPlayback playback, string controlName, out float value)
	{
		value = default(float);
		return false;
	}

	[PreserveSig]
	private static extern int criAtomExPlayback_GetParameterFloat32(uint id, int parameterId, out float value);

	[PreserveSig]
	private static extern int criAtomExPlayback_GetParameterUint32(uint id, int parameterId, out uint value);

	[PreserveSig]
	private static extern int criAtomExPlayback_GetParameterSint32(uint id, int parameterId, out int value);

	[PreserveSig]
	private static extern int criAtomExPlayback_GetAisacControlById(uint id, uint controlId, out float value);

	[PreserveSig]
	private static extern int criAtomExPlayback_GetAisacControlByName(uint id, string controlName, out float value);
}
