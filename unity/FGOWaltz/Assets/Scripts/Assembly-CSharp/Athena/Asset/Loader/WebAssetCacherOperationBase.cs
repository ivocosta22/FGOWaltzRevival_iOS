using System.IO;
using System.Security.Cryptography;
using Athena.Utility;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Athena.Asset.Loader
{
	public abstract class WebAssetCacherOperationBase : IAssetBundleResource
	{
		protected FileStream m_FileStream;

		protected SeekableAesStream m_AesStream;

		protected AsyncOperation m_RequestOperation;

		protected ProvideHandle m_ProvideHandle;

		protected AssetBundleRequestOptions m_Options;

		private WebRequestQueueOperation m_WebRequestQueueOperation;

		private int m_Retries;

		private const string BASE_PATH = "/AssetCache/";

		private const string kDataSufix = "_d";

		private const string kHashSufix = "_h";

		private static string s_CachePath;

		private static string s_Platform;

		private static SHA1CryptoServiceProvider s_SHA1;

		protected string cacheUrl;

		protected string cacheBasePath;

		protected string cachedAssetPath;

		public string CachedAssetPath
		{
			get
			{
				return null;
			}
		}

		protected void Init(ProvideHandle provideHandle)
		{
		}

		protected void QueueWebRequest(string url)
		{
		}

		private float PercentComplete()
		{
			return 0f;
		}

		private void WebRequestOperationCompleted(AsyncOperation op)
		{
		}

		public abstract void Start(ProvideHandle provideHandle);

		protected abstract void BeginOperation();

		protected abstract void OnWebRequestResultSucceed();

		protected abstract void OnWebRequestResultFailed();

		public void SetCacheUrl(string path)
		{
		}

		public string GetCachePath()
		{
			return null;
		}

		public bool IsCacheUrlSetted()
		{
			return false;
		}

		public bool isCacheValid()
		{
			return false;
		}

		public bool CheckHash(Hash128 hash)
		{
			return false;
		}

		public bool CheckHash(string hashStr)
		{
			return false;
		}

		public void SaveHash(Hash128 hash)
		{
		}

		public void SaveHash(string hashStr)
		{
		}

		public void DelCache()
		{
		}

		public static string GetCachePath(string url)
		{
			return null;
		}

		public static string GetCachedAssetPath(string url)
		{
			return null;
		}

		private static bool CheckVersion(string cachePath, uint version)
		{
			return false;
		}

		private static bool CheckHash(string cachePath, Hash128 hash)
		{
			return false;
		}

		public static bool CheckHash(string cachePath, string hashStr)
		{
			return false;
		}

		private static void SaveVersion(string cachePath, uint version)
		{
		}

		private static void SaveHash(string cachePath, Hash128 hash)
		{
		}

		private static void SaveHash(string cachePath, string hashStr)
		{
		}

		public static void DeleteAllCache()
		{
		}

		public AssetBundle GetAssetBundle()
		{
			return null;
		}
	}
}
