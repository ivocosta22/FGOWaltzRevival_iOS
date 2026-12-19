using System;
using System.Runtime.InteropServices;

public static class CriAtomExCategory
{
	public enum ReactType
	{
		Ducker = 0,
		AisacModulationTrigger = 1
	}

	public enum ReactDuckerTargetType
	{
		Volume = 0,
		AisacControlValue = 1
	}

	public enum ReactDuckerCurveType
	{
		Linear = 0,
		Square = 1,
		SquareReverse = 2,
		SCurve = 3,
		FlatAtHalf = 4
	}

	[StructLayout((LayoutKind)0, Size = 12)]
	public struct ReactFadeParameter
	{
		public ReactDuckerCurveType curveType;

		public float curveStrength;

		public ushort fadeTimeMs;
	}

	public enum ReactHoldType
	{
		WhilePlaying = 0,
		FixedTime = 1
	}

	[StructLayout((LayoutKind)2, Pack = 1, Size = 44)]
	public struct ReactDuckerParameter
	{
		[StructLayout((LayoutKind)0, Size = 4)]
		public struct Volume
		{
			public float level;
		}

		[StructLayout((LayoutKind)0, Size = 8)]
		public struct AisacControl
		{
			public ushort id;

			public float value;
		}

		[StructLayout((LayoutKind)2, Pack = 1, Size = 8)]
		public struct Target
		{
			[FieldOffset(0)]
			public Volume volume;

			[FieldOffset(0)]
			public AisacControl aisacControl;
		}

		[FieldOffset(0)]
		public Target target;

		[FieldOffset(8)]
		public ReactDuckerTargetType targetType;

		[FieldOffset(12)]
		public ReactFadeParameter entry;

		[FieldOffset(24)]
		public ReactFadeParameter exit;

		[FieldOffset(36)]
		public ReactHoldType holdType;

		[FieldOffset(40)]
		public ushort holdTimeMs;
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	public struct ReactAisacModulationParameter
	{
		public bool enableDecrementAisacModulationKey;

		public uint decrementAisacModulationKey;

		public bool enableIncrementAisacModulationKey;

		public uint incrementAisacModulationKey;
	}

	[StructLayout((LayoutKind)2, Pack = 1, Size = 52)]
	public struct ReactParameter
	{
		[StructLayout((LayoutKind)2, Pack = 1, Size = 44)]
		public struct Parameter
		{
			[FieldOffset(0)]
			public ReactDuckerParameter ducker;

			[FieldOffset(0)]
			public ReactAisacModulationParameter aisacModulation;
		}

		[FieldOffset(0)]
		public Parameter parameter;

		[FieldOffset(44)]
		public ReactType type;

		[FieldOffset(48)]
		public bool enablePausingCue;
	}

	public static void SetVolume(string name, float volume)
	{
	}

	public static void SetVolume(int id, float volume)
	{
	}

	public static float GetVolume(string name)
	{
		return 0f;
	}

	public static float GetVolume(int id)
	{
		return 0f;
	}

	public static void Mute(string name, bool mute)
	{
	}

	public static void Mute(int id, bool mute)
	{
	}

	public static bool IsMuted(string name)
	{
		return false;
	}

	public static bool IsMuted(int id)
	{
		return false;
	}

	public static void Solo(string name, bool solo, float muteVolume)
	{
	}

	public static void Solo(int id, bool solo, float muteVolume)
	{
	}

	public static bool IsSoloed(string name)
	{
		return false;
	}

	public static bool IsSoloed(int id)
	{
		return false;
	}

	public static void Pause(string name, bool pause)
	{
	}

	public static void Pause(int id, bool pause)
	{
	}

	public static bool IsPaused(string name)
	{
		return false;
	}

	public static bool IsPaused(int id)
	{
		return false;
	}

	public static void SetAisacControl(string name, string controlName, float value)
	{
	}

	[Obsolete]
	public static void SetAisac(string name, string controlName, float value)
	{
	}

	public static void SetAisacControl(int id, int controlId, float value)
	{
	}

	[Obsolete]
	public static void SetAisac(int id, int controlId, float value)
	{
	}

	public static void SetReactParameter(string name, ReactParameter parameter)
	{
	}

	public static bool GetReactParameter(string name, out ReactParameter parameter)
	{
		parameter = default(ReactParameter);
		return false;
	}

	public static bool GetAttachedAisacInfoById(uint id, int aisacAttachedIndex, out CriAtomEx.AisacInfo aisacInfo)
	{
		aisacInfo = default(CriAtomEx.AisacInfo);
		return false;
	}

	public static bool GetAttachedAisacInfoByName(string name, int aisacAttachedIndex, out CriAtomEx.AisacInfo aisacInfo)
	{
		aisacInfo = default(CriAtomEx.AisacInfo);
		return false;
	}

	[PreserveSig]
	private static extern void criAtomExCategory_SetVolumeByName(string name, float volume);

	[PreserveSig]
	private static extern float criAtomExCategory_GetVolumeByName(string name);

	[PreserveSig]
	private static extern void criAtomExCategory_SetVolumeById(int id, float volume);

	[PreserveSig]
	private static extern float criAtomExCategory_GetVolumeById(int id);

	[PreserveSig]
	private static extern void criAtomExCategory_MuteById(int id, bool mute);

	[PreserveSig]
	private static extern bool criAtomExCategory_IsMutedById(int id);

	[PreserveSig]
	private static extern void criAtomExCategory_MuteByName(string name, bool mute);

	[PreserveSig]
	private static extern bool criAtomExCategory_IsMutedByName(string name);

	[PreserveSig]
	private static extern void criAtomExCategory_SoloById(int id, bool solo, float volume);

	[PreserveSig]
	private static extern bool criAtomExCategory_IsSoloedById(int id);

	[PreserveSig]
	private static extern void criAtomExCategory_SoloByName(string name, bool solo, float volume);

	[PreserveSig]
	private static extern bool criAtomExCategory_IsSoloedByName(string name);

	[PreserveSig]
	private static extern void criAtomExCategory_PauseById(int id, bool pause);

	[PreserveSig]
	private static extern bool criAtomExCategory_IsPausedById(int id);

	[PreserveSig]
	private static extern void criAtomExCategory_PauseByName(string name, bool pause);

	[PreserveSig]
	private static extern bool criAtomExCategory_IsPausedByName(string name);

	[PreserveSig]
	private static extern void criAtomExCategory_SetAisacControlById(int id, ushort controlId, float value);

	[PreserveSig]
	private static extern void criAtomExCategory_SetAisacControlByName(string name, string controlName, float value);

	[PreserveSig]
	private static extern void criAtomExCategory_SetReactParameter(string react_name, ref ReactParameter parameter);

	[PreserveSig]
	private static extern bool criAtomExCategory_GetReactParameter(string react_name, out ReactParameter parameter);

	[PreserveSig]
	private static extern bool criAtomExCategory_GetAttachedAisacInfoById(uint id, int aisacAttachedIndex, IntPtr aisacInfo);

	[PreserveSig]
	private static extern bool criAtomExCategory_GetAttachedAisacInfoByName(string name, int aisacAttachedIndex, IntPtr aisacInfo);
}
