using System;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public static class ClickBlock
	{
		private static int click;

		private static IDisposable Create()
		{
			return null;
		}

		public static IObservable<IDisposable> OnClickAsObservableExclusive(this Button button)
		{
			return null;
		}
	}
}
