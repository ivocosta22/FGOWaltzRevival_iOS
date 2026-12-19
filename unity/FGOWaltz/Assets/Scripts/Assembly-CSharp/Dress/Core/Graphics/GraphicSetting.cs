using System;
using OneLine;
using UnityEngine;

namespace Dress.Core.Graphics
{
	public class GraphicSetting : MonoBehaviour
	{
		[Serializable]
		public class ShadowSetting
		{
			[SerializeField]
			public ShadowResolution resolution;

			[SerializeField]
			public float distanceMin;

			[SerializeField]
			public float distanceMax;
		}

		public enum GraphicQualityType
		{
			LOW = 0,
			MIDDLE = 1,
			HIGH = 2,
			SUPERLOW = 99
		}

		[Serializable]
		public class GraphicQualitySetting
		{
			public GraphicQualityType type;

			public bool postProcessingEnabled;

			public bool shadowEnabled;

			public float resolutionRate;

			public bool fullFrameRateEnabled;
		}

		[Separator]
		[SerializeField]
		private float shadowTargetDistanceMin;

		[SerializeField]
		private float shadowTargetDistanceMax;

		[SerializeField]
		private ShadowSetting[] shadowSettings;

		[Separator]
		[SerializeField]
		private GraphicQualitySetting[] graphicQualitySettings;

		[SerializeField]
		private int screenBaseWidth;

		[SerializeField]
		private int screenBaseHeight;

		private ShadowSetting currentShadowSetting;

		private GraphicQualitySetting currentGraphicQualitySetting;

		public int originalScreenWidth;

		public int originalScreenHeight;

		public float ShadowDistanceMin
		{
			get
			{
				return 0f;
			}
		}

		public float ShadowDistanceMax
		{
			get
			{
				return 0f;
			}
		}

		public float ShadowTargetDistanceMin
		{
			get
			{
				return 0f;
			}
		}

		public float ShadowTargetDistanceMax
		{
			get
			{
				return 0f;
			}
		}

		public static GraphicSetting Instance { get; private set; }

		public static void Initialize(GameObject prefab)
		{
		}

		private ShadowSetting GetShadowSetting()
		{
			return null;
		}

		public void SetGraphicQualitySetting(GraphicQualityType type)
		{
		}

		public GraphicQualitySetting GetGraphicQualitySetting()
		{
			return null;
		}
	}
}
