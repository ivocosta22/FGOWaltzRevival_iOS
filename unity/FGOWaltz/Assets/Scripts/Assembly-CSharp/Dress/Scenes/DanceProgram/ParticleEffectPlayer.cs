using System;
using Dress.Core.Sound;
using UniRx;
using UnityEngine;

namespace Dress.Scenes.DanceProgram
{
	public class ParticleEffectPlayer : MonoBehaviour
	{
		[SerializeField]
		private SeConstants sound;

		[SerializeField]
		private ParticleSystem particle;

		public SeConstants Sound
		{
			get
			{
				return SeConstants.NONE;
			}
			set
			{
			}
		}

		public IObservable<Unit> OnDestroyAsObservable()
		{
			return null;
		}

		public IObservable<Unit> OnDisableAsObservable()
		{
			return null;
		}

		public void Play()
		{
		}

		public void PlayWithScreenMask(GameObject screenMask)
		{
		}
	}
}
