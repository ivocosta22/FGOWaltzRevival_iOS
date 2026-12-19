using UnityEngine;

namespace Dress.UI.Common
{
	public class SafeAreaContentFitter : MonoBehaviour
	{
		private bool firstUpdate;

		private static bool IsPortrait
		{
			get
			{
				return false;
			}
		}

		private static bool EmulateIphoneXSafeArea
		{
			get
			{
				return false;
			}
		}

		private void Awake()
		{
		}

		public bool UpdateSafeArea()
		{
			return false;
		}

		public static Rect GetSafeArea()
		{
			return default(Rect);
		}

		public static bool GetAnchor(Rect area, ref Vector2 anchorMin, ref Vector2 anchorMax)
		{
			return false;
		}

		private bool ApplySafeArea(Rect area)
		{
			return false;
		}

		private void Update()
		{
		}
	}
}
