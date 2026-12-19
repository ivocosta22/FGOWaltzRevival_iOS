using System;
using Dress.UI.Common;
using Dress.UI.Layer;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Modal
{
	public class ModalBackdropController : UILayerController
	{
		[SerializeField]
		private Button button;

		private ButtonSePlayer buttonSePlayer;

		private IObservable<Unit> onClickAsObservable;

		public ButtonSePlayer ButtonSe
		{
			get
			{
				return null;
			}
		}

		public IObservable<Unit> OnClickAsObservable()
		{
			return null;
		}

		protected override void Awake()
		{
		}

		public void ButtonActive(bool active)
		{
		}
	}
}
