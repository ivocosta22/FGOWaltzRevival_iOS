using System;
using UniRx;
using UnityEngine;

namespace Dress.Scenes.Home
{
	public class AnimationCameraController : MonoBehaviour
	{
		[SerializeField]
		private Animator animator;

		[SerializeField]
		private Transform locator;

		private int state;

		private Subject<Unit> onAnimationReadySubject;

		private Vector3 offset;

		public Animator Animator
		{
			get
			{
				return null;
			}
		}

		public Transform Locator
		{
			get
			{
				return null;
			}
		}

		public Transform CameraRig { get; set; }

		public IObservable<Unit> OnAnimationReady
		{
			get
			{
				return null;
			}
		}

		public void SetActive(bool active)
		{
		}

		public void SetPause(bool pause)
		{
		}

		public void SetTransform(Vector3 pos, Quaternion rot)
		{
		}

		public void setOffset(Vector3 pos)
		{
		}

		public void Play(int state)
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
