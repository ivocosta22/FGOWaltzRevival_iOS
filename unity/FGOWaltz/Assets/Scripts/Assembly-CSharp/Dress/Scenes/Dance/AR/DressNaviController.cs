using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.AR
{
	public class DressNaviController : MonoBehaviour
	{
		[SerializeField]
		private GameObject target;

		[SerializeField]
		private Vector3 baseScale;

		[SerializeField]
		private float baseY;

		[SerializeField]
		private Image targetImage;

		[SerializeField]
		private Sprite[] imageSprites;

		[SerializeField]
		private Material[] materialSprites;

		private int nowIndex;

		private Animator[] animators;

		public GameObject Target
		{
			get
			{
				return null;
			}
		}

		public float BaseY
		{
			get
			{
				return 0f;
			}
		}

		public void SetActive(bool active)
		{
		}

		public void ChangeImage(int index)
		{
		}

		public float GetDistance()
		{
			return 0f;
		}

		private void LateUpdate()
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}
	}
}
