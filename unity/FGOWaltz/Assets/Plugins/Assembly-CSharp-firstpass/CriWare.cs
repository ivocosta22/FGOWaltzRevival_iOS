using System.Runtime.InteropServices;
using UnityEngine;

public class CriWare
{
	[StructLayout((LayoutKind)0, Size = 12)]
	public struct CpuUsage
	{
		public float last;

		public float average;

		public float peak;
	}

	private const string scriptVersionString = "2.32.35";

	private const int scriptVersionNumber = 36844800;

	public const bool supportsCriFsInstaller = true;

	public const bool supportsCriFsWebInstaller = true;

	public const string pluginName = "cri_ware_unity";

	public const CallingConvention pluginCallingConvention = CallingConvention.Winapi;

	private static GameObject _managerObject;

	public static string streamingAssetsPath
	{
		get
		{
			return null;
		}
	}

	public static string installTargetPath
	{
		get
		{
			return null;
		}
	}

	public static GameObject managerObject
	{
		get
		{
			return null;
		}
	}

	public static bool IsStreamingAssetsPath(string path)
	{
		return false;
	}

	public static string GetScriptVersionString()
	{
		return null;
	}

	public static int GetScriptVersionNumber()
	{
		return 0;
	}

	public static int GetBinaryVersionNumber()
	{
		return 0;
	}

	public static int GetRequiredBinaryVersionNumber()
	{
		return 0;
	}

	public static bool CheckBinaryVersionCompatibility()
	{
		return false;
	}

	public static uint GetFsMemoryUsage()
	{
		return 0u;
	}

	public static uint GetAtomMemoryUsage()
	{
		return 0u;
	}

	public static uint GetManaMemoryUsage()
	{
		return 0u;
	}

	public static CpuUsage GetAtomCpuUsage()
	{
		return default(CpuUsage);
	}

	[PreserveSig]
	public static extern int CRIWARE85A17F35();

	[PreserveSig]
	public static extern void criWareUnity_SetRenderingEventOffsetForMana(int offset);
}
