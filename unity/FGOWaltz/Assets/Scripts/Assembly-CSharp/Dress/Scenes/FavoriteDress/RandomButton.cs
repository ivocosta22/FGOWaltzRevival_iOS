using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.FavoriteDress
{
	public class RandomButton : MonoBehaviour
	{
		[SerializeField]
		private Button button;

		[SerializeField]
		private GameObject onImage;

		[SerializeField]
		private GameObject offImage;

		private bool active;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void SetActive(bool value)
		{
		}

		public IObservable<Unit> OnClickAsObservable()
		{
			return null;
		}
	}
}
