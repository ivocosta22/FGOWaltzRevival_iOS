using System;
using Dress.Core.Graphics;
using Dress.Core.Sound;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	[CreateAssetMenu]
	public class DanceTensionUpSceneEffectSetting : ScriptableObject
	{
		[Serializable]
		public class ParticleSetting
		{
			public GameObject prefab;

			public string rootName;
		}

		[Serializable]
		public class LightSetting
		{
			public string name;

			public Vector3 rotation;

			public Color color;

			public float intensity;

			public LayerMask layer;
		}

		public VoiceConstants[] voiceIds;

		public CustomPostProcessSetting mainPPSetting;

		public CustomPostProcessSetting mapPPSetting;

		public ParticleSetting[] particles;

		public LightSetting[] lights;
	}
}
