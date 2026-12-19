using UnityEngine;

namespace Dress.Scenes.DanceProgram
{
	public class QuestToggleGroup : MonoBehaviour
	{
		[SerializeField]
		[TextArea]
		private string[] labels;

		private int activeId;

		public QuestToggleButton[] Buttons { get; private set; }

		public QuestToggleButton ActiveButton
		{
			get
			{
				return null;
			}
		}

		public int ActiveId
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}
	}
}
