using UnityEngine;

namespace Dress.Scenes.DanceProgram
{
	public class ParticleEffectScaler : MonoBehaviour
	{
		[SerializeField]
		private float particleResolutionX;

		[SerializeField]
		private float particleResolutionY;

		[SerializeField]
		private bool iPadExpand;

		private const float baseAspect = 0.5625f;

		private void Start()
		{
		}
	}
}
