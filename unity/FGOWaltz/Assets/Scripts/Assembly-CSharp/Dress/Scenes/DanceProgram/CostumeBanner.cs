using System.Collections.Generic;
using Dress.Scenes.Dance;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class CostumeBanner : MonoBehaviour
	{
		[SerializeField]
		private Image skillIcon;

		[SerializeField]
		private Image costumeIcon;

		[SerializeField]
		private SlotNumber slotNumber;

		[SerializeField]
		private TextMeshProUGUI costumeName;

		[SerializeField]
		private TextMeshProUGUI flavorText;

		[SerializeField]
		private TextMeshProUGUI skillName;

		[SerializeField]
		private GameObject frame;

		[SerializeField]
		private GameObject tensionUpGroup;

		[SerializeField]
		private GameObject danceTrickGroup;

		[SerializeField]
		private TextMeshProUGUI tensionUpSkillEffect;

		[SerializeField]
		private TextMeshProUGUI danceTrickSkillEffect;

		[SerializeField]
		private Transform danceTrickCommandList;

		[SerializeField]
		private GameObject danceTrickCommandIcon;

		[SerializeField]
		private GameObject skillMask;

		[SerializeField]
		private UnlockButton lockMask;

		[SerializeField]
		private Button changeButton;

		[SerializeField]
		private QuestToggleButton randomButton;

		[SerializeField]
		private GameObject randomMask;

		[SerializeField]
		private SpriteAtlas skillIcons;

		private Sprite nullIcon;

		private Sprite nullSkillIcon;

		private List<GameObject> danceTrickCommands;

		private int songId;

		private Difficulty difficulty;

		public Image CostumeIcon
		{
			get
			{
				return null;
			}
		}

		public int No
		{
			get
			{
				return 0;
			}
		}

		public Button UnlockButton
		{
			get
			{
				return null;
			}
		}

		public Button ChangeButton
		{
			get
			{
				return null;
			}
		}

		public QuestToggleButton RandomButton
		{
			get
			{
				return null;
			}
		}

		public int SongId
		{
			get
			{
				return 0;
			}
		}

		public Difficulty Difficulty
		{
			get
			{
				return (Difficulty)0;
			}
		}

		private void Awake()
		{
		}

		public void Initialize(DressSetting.Dress dress, bool changeable, int songId, Difficulty difficulty)
		{
		}

		public void Clear(bool changeable = true)
		{
		}

		public void Lock(int unlockDP)
		{
		}

		public void Unlock()
		{
		}

		public void DisplayRandom(bool value)
		{
		}

		public void ActivateRandom(bool value)
		{
		}

		private void ClearCommands()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
