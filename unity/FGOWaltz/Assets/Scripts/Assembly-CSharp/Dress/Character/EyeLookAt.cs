using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Dress.Character
{
	public class EyeLookAt : MonoBehaviour
	{
		[Serializable]
		public class EyeAdjustData
		{
			public float ratio;

			public float limit;
		}

		[SerializeField]
		private Transform lookAtTarget;

		public EyeAdjustData eyeOuter;

		public EyeAdjustData eyeInner;

		public EyeAdjustData eyeUp;

		public EyeAdjustData eyeDown;

		public float ikWeight;

		public float ikHeadWeight;

		[SerializeField]
		private float halfIPD;

		public float headLimitThresholdAngle;

		public float headLimit;

		public float headSpeed;

		public bool homeMode;

		private SkinnedMeshRenderer blendSkin;

		[SerializeField]
		private Transform lookAtBase;

		private LookAtIK lookAtIK;

		private float transitionLength;

		private int transition;

		private float transitionTime;

		private float eyeOuterBackup;

		private float eyeInnerBackup;

		private float eyeUpBackup;

		private float eyeDownBackup;

		private Transform headTransform;

		private Vector3 tmpVec;

		private float ikHeadWeightStartWeight;

		private float ikHeadWeightNextWeight;

		private int ikHeadWeightStartFrame;

		private int ikHeadWeightDurationFrame;

		public bool Pause { get; set; }

		public void SetMeshRenderer(Transform lookAtBase, SkinnedMeshRenderer smr)
		{
		}

		public void SetLookAtTarget(Transform target)
		{
		}

		public void SetSoftActive(bool isActive, float time = 0f)
		{
		}

		private void LateUpdate()
		{
		}

		private void Start()
		{
		}

		private void LookPoint(Vector3 target)
		{
		}

		private void UpdateBlendShape(ShapeIndex index, float angle, EyeAdjustData adjust)
		{
		}

		public void SetEnableUpdate(bool enable)
		{
		}

		public void SetIkHeadWeight(float weight, int startFrame = 0, int durationFrame = 0)
		{
		}

		public void SetIKWeight(float value)
		{
		}

		public void UpdateFrame(int nowFrame)
		{
		}
	}
}
