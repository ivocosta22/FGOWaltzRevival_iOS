using UnityEngine;

namespace Dress.Character
{
	public class EyeShaking : MonoBehaviour
	{
		[SerializeField]
		private float speed;

		[SerializeField]
		private int intensity;

		[SerializeField]
		private float intervalMin;

		[SerializeField]
		private float intervalMax;

		public bool pause;

		private readonly int[] SHAPE_EYE_INDEX_L;

		private readonly int[] SHAPE_EYE_INDEX_R;

		private SkinnedMeshRenderer blendSkin;

		private EyeLookAt eyeLookAt;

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

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void OnEnable()
		{
		}

		private void LateUpdate()
		{
		}

		private void ResetBlendShape()
		{
		}
	}
}
