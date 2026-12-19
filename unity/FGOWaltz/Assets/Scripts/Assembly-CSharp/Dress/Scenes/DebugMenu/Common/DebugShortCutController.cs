using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.Common
{
	public class DebugShortCutController : MonoBehaviour
	{
		[SerializeField]
		private Button highTouchButton;

		[SerializeField]
		private Button tensionUpButton;

		[SerializeField]
		private Button trickReChargeButton;

		[SerializeField]
		private Button forcedClearButton;

		public void SetButtonAction(Action<Unit> highTouch, Action<Unit> tensionUp, Action<Unit> recharge, Action<Unit> forcedClear)
		{
		}
	}
}
