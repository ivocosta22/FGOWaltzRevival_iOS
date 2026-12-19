using System;
using Dress.Pool;
using UniRx;
using UnityEngine;

namespace Dress.UI.Common
{
	public class GestureEffect : MonoBehaviour
	{
		[SerializeField]
		private GameObject touchEffectPrefab;

		[SerializeField]
		private float cameraDistance;

		private static GestureEffect instance;

		private bool active;

		private Camera effectCamera;

		private ParticleSystem lastedInstance;

		private readonly CompositeDisposable poolDispose;

		public static GestureEffect Instance
		{
			get
			{
				return null;
			}
		}

		private bool TapDown
		{
			get
			{
				return false;
			}
		}

		private bool Tap
		{
			get
			{
				return false;
			}
		}

		private bool TapUp
		{
			get
			{
				return false;
			}
		}

		private Vector3 InputPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public void SetActive(bool value)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private ValueTuple<ParticleSystem, EffectPool> MakeEffectInstance(Vector3 inputPos, EffectPool pool)
		{
			return default(ValueTuple<ParticleSystem, EffectPool>);
		}

		private void DragEffectBind(ValueTuple<ParticleSystem, EffectPool> instance)
		{
		}
	}
}
