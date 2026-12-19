using Dress.Core.Common;
using UnityEngine;

namespace Dress.Map.MapEffect
{
	public class AnimeSpeedup : MapGimmick
	{
		[SerializeField]
		private SpinupTween spinupTween;

		private bool isActive;

		private Animator animator;

		private bool pause;

		private void Start()
		{
		}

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
