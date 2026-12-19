using System;
using System.Collections.Generic;
using Dress.Core.Data;
using UniRx.Async;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class QuestBannerTable : MonoBehaviour
	{
		[SerializeField]
		private Image title;

		[SerializeField]
		private RectTransform scrollArea;

		[SerializeField]
		private RectTransform contents;

		[SerializeField]
		private RectTransform maxArea;

		[SerializeField]
		private DanceProgramSetting setting;

		private List<GameObject> banners;

		private ObservableRectTransformTrigger trigger;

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

		public void Initialize(SetListId setlist, Func<int, UniTask> onClickBanner)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
