using UniRx.Toolkit;
using UnityEngine;

namespace Dress.Pool
{
	public class EffectPool : ObjectPool<ParticleSystem>
	{
		private readonly GameObject prefab;

		private readonly Transform parentTransform;

		public EffectPool(Transform parentTransform, GameObject prefab)
		{
		}

		protected override ParticleSystem CreateInstance()
		{
			return null;
		}
	}
}
