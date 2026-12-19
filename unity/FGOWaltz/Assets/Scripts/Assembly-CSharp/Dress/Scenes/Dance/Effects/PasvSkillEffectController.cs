using System;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Utility;

namespace Dress.Scenes.Dance.Effects
{
	public class PasvSkillEffectController : MonoBehaviour
	{
		[Serializable]
		private class FollowSet
		{
			public FollowTarget Follow;

			public ParticleSystem Particle;

			public string TargetName;
		}

		[SerializeField]
		private ParticleSystem[] particles;

		[SerializeField]
		private TrailRenderer[] trails;

		[SerializeField]
		private Light[] lights;

		[SerializeField]
		private Renderer[] destroyAlphaChangeTargetRenderers;

		[SerializeField]
		private FollowSet[] followTargets;

		[SerializeField]
		private float destroyTime;

		private List<PasvSkillEffectBase> effects;

		private List<PasvSkillEffectBase> trailEffects;

		private List<Material> materials;

		private List<float> defLightRanges;

		private float timer;

		private bool show;

		private bool pause;

		private string attacheTargetName;

		private Transform targetTrans;

		public float DestroyTime
		{
			get
			{
				return 0f;
			}
		}

		public string GetAttacheTargetName()
		{
			return null;
		}

		private void ArrayForEach<T>(T[] parts, Action<T> func)
		{
		}

		public void Initialize(string attacheTargetName)
		{
		}

		public void ChangeTargetTrans(Transform targetTrans)
		{
		}

		public void Terminate()
		{
		}

		public void Show()
		{
		}

		private void UpdateMaterialsAlpha(float alpha)
		{
		}

		private void FollowSetActive(bool value)
		{
		}

		private void FollowPause(bool isPause)
		{
		}

		private void UpdateLightsRange(float per)
		{
		}

		public void Hide()
		{
		}

		private void Stop()
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public void LateUpdate()
		{
		}

		public void SetFollowTarget(List<Transform> loses)
		{
		}

		public List<string> GetFollowTargetNames()
		{
			return null;
		}
	}
}
