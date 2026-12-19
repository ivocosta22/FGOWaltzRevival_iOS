using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class CostumeIcon : MonoBehaviour
	{
		[SerializeField]
		private Image icon;

		[SerializeField]
		private GameObject mask;

		[SerializeField]
		private GameObject lockedText;

		[SerializeField]
		private GameObject equipedText;

		[SerializeField]
		private Transform equipIconPositon;

		[SerializeField]
		private Transform unequipButtonPosition;

		[SerializeField]
		private Transform slotNumberPositon;

		private bool equiped;

		private Button button;

		public Transform EquipIconPositon
		{
			get
			{
				return null;
			}
		}

		public Transform UnequipButtonPosition
		{
			get
			{
				return null;
			}
		}

		public Transform SlotNumberPosition
		{
			get
			{
				return null;
			}
		}

		public string id { get; private set; }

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

		public bool Equiped
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool TemporaryEquip
		{
			set
			{
			}
		}

		public Button Button
		{
			get
			{
				return null;
			}
		}

		private void Awake()
		{
		}

		public void Initialize(string id)
		{
		}
	}
}
