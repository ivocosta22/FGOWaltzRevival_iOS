using System;
using UniRx;
using UnityEngine.UI;

namespace Dress.UI.Common
{
	public static class UGUIRxExtensions
	{
		public static IObservable<Unit> OnClickSoloAsObservable(this Button button, float allowNextInputIntervalSeconds = 0.5f)
		{
			return null;
		}

		public static IObservable<Unit> OnLongPressDownAsObservable(this Button button, float longPressJudgeSeconds = 0.5f)
		{
			return null;
		}

		public static IObservable<Unit> OnPressDownIntervalAsObservable(this Button button, float onNextIntervalSeconds = 0.25f)
		{
			return null;
		}
	}
}
