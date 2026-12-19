using System;
using System.Collections.Generic;
using Dress.Core.Data;
using UniRx.Async;
using UniRx.Triggers;
using UnityEngine;

namespace Dress.Scenes.DanceProgram
{
	public class SetListTable : MonoBehaviour
	{
		[SerializeField]
		private GameObject bannerPrefab;

		[SerializeField]
		private RectTransform scrollArea;

		[SerializeField]
		private RectTransform contents;

		[SerializeField]
		private RectTransform maxArea;

		[SerializeField]
		private Material grayScaleMaterial;

		private List<GameObject> banners;

		private List<ParticleEffectPlayer> effects;

		private ObservableRectTransformTrigger trigger;

		public List<GameObject> Banners
		{
			get
			{
				return null;
			}
		}

		public float offset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void Initialize(DanceProgramSetting setting, Action<SetListId> onNext, Func<int, UniTask> onClickBanner)
		{
		}

		public void PlayEffect(GameObject screenMask)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
