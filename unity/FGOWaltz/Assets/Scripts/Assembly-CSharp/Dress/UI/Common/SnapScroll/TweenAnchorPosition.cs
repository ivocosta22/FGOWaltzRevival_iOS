using System;
using UnityEngine;

namespace Dress.UI.Common.SnapScroll
{
	[Serializable]
	public class TweenAnchorPosition
	{
		[SerializeField]
		private bool isRunning;

		[SerializeField]
		private float time;

		[SerializeField]
		private RectTransform transform;

		[SerializeField]
		private Vector2 from;

		[SerializeField]
		private Vector2 to;

		[SerializeField]
		private float duration;

		[SerializeField]
		private float delay;

		[SerializeField]
		private Ease ease;

		[SerializeField]
		private Loop loop;

		public bool IsRunning
		{
			get
			{
				return false;
			}
		}

		public float Duration
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Delay
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Ease Ease
		{
			get
			{
				return Ease.Linear;
			}
			set
			{
			}
		}

		public Loop Loop
		{
			get
			{
				return Loop.None;
			}
			set
			{
			}
		}

		public void Run(RectTransform transform, Vector2 to)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private static float EvaluateProgress(float t, Ease ease, float duration)
		{
			return 0f;
		}
	}
}
