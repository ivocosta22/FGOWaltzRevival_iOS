using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class QuestToggleButton : MonoBehaviour
	{
		[SerializeField]
		private GameObject disable;

		[SerializeField]
		private GameObject normal;

		[SerializeField]
		private GameObject active;

		[SerializeField]
		private UnlockButton locked;

		public string Description;

		private string label;

		public Button Button { get; private set; }

		public Button UnlockButton
		{
			get
			{
				return null;
			}
		}

		public string Label
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool Enabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Active
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void Lock(int unlockDP, bool displayDP = true)
		{
		}

		public void Unlock()
		{
		}
	}
}
