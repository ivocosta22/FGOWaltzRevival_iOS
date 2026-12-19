using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class BufIconPasvSkill : MonoBehaviour
	{
		[SerializeField]
		private Image tensionIcon;

		[SerializeField]
		private Image perfectIcon;

		public GameObject AnimRoot;

		public CanvasGroup AnimCanvasGroup;

		private float tensionIconWhide;

		private float prefectIconWhide;

		private void Awake()
		{
		}

		public void ActiveTention()
		{
		}

		public void ActivePerfect()
		{
		}

		public void Clear()
		{
		}

		public float GetTentionIconWidth()
		{
			return 0f;
		}

		public float GetPerfectIconWidth()
		{
			return 0f;
		}
	}
}
