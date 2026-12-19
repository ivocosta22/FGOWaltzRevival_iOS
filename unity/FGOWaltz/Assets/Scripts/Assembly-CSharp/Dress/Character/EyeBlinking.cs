using UnityEngine;

namespace Dress.Character
{
	public class EyeBlinking : MonoBehaviour
	{
		[SerializeField]
		private float speed;

		[SerializeField]
		private float intervalMin;

		[SerializeField]
		private float intervalMax;

		public bool pause;

		private const float WEIGHTMAX = 100f;

		private const int SHAPE_EYE_INDEX = 5;

		private SkinnedMeshRenderer blendSkin;

		private float time;

		private float nextTime;

		private bool running;

		private float CreateNextTime
		{
			get
			{
				return 0f;
			}
		}

		public void SetMeshRenderer(SkinnedMeshRenderer mr)
		{
		}

		private void OnDisable()
		{
		}

		private void OnEnable()
		{
		}

		public void SetNextTime(float time)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
