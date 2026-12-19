using Dress.Core.Graphics;
using UnityEngine;

namespace Dress.Core
{
	public class CameraWorker : MonoBehaviour
	{
		public bool autoUpdate;

		public Camera mainCamera;

		public CustomPostProcessSetting mainPPSetting;

		[SerializeField]
		private CustomPostProcessSetting defaulltMainPPSetting;

		public Camera mapCamera;

		public CustomPostProcessSetting mapPPSetting;

		[SerializeField]
		private CustomPostProcessSetting defaulltMapPPSetting;

		private RenderTexture renderTexture;

		public Transform dofTarget;

		public Vector3 dofTargetAdjust;

		private Vector3 dofTargetPosition;

		public RenderTexture RenderTexture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static CameraWorker FindCameraWorker()
		{
			return null;
		}

		private void Start()
		{
		}

		public void SetDofTarget(Transform target, Vector3 adjust)
		{
		}

		public void SetDofTarget(Transform target)
		{
		}

		private void LateUpdate()
		{
		}

		private void UpdatePostProcess(Camera cam, CustomPostProcessSetting setting, float targetLength)
		{
		}

		private void UpdateShadowDistance(float targetLength)
		{
		}
	}
}
