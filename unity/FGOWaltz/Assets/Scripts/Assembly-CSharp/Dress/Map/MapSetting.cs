using Dress.Core.Graphics;
using OneLine;
using UnityEngine;

namespace Dress.Map
{
	[CreateAssetMenu]
	public class MapSetting : ScriptableObject
	{
		[SerializeField]
		public string mapName;

		[SerializeField]
		public MapTimeSpan timeSpan;

		[Separator]
		[SerializeField]
		public GameObject charaLightPrefab;

		[SerializeField]
		public Color ambientColor;

		[Separator]
		[SerializeField]
		public bool fog;

		[SerializeField]
		public Color fogColor;

		[SerializeField]
		public FogMode fogMode;

		[SerializeField]
		public float fogDensity;

		[SerializeField]
		public float fogStartDistance;

		[SerializeField]
		public float fogEndDistance;

		[Separator]
		[SerializeField]
		public Color shadowColor;

		[SerializeField]
		public Vector3 shadowDirection;

		[Separator]
		[SerializeField]
		private CustomPostProcessSetting mainPostProcessSetting;

		[Separator]
		[SerializeField]
		private CustomPostProcessSetting mapPostProcessSetting;

		public MapTimeSpan TimeSpan
		{
			get
			{
				return (MapTimeSpan)0;
			}
		}

		public bool Fog
		{
			get
			{
				return false;
			}
		}

		public Color FogColor
		{
			get
			{
				return default(Color);
			}
		}

		public float FogDensity
		{
			get
			{
				return 0f;
			}
		}

		public FogMode FogMode
		{
			get
			{
				return (FogMode)0;
			}
		}

		public float FogStartDistance
		{
			get
			{
				return 0f;
			}
		}

		public float FogEndDistance
		{
			get
			{
				return 0f;
			}
		}

		public Color ShadowColor
		{
			get
			{
				return default(Color);
			}
		}

		public CustomPostProcessSetting MainPostProcessSetting
		{
			get
			{
				return null;
			}
		}

		public CustomPostProcessSetting MapPostProcessSetting
		{
			get
			{
				return null;
			}
		}
	}
}
