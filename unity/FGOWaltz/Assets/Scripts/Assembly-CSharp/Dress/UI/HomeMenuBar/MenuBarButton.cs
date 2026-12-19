using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.HomeMenuBar
{
	public class MenuBarButton : Button
	{
		// Rebuild: off for the button whose screen is showing (SetButtonMode), where a click does
		// nothing and plays no sound (ButtonSePlayer checks it). The original's setter also shows
		// child 0 (the DisableImage); HomeScreen.UpdateMenuBar does that itself.
		private bool enable = true;

		public bool Enable
		{
			get
			{
				return enable;
			}
			set
			{
				enable = value;
			}
		}

		public bool Interactable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void SetSprite(Sprite s0, Sprite s1)
		{
		}

		public void SetColor(Color c)
		{
		}

		public void SetDisabledColor()
		{
		}

		public void SetNormalColor()
		{
		}
	}
}
