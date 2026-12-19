using System;
using System.Collections.Generic;

[Obsolete]
public class CriAtomAcfInfo
{
	[Serializable]
	[Obsolete]
	public class InfoBase
	{
		public string name;

		public int id;

		public string comment;
	}

	[Serializable]
	[Obsolete]
	public class AcfInfo : InfoBase
	{
		public string acfPath;

		public string atomGuid;

		public string dspBusSetting;

		public List<string> aisacControlNameList;

		public string acfFilePath;

		public AcfInfo(string n, int inId, string com, string inAcfPath, string _guid, string _dspBusSetting)
		{
		}
	}

	[Serializable]
	[Obsolete]
	public class AcbInfo : InfoBase
	{
		public string acbPath;

		public string awbPath;

		public string atomGuid;

		public List<CueInfo> cueInfoList;

		public AcbInfo(string n, int inId, string com, string inAcbPath, string inAwbPath, string _guid)
		{
		}
	}

	[Serializable]
	[Obsolete]
	public class CueInfo : InfoBase
	{
		public CueInfo(string n, int inId, string com)
		{
		}
	}

	public static AcfInfo acfInfo;

	[Obsolete]
	public static bool GetCueInfo(ref AcfInfo acfInfo, bool forceReload, string searchPath)
	{
		return false;
	}
}
