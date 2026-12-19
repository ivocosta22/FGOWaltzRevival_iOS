using System;
using OneLine;
using UnityEngine;

namespace Dress.Core.Graphics
{
	[CreateAssetMenu]
	public class CustomPostProcessSetting : ScriptableObject
	{
		[Serializable]
		public class DofSetting
		{
			[SerializeField]
			public float intensity;

			[SerializeField]
			public float nearMinLength;

			[SerializeField]
			public float nearMaxLength;

			[SerializeField]
			public float farMinLength;

			[SerializeField]
			public float farMaxLength;
		}

		[Separator]
		[SerializeField]
		public bool DofEnabled;

		[SerializeField]
		public float DofFocusMinDistance;

		[SerializeField]
		public DofSetting DofFocusMinSetting;

		[SerializeField]
		public float DofFocusMaxDistance;

		[SerializeField]
		public DofSetting DofFocusMaxSetting;

		[Separator]
		[SerializeField]
		public bool BloomEnabled;

		[SerializeField]
		public float BloomThreshold;

		[SerializeField]
		public float BloomIntensity;

		[SerializeField]
		public float BloomBlurSize;

		[SerializeField]
		public int BloomBlurIterations;

		public float DofIntensity(float distance)
		{
			return 0f;
		}

		public float DofNearMinLength(float distance)
		{
			return 0f;
		}

		public float DofNearMaxLength(float distance)
		{
			return 0f;
		}

		public float DofFarMinLength(float distance)
		{
			return 0f;
		}

		public float DofFarMaxLength(float distance)
		{
			return 0f;
		}

		private float GetDofDistanceRatio(float distance)
		{
			return 0f;
		}
	}
}
