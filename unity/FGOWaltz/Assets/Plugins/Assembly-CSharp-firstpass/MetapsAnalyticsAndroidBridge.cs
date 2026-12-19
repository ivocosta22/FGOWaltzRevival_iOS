using UnityEngine;

public class MetapsAnalyticsAndroidBridge : MetapsAnalyticsScript.IPlatformBridge
{
	public class AndroidCampaign : MetapsAnalyticsScript.Campaign
	{
		public AndroidCampaign(AndroidJavaObject androidCampaign)
		{
		}
	}

	private static AndroidJavaClass analyticsAndroid;

	private static AndroidJavaClass AnalyticsAndroid
	{
		get
		{
			return null;
		}
	}

	public override void SetCallbackHandlerImpl(string handlerName)
	{
	}

	public override void InitializeImpl(string applicationId, int sessionTime)
	{
	}

	public override bool IsInitializedImpl()
	{
		return false;
	}

	public override void StartSessionImpl()
	{
	}

	public override void StopSessionImpl()
	{
	}

	public override void TrackPurchaseImpl(string productId, double price, string currency)
	{
	}

	public override void TrackEventImpl(string category, string name, int value)
	{
	}

	public override void TrackSpendImpl(string category, string name, int value)
	{
	}

	public override void SetLogEnabledImpl(bool enabled)
	{
	}

	public override void SetLocationEnabledImpl(bool enabled)
	{
	}

	public override void SetCurrentPageImpl(string currentPage)
	{
	}

	public override void SetAttributeImpl(string key, string value)
	{
	}

	public override void SetUserProfileImpl(string profileKey, string profileValue)
	{
	}

	public override void TrackActionImpl(string name)
	{
	}

	public override void TrackActionImpl(string name, string value)
	{
	}

	public override MetapsAnalyticsScript.Campaign GetMatchedCampaignImpl()
	{
		return null;
	}

	public override void SetDeviceTokenStringImpl(string deviceTokenString)
	{
	}

	public override void ReceiveNotificationIdImpl(string notificationId, string customText)
	{
	}

	public override string GetPushNotificationCustomTextImpl()
	{
		return null;
	}

	public override bool IsPushNotificationEnabledImpl()
	{
		return false;
	}

	public override bool SetPushNotificationEnabledImpl(bool enabled)
	{
		return false;
	}

	public override void StartAppSpotLoadingImpl(string androidSpotCode, string iosSpotCode, MetapsAnalyticsScript.AppSpotType appSpotType, MetapsAnalyticsScript.AppSpotConfig appSpotConfig)
	{
	}

	public override bool IsAppSpotLoadedImpl(string spotCode)
	{
		return false;
	}

	public override void ShowAppSpotImpl(string spotCode)
	{
	}

	public override void DismissAppSpotImpl(string spotCode)
	{
	}

	public override bool isGdprCountryIncludedImpl()
	{
		return false;
	}

	public override bool isGdprUserNeedConfirmImpl()
	{
		return false;
	}

	public override bool isGdprUserAllowedImpl()
	{
		return false;
	}

	public override bool setGdprUserAllowedImpl(bool allowed)
	{
		return false;
	}

	public override bool updateCreateNotificationChannelImpl(string id, string name)
	{
		return false;
	}

	public override bool deleteNotificationChannelImpl(string id)
	{
		return false;
	}
}
