namespace Dress.Core
{
	public static class DressEnv
	{
		public enum ReleaseType
		{
			BuiltIn = -1,
			LAUNCH = 0,
			RELEASE1 = 1,
			RELEASE2 = 2
		}

		public static string SiteUrlNotice;

		public static string ColorWhite;

		public static string ColorRed;

		public static string ColorBlue;

		public static string ColorOrange;

		public static string ColorBlue2;

		public static string ColorYellow;

		public static string[] encryptKeys;

		public static ReleaseType Release { get; private set; }

		public static bool IsOnline { get; private set; }

		public static bool IsOnlineCheck { get; private set; }

		public static bool IsServiceClosed { get; private set; }

		public static bool IsARActive { get; private set; }

		public static void SetRelease(ReleaseType release)
		{
		}

		public static void SetOnline(bool flag)
		{
		}

		public static void SetServiceClosed(bool flag)
		{
		}

		public static void SetARActive(bool flag)
		{
		}

		public static string GetEncryptKey()
		{
			return null;
		}

		public static string GetEncryptSalt()
		{
			return null;
		}
	}
}
