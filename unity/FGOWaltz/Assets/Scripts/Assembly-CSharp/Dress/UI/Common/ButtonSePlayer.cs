using Dress.Core.Sound;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Dress.UI.Common
{
	// Ported from the ISIL: Awake subscribes to the Button's click (OnClickAsObservable,
	// TakeUntilDestroy) and plays clickSe through SeManager.
	// Rebuild: a pointer-click handler instead of an onClick listener, because the rebuild's screens
	// replace the buttons' listeners (RemoveAllListeners) and took the sound away with them.
	public class ButtonSePlayer : MonoBehaviour, IPointerClickHandler
	{
		public SeConstants clickSe;

		private SeConstants defSe;
		private UnityEngine.UI.Button button;

		private void Awake()
		{
			defSe = clickSe;
			button = GetComponent<UnityEngine.UI.Button>();
		}

		public void OnPointerClick(PointerEventData e)
		{
			if (e.button != PointerEventData.InputButton.Left) return;
			if (button && !button.IsInteractable()) return;
			if (button is Dress.UI.HomeMenuBar.MenuBarButton bar && !bar.Enable) return; // the screen already showing
			Rebuild.Audio.Sound.Se(clickSe);
		}

		public void ChangeNextSe(SeConstants se)
		{
			clickSe = se;
		}

		public void ResetSe()
		{
			clickSe = defSe;
		}
	}
}
