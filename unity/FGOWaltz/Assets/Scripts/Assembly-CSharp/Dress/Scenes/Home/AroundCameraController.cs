using Dress.Character;
using Dress.Core;
using Dress.Core.Input;
using UnityEngine;

namespace Dress.Scenes.Home
{
	public class AroundCameraController
	{
		private Vector3 targetPos;

		private Vector3 targetRot;

		private Vector3 forward;

		private Quaternion startRot;

		private Transform dofTarget;

		private float distance;

		private float startDistance;

		public bool IsStartPos { get; set; }

		public HomeCameraSetting Setting { get; set; }

		public void SetTarget(Transform target, Transform dofTarget = null)
		{
		}

		public void SetTarget(ActorController actor, Transform dofTarget = null)
		{
		}

		public void SetTarget(Vector3 pos, Transform dofTarget = null)
		{
		}

		private void cameraZoom(float zoom)
		{
		}

		public void Reset()
		{
		}

		public void SetStartTransform(Transform transform)
		{
		}

		public void Update(TouchInput touchInput)
		{
		}

		public void LateUpdate(Transform camera, ActorController actor = null, CameraWorker cameraWorker = null)
		{
		}
	}
}
