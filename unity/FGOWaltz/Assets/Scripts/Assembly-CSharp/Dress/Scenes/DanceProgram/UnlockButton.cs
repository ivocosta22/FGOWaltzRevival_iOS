using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class UnlockButton : MonoBehaviour
	{
		[SerializeField]
		private Button button;

		[SerializeField]
		private TextMeshProUGUI unlockDP;

		public Button Button
		{
			get
			{
				return null;
			}
		}

		public int UnlockDP
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool Locked
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void SetActive(bool value)
		{
		}
	}
}
