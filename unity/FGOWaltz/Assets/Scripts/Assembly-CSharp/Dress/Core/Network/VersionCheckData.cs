using System;
using UnityEngine;

namespace Dress.Core.Network
{
	[Serializable]
	public class VersionCheckData
	{
		public enum AssetType
		{
			ADDRESSABLE = 0,
			FILE = 1
		}

		public enum Platform
		{
			IOS = 0,
			ANDROID = 1,
			WINDOWS = 2,
			OTHER = 99
		}

		public enum Status
		{
			ACTIVE = 0,
			MAINTENANCE = 1,
			SERVICE_CLOSE = 2
		}

		[Serializable]
		public class AssetsData
		{
			[SerializeField]
			private int type;

			[SerializeField]
			private string path;

			[SerializeField]
			private string hash;

			[SerializeField]
			private int size;

			public AssetType GetAssetType()
			{
				return AssetType.ADDRESSABLE;
			}

			public string GetPath()
			{
				return null;
			}

			public string GetHash()
			{
				return null;
			}

			public int GetSize()
			{
				return 0;
			}
		}

		[SerializeField]
		private int platform;

		[SerializeField]
		private int status;

		[SerializeField]
		private string appVersion;

		[SerializeField]
		private int release;

		[SerializeField]
		private AssetsData[] assets;

		public Platform GetPlatform()
		{
			return Platform.IOS;
		}

		public Status GetStatus()
		{
			return Status.ACTIVE;
		}

		public string GetAppVersion()
		{
			return null;
		}

		public DressEnv.ReleaseType GetRelease()
		{
			return DressEnv.ReleaseType.LAUNCH;
		}

		public AssetsData[] GetAssets()
		{
			return null;
		}
	}
}
