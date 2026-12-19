using UnityEngine;

namespace Dress.Core
{
	public class Camera3DController : MonoBehaviour
	{
		public static readonly float BASE_WIDTH;

		public static readonly float BASE_HEIGHT;

		[SerializeField]
		private bool ignoreSafearea;

		private Camera cam;

		private float defaultFov;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void UpdateFieldOfView()
		{
		}
	}
}
