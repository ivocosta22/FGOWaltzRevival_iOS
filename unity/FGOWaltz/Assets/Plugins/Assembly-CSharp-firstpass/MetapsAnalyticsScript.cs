using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MetapsAnalyticsScript : MonoBehaviour
{
	public enum AppSpotType
	{
		Interstitial = 0,
		Icon = 1,
		Banner = 2,
		BannerBig = 3,
		BannerRectangle = 4,
		Unknown = 9999
	}

	public enum IconOrientation
	{
		Horizontal = 0,
		Vertical = 1
	}

	public enum IconPosition
	{
		TopLeft = 0,
		Top = 1,
		TopRight = 2,
		Left = 3,
		Right = 4,
		BottomLeft = 5,
		Bottom = 6,
		BottomRight = 7
	}

	public enum BannerPosition
	{
		Top = 1,
		Bottom = 6
	}

	public enum NotLoadReason
	{
		LoadFailed = 0,
		NoRemoteSetting = 1,
		NoContent = 2,
		Unknown = 9999
	}

	public enum NotShowReason
	{
		NotLoaded = 0,
		InvalidGui = 1,
		AlreadyShown = 2,
		Unknown = 9999
	}

	public enum DismissReason
	{
		BackButton = 0,
		CloseButton = 1,
		OutsideClicked = 2,
		MethodCall = 3,
		OpenUrl = 4,
		TargetClicked = 5,
		Unknown = 9999
	}

	public abstract class IPlatformBridge
	{
		public abstract void SetCallbackHandlerImpl(string handlerName);

		public abstract void InitializeImpl(string applicationId, int sessionTime);

		public abstract bool IsInitializedImpl();

		public abstract void StartSessionImpl();

		public abstract void StopSessionImpl();

		public abstract void TrackPurchaseImpl(string productId, double price, string currency);

		public abstract void TrackEventImpl(string category, string name, int value);

		public abstract void TrackSpendImpl(string category, string name, int value);

		public abstract void SetLogEnabledImpl(bool enabled);

		public abstract void SetLocationEnabledImpl(bool enabled);

		public abstract void SetCurrentPageImpl(string currentPage);

		public abstract void SetAttributeImpl(string key, string value);

		public abstract void SetUserProfileImpl(string profileKey, string profileValue);

		public abstract void TrackActionImpl(string name);

		public abstract void TrackActionImpl(string name, string value);

		public abstract Campaign GetMatchedCampaignImpl();

		public abstract void SetDeviceTokenStringImpl(string deviceTokenString);

		public abstract void ReceiveNotificationIdImpl(string notificationId, string customText);

		public abstract string GetPushNotificationCustomTextImpl();

		public abstract bool IsPushNotificationEnabledImpl();

		public abstract bool SetPushNotificationEnabledImpl(bool enabled);

		public abstract void StartAppSpotLoadingImpl(string androidSpotCode, string iosSpotCode, AppSpotType appSpotType, AppSpotConfig appSpotConfig);

		public abstract bool IsAppSpotLoadedImpl(string spotCode);

		public abstract void ShowAppSpotImpl(string spotCode);

		public abstract void DismissAppSpotImpl(string spotCode);

		public abstract bool isGdprCountryIncludedImpl();

		public abstract bool isGdprUserNeedConfirmImpl();

		public abstract bool isGdprUserAllowedImpl();

		public abstract bool setGdprUserAllowedImpl(bool allowed);

		public abstract bool updateCreateNotificationChannelImpl(string id, string name);

		public abstract bool deleteNotificationChannelImpl(string id);
	}

	public class Campaign
	{
		public string deferredDeepLink;

		public Campaign()
		{
		}

		public Campaign(string deferredDeepLink)
		{
		}
	}

	public class AppSpotConfig
	{
		public IconPosition iconPosition;

		public int iconCount;

		public IconOrientation iconOrientation;

		public BannerPosition bannerPosition;

		public bool bannerFitScreenWidth;
	}

	public class AppSpot
	{
		private string spotCode;

		public AppSpot(string androidSpotCode, string iosSpotCode, AppSpotType appSpotType, AppSpotConfig appSpotConfig)
		{
		}

		public bool IsLoaded()
		{
			return false;
		}

		public void Show()
		{
		}

		public void Dismiss()
		{
		}
	}

	public const string ProfileKeyOriginalId = "ORIGINAL_ID";

	public const string ProfileKeyName = "NAME";

	public const string ProfileKeyAge = "AGE";

	public const string ProfileKeyAgeGroup = "AGE_GROUP";

	public const string ProfileKeyBirthday = "BIRTHDAY";

	public const string ProfileKeyGender = "GENDER";

	public const string ProfileKeyLevel = "LEVEL";

	public const string ProfileKeyRank = "RANK";

	public const string ProfileKeyFriendsCount = "FRIENDS_COUNT";

	public string iosApplicationId;

	public string androidApplicationId;

	private string applicationId;

	public bool useDebugLog;

	public bool locationEnabled;

	public bool useApns;

	private MetapsAnalyticsNotification notification;

	public int sessionTime;

	private static IPlatformBridge scriptBridge;

	private bool isNextBootup;

	private object nextBootupLock;

	[CompilerGenerated]
	private static Action<Campaign> m_onCampaignMatch;

	[CompilerGenerated]
	private static Action<string, AppSpotType> m_onAppSpotLoad;

	[CompilerGenerated]
	private static Action<string, AppSpotType, NotLoadReason> m_onAppSpotNotLoad;

	[CompilerGenerated]
	private static Action<string, AppSpotType> m_onAppSpotShow;

	[CompilerGenerated]
	private static Action<string, AppSpotType, NotShowReason> m_onAppSpotNotShow;

	[CompilerGenerated]
	private static Action<string, AppSpotType, DismissReason> m_onAppSpotDismiss;

	[CompilerGenerated]
	private static Action<string, AppSpotType, string> m_onAppSpotClick;

	public static event Action<Campaign> onCampaignMatch
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string, AppSpotType> onAppSpotLoad
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string, AppSpotType, NotLoadReason> onAppSpotNotLoad
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string, AppSpotType> onAppSpotShow
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string, AppSpotType, NotShowReason> onAppSpotNotShow
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string, AppSpotType, DismissReason> onAppSpotDismiss
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string, AppSpotType, string> onAppSpotClick
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void Awake()
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	public static bool IsInitialized()
	{
		return false;
	}

	public static void TrackPurchase(string productId, double price, string currency)
	{
	}

	public static void TrackEvent(string category, string name)
	{
	}

	public static void TrackEvent(string category, string name, int value)
	{
	}

	public static void TrackSpend(string category, string name, int value)
	{
	}

	public static void SetLogEnabled(bool enabled)
	{
	}

	public static void SetLocationEnabled(bool enabled)
	{
	}

	public static void SetCurrentPage(string currentPage)
	{
	}

	public static void SetAttribute(string key, string value)
	{
	}

	public static void SetUserProfile(string profileKey, string profileValue)
	{
	}

	public static void TrackAction(string name)
	{
	}

	public static void TrackAction(string name, string value)
	{
	}

	public static Campaign GetMatchedCampaign()
	{
		return null;
	}

	public static string GetPushNotificationCustomText()
	{
		return null;
	}

	public static bool IsPushNotificationEnabled()
	{
		return false;
	}

	public static bool SetPushNotificationEnabled(bool enabled)
	{
		return false;
	}

	public static AppSpot StartAppSpotLoading(string androidSpotCode, string iosSpotCode, AppSpotType appSpotType, AppSpotConfig appSpotConfig)
	{
		return null;
	}

	public static bool isGdprCountryIncluded()
	{
		return false;
	}

	public static bool isGdprUserNeedConfirm()
	{
		return false;
	}

	public static bool isGdprUserAllowed()
	{
		return false;
	}

	public static bool setGdprUserAllowed(bool allowed)
	{
		return false;
	}

	public static bool updateCreateNotificationChannel(string id, string name)
	{
		return false;
	}

	public static bool deleteNotificationChannel(string id)
	{
		return false;
	}

	public void CampaignListenerOnCampaignMatched(string paramsStr)
	{
	}

	public void AppSpotListenerOnLoad(string paramsStr)
	{
	}

	public void AppSpotListenerOnNotLoad(string paramsStr)
	{
	}

	public void AppSpotListenerOnShow(string paramsStr)
	{
	}

	public void AppSpotListenerOnNotShow(string paramsStr)
	{
	}

	public void AppSpotListenerOnDismiss(string paramsStr)
	{
	}

	public void AppSpotListenerOnClick(string paramsStr)
	{
	}
}
