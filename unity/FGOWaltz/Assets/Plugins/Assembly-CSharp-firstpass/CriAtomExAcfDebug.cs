using System;
using System.Runtime.InteropServices;

public static class CriAtomExAcfDebug
{
	[StructLayout((LayoutKind)0, Size = 24)]
	public struct CategoryInfo
	{
		public uint groupNo;

		public uint id;

		public string name;

		public uint numCueLimits;

		public float volume;
	}

	[StructLayout((LayoutKind)0, Size = 176)]
	public struct DspBusInfo
	{
		public string name;

		public float volume;

		public float pan3dVolume;

		public float pan3dAngle;

		public float pan3dDistance;

		public ushort[] fxIndexes;

		public ushort[] busLinkIndexes;

		public ushort busNo;

		public byte numFxes;

		public byte numBusLinks;
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	public struct AisacControlInfo
	{
		public string name;

		public uint id;
	}

	public enum AisacType
	{
		Normal = 0,
		AutoModulation = 1
	}

	[StructLayout((LayoutKind)0, Size = 24)]
	public struct GlobalAisacInfo
	{
		public string name;

		public ushort index;

		public ushort numGraphs;

		public AisacType type;

		public float randomRange;

		public ushort controlId;
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	public struct SelectorInfo
	{
		public string name;

		public ushort index;

		public ushort numLabels;

		public ushort globalLabelIndex;
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	public struct SelectorLabelInfo
	{
		public string selectorName;

		public string labelName;
	}

	[StructLayout((LayoutKind)0, Size = 24)]
	private struct CategoryInfoForMarshaling
	{
		public uint groupNo;

		public uint id;

		public IntPtr namePtr;

		public uint numCueLimits;

		public float volume;

		public void Convert(out CategoryInfo x)
		{
			x = default(CategoryInfo);
		}
	}

	[StructLayout((LayoutKind)0, Size = 176)]
	private struct DspBusInfoForMarshaling
	{
		public IntPtr namePtr;

		public float volume;

		public float pan3dVolume;

		public float pan3dAngle;

		public float pan3dDistance;

		public ushort[] fxIndexes;

		public ushort[] busLinkIndexes;

		public ushort busNo;

		public byte numFxes;

		public byte numBusLinks;

		public void Convert(out DspBusInfo x)
		{
			x = default(DspBusInfo);
		}
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	private struct AisacControlInfoForMarshaling
	{
		public IntPtr namePtr;

		public uint id;

		public void Convert(out AisacControlInfo x)
		{
			x = default(AisacControlInfo);
		}
	}

	[StructLayout((LayoutKind)0, Size = 24)]
	private struct GlobalAisacInfoForMarshaling
	{
		public IntPtr namePtr;

		public ushort index;

		public ushort numGraphs;

		public uint type;

		public float randomRange;

		public ushort controlId;

		public ushort dummy;

		public void Convert(out GlobalAisacInfo x)
		{
			x = default(GlobalAisacInfo);
		}
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	private struct SelectorInfoForMarshaling
	{
		public IntPtr namePtr;

		public ushort index;

		public ushort numLabels;

		public ushort globalLabelIndex;

		public void Convert(out SelectorInfo x)
		{
			x = default(SelectorInfo);
		}
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	private struct SelectorLabelInfoForMarshaling
	{
		public IntPtr selectorNamePtr;

		public IntPtr labelNamePtr;

		public void Convert(out SelectorLabelInfo x)
		{
			x = default(SelectorLabelInfo);
		}
	}

	public static int GetNumCategories()
	{
		return 0;
	}

	public static bool GetCategoryInfoByIndex(ushort index, out CategoryInfo categoryInfo)
	{
		categoryInfo = default(CategoryInfo);
		return false;
	}

	public static bool GetCategoryInfoByName(string name, out CategoryInfo categoryInfo)
	{
		categoryInfo = default(CategoryInfo);
		return false;
	}

	public static bool GetCategoryInfoById(uint id, out CategoryInfo categoryInfo)
	{
		categoryInfo = default(CategoryInfo);
		return false;
	}

	public static int GetNumBuses()
	{
		return 0;
	}

	public static bool GetDspBusInformation(ushort index, out DspBusInfo dspBusInfo)
	{
		dspBusInfo = default(DspBusInfo);
		return false;
	}

	public static int GetNumAisacControls()
	{
		return 0;
	}

	public static bool GetAisacControlInfo(ushort index, out AisacControlInfo info)
	{
		info = default(AisacControlInfo);
		return false;
	}

	public static uint GetAisacControlIdByName(string name)
	{
		return 0u;
	}

	public static string GetAisacControlNameById(uint id)
	{
		return null;
	}

	public static int GetNumGlobalAisacs()
	{
		return 0;
	}

	public static bool GetGlobalAisacInfo(ushort index, out GlobalAisacInfo info)
	{
		info = default(GlobalAisacInfo);
		return false;
	}

	public static bool GetGlobalAisacInfoByName(string name, out GlobalAisacInfo info)
	{
		info = default(GlobalAisacInfo);
		return false;
	}

	public static int GetNumSelectors()
	{
		return 0;
	}

	public static bool GetSelectorInfoByIndex(ushort index, out SelectorInfo info)
	{
		info = default(SelectorInfo);
		return false;
	}

	public static bool GetSelectorInfoByName(string name, out SelectorInfo info)
	{
		info = default(SelectorInfo);
		return false;
	}

	public static bool GetSelectorLabelInfo(ref SelectorInfo selectorInfo, ushort index, out SelectorLabelInfo labelInfo)
	{
		labelInfo = default(SelectorLabelInfo);
		return false;
	}

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumCategories();

	[PreserveSig]
	private static extern int criAtomExAcf_GetCategoryInfo(ushort index, out CategoryInfoForMarshaling categoryInfo);

	[PreserveSig]
	private static extern int criAtomExAcf_GetCategoryInfoByName(string name, out CategoryInfoForMarshaling categoryInfo);

	[PreserveSig]
	private static extern int criAtomExAcf_GetCategoryInfoById(uint id, out CategoryInfoForMarshaling categoryInfo);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumBuses();

	[PreserveSig]
	private static extern int criAtomExAcf_GetDspBusInformation(ushort index, out DspBusInfoForMarshaling dspBusInfo);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumAisacControls();

	[PreserveSig]
	private static extern int criAtomExAcf_GetAisacControlInfo(ushort index, out AisacControlInfoForMarshaling info);

	[PreserveSig]
	private static extern uint criAtomExAcf_GetAisacControlIdByName(string name);

	[PreserveSig]
	private static extern IntPtr criAtomExAcf_GetAisacControlNameById(uint id);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumGlobalAisacs();

	[PreserveSig]
	private static extern int criAtomExAcf_GetGlobalAisacInfo(ushort index, out GlobalAisacInfoForMarshaling info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetGlobalAisacInfoByName(string name, out GlobalAisacInfoForMarshaling info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumSelectors();

	[PreserveSig]
	private static extern int criAtomExAcf_GetSelectorInfoByIndex(ushort index, out SelectorInfoForMarshaling info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetSelectorInfoByName(string name, out SelectorInfoForMarshaling info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetSelectorLabelInfo(ref SelectorInfoForMarshaling info, ushort labelIndex, out SelectorLabelInfoForMarshaling label_info);
}
