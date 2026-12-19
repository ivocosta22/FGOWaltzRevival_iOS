namespace Dress.Core.Network
{
	public class NetworkSetting
	{
		private static readonly string API_KEY;

		private static readonly string VERSION_CHECK_URI;

		private static readonly int VERSION_CHECK_TIMEOUT;

		private static readonly int VERSION_CHECK_RETRY_COUNT;

		private static readonly string ASSETS_URI;

		private static readonly int ASSETS_DOWNLOAD_TIMEOUT;

		private static readonly string ASSETS_DOWNLOAD_PATH;

		public static string GetApiKey()
		{
			return null;
		}

		public static string GetVersionCheckUri()
		{
			return null;
		}

		public static int GetVersionCheckTimeoutSecond()
		{
			return 0;
		}

		public static int GetVersionCheckRetryCount()
		{
			return 0;
		}

		public static string GetAssetsUri(string path)
		{
			return null;
		}

		public static int GetAssetsDownloadTimeout()
		{
			return 0;
		}

		public static string GetAssetsDownloadPath(string path)
		{
			return null;
		}

		public static bool IsNetworkReachable()
		{
			return false;
		}
	}
}
