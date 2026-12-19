using System.Collections.Generic;
using UnityEngine;

namespace Dress.Character
{
	public class BlendShapeFace : MonoBehaviour
	{
		[SerializeField]
		private Animator animator;

		[SerializeField]
		private SkinnedMeshRenderer mesh;

		[SerializeField]
		private bool maskFacial;

		[SerializeField]
		private bool maskLip;

		private AnimationClip animClip;

		private float animStartTime;

		private float animEndTime;

		private float animPauseTime;

		private RuntimeAnimatorController originalController;

		private AnimatorOverrideController overrideController;

		private readonly float[] buffer;

		private readonly List<KeyValuePair<AnimationClip, AnimationClip>> tmpList;

		public static readonly int FacialHash;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void ClearBuffer()
		{
		}

		private void ResetMesh()
		{
		}

		public void Play(AnimationClip animClip, float startTime, float endTime = 0f, bool locked = false)
		{
		}

		public void Stop()
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public bool IsPlaying()
		{
			return false;
		}

		public void SetMask(bool facial, bool lip)
		{
		}

		public float[] GetBlendShapeWeights()
		{
			return null;
		}

		public float GetBlendShapeWeight(ShapeIndex index)
		{
			return 0f;
		}
	}
}
