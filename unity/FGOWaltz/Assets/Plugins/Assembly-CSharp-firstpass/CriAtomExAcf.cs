using System;
using System.Runtime.InteropServices;

public class CriAtomExAcf
{
	[StructLayout((LayoutKind)0, Size = 272)]
	public struct AcfDspSettingInfo
	{
		public string name;

		public ushort[] busIndexes;

		public ushort[] extendBusIndexes;

		public ushort snapshotStartIndex;

		public byte numBuses;

		public byte numExtendBuses;

		public ushort numSnapshots;

		public ushort snapshotWorkSize;

		public AcfDspSettingInfo(byte[] data, int startIndex)
		{
			name = null;
			busIndexes = null;
			extendBusIndexes = null;
			snapshotStartIndex = 0;
			numBuses = 0;
			numExtendBuses = 0;
			numSnapshots = 0;
			snapshotWorkSize = 0;
		}
	}

	[StructLayout((LayoutKind)0, Size = 272)]
	public struct AcfDspSettingSnapshotInfo
	{
		public string name;

		public byte numBuses;

		public byte numExtendBuses;

		public byte[] reserved;

		public ushort[] busIndexes;

		public ushort[] extendBusIndexes;

		public AcfDspSettingSnapshotInfo(byte[] data, int startIndex)
		{
			name = null;
			numBuses = 0;
			numExtendBuses = 0;
			reserved = null;
			busIndexes = null;
			extendBusIndexes = null;
		}
	}

	[StructLayout((LayoutKind)0, Size = 176)]
	public struct AcfDspBusInfo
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

		public AcfDspBusInfo(byte[] data, int startIndex)
		{
			name = null;
			volume = 0f;
			pan3dVolume = 0f;
			pan3dAngle = 0f;
			pan3dDistance = 0f;
			fxIndexes = null;
			busLinkIndexes = null;
			busNo = 0;
			numFxes = 0;
			numBusLinks = 0;
		}
	}

	public enum AcfDspBusLinkType : uint
	{
		preVolume = 0u,
		postVolume = 1u,
		postPan = 2u
	}

	[StructLayout((LayoutKind)0, Size = 12)]
	public struct AcfDspBusLinkInfo
	{
		public AcfDspBusLinkType type;

		public float sendLevel;

		public ushort busNo;

		public ushort busId;

		public AcfDspBusLinkInfo(byte[] data, int startIndex)
		{
			type = AcfDspBusLinkType.preVolume;
			sendLevel = 0f;
			busNo = 0;
			busId = 0;
		}
	}

	[StructLayout((LayoutKind)0, Size = 24)]
	public struct CategoryInfo
	{
		public uint groupNo;

		public uint id;

		public string name;

		public uint numCueLimits;

		public float volume;

		public CategoryInfo(byte[] data, int startIndex)
		{
			groupNo = 0u;
			id = 0u;
			name = null;
			numCueLimits = 0u;
			volume = 0f;
		}
	}

	public enum AcfAisacType : uint
	{
		normal = 0u,
		autoModulation = 1u
	}

	[StructLayout((LayoutKind)0, Size = 24)]
	public struct GlobalAisacInfo
	{
		public string name;

		public ushort index;

		public ushort numGraphs;

		public AcfAisacType type;

		public float randomRange;

		public ushort controlId;

		public ushort dummy;

		public GlobalAisacInfo(byte[] data, int startIndex)
		{
			name = null;
			index = 0;
			numGraphs = 0;
			type = AcfAisacType.normal;
			randomRange = 0f;
			controlId = 0;
			dummy = 0;
		}
	}

	public enum AisacGraphType
	{
		none = 0,
		volume = 1,
		pitch = 2,
		bandpassHigh = 3,
		bandpassLow = 4,
		biquadFreq = 5,
		biquadQ = 6,
		busSend0 = 7,
		busSend1 = 8,
		busSend2 = 9,
		busSend3 = 10,
		busSend4 = 11,
		busSend5 = 12,
		busSend6 = 13,
		busSend7 = 14,
		pan3dAngel = 15,
		pan3dVolume = 16,
		pan3dInteriorDistance = 17,
		pan3dCenter = 18,
		pan3dLfe = 19,
		aisac0 = 20,
		aisac1 = 21,
		aisac2 = 22,
		aisac3 = 23,
		aisac4 = 24,
		aisac5 = 25,
		aisac6 = 26,
		aisac7 = 27,
		aisac8 = 28,
		aisac9 = 29,
		aisac10 = 30,
		aisac11 = 31,
		aisac12 = 32,
		aisac13 = 33,
		aisac14 = 34,
		aisac15 = 35,
		priority = 36,
		preDelayTime = 37,
		biquadGain = 38,
		pan3dMixdownCenter = 39,
		pan3dMixdownLfe = 40,
		egAttack = 41,
		egRelease = 42,
		playbackRatio = 43,
		drySendL = 44,
		drySendR = 45,
		drySendCenter = 46,
		drySendLfe = 47,
		drySendSl = 48,
		drySendSr = 49,
		drySendEx1 = 50,
		drySendEx2 = 51,
		panSpread = 52
	}

	[StructLayout((LayoutKind)0, Size = 4)]
	public struct AisacGraphInfo
	{
		public AisacGraphType type;

		public AisacGraphInfo(byte[] data, int startIndex)
		{
			type = AisacGraphType.none;
		}
	}

	public enum CharacterEncoding : uint
	{
		utf8 = 0u,
		sjis = 1u
	}

	[StructLayout((LayoutKind)0, Size = 64)]
	public struct AcfInfo
	{
		public string name;

		public uint size;

		public uint version;

		public CharacterEncoding characterEncoding;

		public int numDspSettings;

		public int numCategories;

		public int numCategoriesPerPlayback;

		public int numReacts;

		public int numAisacControls;

		public int numGlobalAisacs;

		public int numGameVariables;

		public int maxBusesOfDspBusSettings;

		public int numBuses;

		public int numVoiceLimitGroups;

		public AcfInfo(byte[] data, int startIndex)
		{
			name = null;
			size = 0u;
			version = 0u;
			characterEncoding = CharacterEncoding.utf8;
			numDspSettings = 0;
			numCategories = 0;
			numCategoriesPerPlayback = 0;
			numReacts = 0;
			numAisacControls = 0;
			numGlobalAisacs = 0;
			numGameVariables = 0;
			maxBusesOfDspBusSettings = 0;
			numBuses = 0;
			numVoiceLimitGroups = 0;
		}
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	public struct SelectorInfo
	{
		public string name;

		public ushort index;

		public ushort numLabels;

		public ushort globalLabelIndex;

		public SelectorInfo(byte[] data, int startIndex)
		{
			name = null;
			index = 0;
			numLabels = 0;
			globalLabelIndex = 0;
		}
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	public struct SelectorLabelInfo
	{
		public string selectorName;

		public string labelName;

		public SelectorLabelInfo(byte[] data, int startIndex)
		{
			selectorName = null;
			labelName = null;
		}
	}

	public static int GetNumAisacControls()
	{
		return 0;
	}

	public static bool GetAisacControlInfo(ushort index, out CriAtomEx.AisacControlInfo info)
	{
		info = default(CriAtomEx.AisacControlInfo);
		return false;
	}

	public static int GetNumDspSettings()
	{
		return 0;
	}

	public static bool GetDspSettingInformation(string name, out AcfDspSettingInfo info)
	{
		info = default(AcfDspSettingInfo);
		return false;
	}

	public static bool GetDspSettingSnapshotInformation(ushort index, out AcfDspSettingSnapshotInfo info)
	{
		info = default(AcfDspSettingSnapshotInfo);
		return false;
	}

	public static bool GetDspBusInformation(ushort index, out AcfDspBusInfo info)
	{
		info = default(AcfDspBusInfo);
		return false;
	}

	public static bool GetDspBusLinkInformation(ushort index, out AcfDspBusLinkInfo info)
	{
		info = default(AcfDspBusLinkInfo);
		return false;
	}

	public static int GetNumCategories()
	{
		return 0;
	}

	public static int GetNumCategoriesPerPlayback()
	{
		return 0;
	}

	public static bool GetCategoryInfoByIndex(ushort index, out CategoryInfo info)
	{
		info = default(CategoryInfo);
		return false;
	}

	public static bool GetCategoryInfoByName(string name, out CategoryInfo info)
	{
		info = default(CategoryInfo);
		return false;
	}

	public static bool GetCategoryInfoById(uint id, out CategoryInfo info)
	{
		info = default(CategoryInfo);
		return false;
	}

	public static int GetNumGlobalAisacs()
	{
		return 0;
	}

	public static bool GetGlobalAisacInfoByIndex(ushort index, out GlobalAisacInfo info)
	{
		info = default(GlobalAisacInfo);
		return false;
	}

	public static bool GetGlobalAisacInfoByName(string name, out GlobalAisacInfo info)
	{
		info = default(GlobalAisacInfo);
		return false;
	}

	public static bool GetGlobalAisacGraphInfo(GlobalAisacInfo aisacInfo, ushort graphIndex, out AisacGraphInfo graphInfo)
	{
		graphInfo = default(AisacGraphInfo);
		return false;
	}

	public static bool GetGlobalAisacValue(GlobalAisacInfo aisacInfo, float control, AisacGraphType type, out float value)
	{
		value = default(float);
		return false;
	}

	public static bool GetAcfInfo(out AcfInfo acfInfo)
	{
		acfInfo = default(AcfInfo);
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

	public static bool GetSelectorLabelInfo(SelectorInfo selectorInfo, ushort labelIndex, out SelectorLabelInfo info)
	{
		info = default(SelectorLabelInfo);
		return false;
	}

	public static int GetNumBuses()
	{
		return 0;
	}

	public static int GetMaxBusesOfDspBusSettings()
	{
		return 0;
	}

	public static string FindBusName(string busName)
	{
		return null;
	}

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumAisacControls();

	[PreserveSig]
	private static extern bool criAtomExAcf_GetAisacControlInfo(ushort index, IntPtr info);

	[PreserveSig]
	private static extern uint criAtomExAcf_GetAisacControlIdByName(string name);

	[PreserveSig]
	private static extern string criAtomExAcf_GetAisacControlNameById(uint id);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumDspSettings();

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumDspSettingsFromAcfData(IntPtr acf_data, int acf_data_size);

	[PreserveSig]
	private static extern string criAtomExAcf_GetDspSettingNameByIndex(ushort index);

	[PreserveSig]
	private static extern string criAtomExAcf_GetDspSettingNameByIndexFromAcfData(IntPtr acf_data, int acf_data_size, ushort index);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetDspSettingInformation(string name, IntPtr info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetDspSettingSnapshotInformation(ushort index, IntPtr info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetDspBusInformation(ushort index, IntPtr info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetDspFxType(ushort index);

	[PreserveSig]
	private static extern string criAtomExAcf_GetDspFxName(ushort index);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetDspFxParameters(ushort index, IntPtr parameters, int size);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetDspBusLinkInformation(ushort index, IntPtr info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumCategoriesFromAcfData(IntPtr acf_data, int acf_data_size);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumCategories();

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumCategoriesPerPlaybackFromAcfData(IntPtr acf_data, int acf_data_size);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumCategoriesPerPlayback();

	[PreserveSig]
	private static extern bool criAtomExAcf_GetCategoryInfo(ushort index, IntPtr info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetCategoryInfoByName(string name, IntPtr info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetCategoryInfoById(uint id, IntPtr info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumGlobalAisacs();

	[PreserveSig]
	private static extern bool criAtomExAcf_GetGlobalAisacInfo(ushort index, IntPtr info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetGlobalAisacInfoByName(string name, IntPtr info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetGlobalAisacGraphInfo(IntPtr aisac_info, ushort graph_index, IntPtr graph_info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetGlobalAisacValue(IntPtr aisac_info, float control, AisacGraphType type, out float value);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetAcfInfo(IntPtr acf_info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetAcfInfoFromAcfData(IntPtr acf_data, int acf_data_size, IntPtr acf_info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumSelectors();

	[PreserveSig]
	private static extern bool criAtomExAcf_GetSelectorInfoByIndex(ushort index, IntPtr info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetSelectorInfoByName(string name, IntPtr info);

	[PreserveSig]
	private static extern bool criAtomExAcf_GetSelectorLabelInfo(IntPtr selector_info, ushort label_index, IntPtr info);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumBusesFromAcfData(IntPtr acf_data, int acf_data_size);

	[PreserveSig]
	private static extern int criAtomExAcf_GetNumBuses();

	[PreserveSig]
	private static extern int criAtomExAcf_GetMaxBusesOfDspBusSettingsFromAcfData(IntPtr acf_data, int acf_data_size);

	[PreserveSig]
	private static extern int criAtomExAcf_GetMaxBusesOfDspBusSettings();

	[PreserveSig]
	private static extern string criAtomExAcf_FindBusName(string bus_name);
}
