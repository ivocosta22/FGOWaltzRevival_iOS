using System;
using Dress.Scenes.Dance.Model;
using TMPro;
using UnityEngine;

namespace Dress.Scenes.Dance.UI
{
	public class DPIconComponent : MonoBehaviour
	{
		[Serializable]
		public class RatingSet
		{
			public MissionPoint.RatingType Rating;

			public string name;
		}

		[SerializeField]
		private TextMeshProUGUI rewardText;

		[SerializeField]
		private TextMeshProUGUI ratingText;

		[SerializeField]
		private RatingSet[] ratingNames;

		public void Initialize(int point, MissionPoint.RatingType rating)
		{
		}

		private string GetRationgText(MissionPoint.RatingType rating)
		{
			return null;
		}
	}
}
