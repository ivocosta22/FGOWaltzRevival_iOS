using Dress.Core.Common;
using UnityEngine;

namespace Dress.Map.MapEffect
{
	public class SpinFree : MapGimmick
	{
		public bool spin;

		public bool spinParent;

		[HideInInspector]
		public bool clockwise;

		[HideInInspector]
		public float direction;

		[HideInInspector]
		public float directionChangeSpeed;

		[SerializeField]
		private SpinupTween spinupTween;

		private bool pause;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		public override void SetPause(bool pause)
		{
		}
	}
}
