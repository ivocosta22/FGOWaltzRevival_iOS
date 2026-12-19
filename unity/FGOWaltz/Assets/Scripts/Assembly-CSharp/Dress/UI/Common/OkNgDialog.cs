using System;
using Dress.Core.Sound;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Common
{
	public class OkNgDialog : MonoBehaviour
	{
		[SerializeField]
		public TMP_Text description;

		[SerializeField]
		public Button okButton;

		[SerializeField]
		public Button ngButton;

		[SerializeField]
		public Button bg;

		private ButtonSePlayer bsp1;

		private ButtonSePlayer bsp2;

		private void Awake()
		{
		}

		public void show(string text)
		{
		}

		public void hide()
		{
		}

		public IObservable<Unit> OnOkClickAsObserval()
		{
			return null;
		}

		public IObservable<Unit> OnNgClickAsObserval()
		{
			return null;
		}

		public void SetOkButtonSe(SeConstants se)
		{
		}
	}
}
