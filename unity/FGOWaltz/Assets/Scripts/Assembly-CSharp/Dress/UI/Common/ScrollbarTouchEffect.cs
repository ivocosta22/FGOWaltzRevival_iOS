using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Common
{
	public class ScrollbarTouchEffect : MonoBehaviour
	{
		[SerializeField]
		private float handlerVerticalMagnification;

		[SerializeField]
		private float handlerHorizontalMagnification;

		private Scrollbar scrollbar;

		private Vector2 HandleMaginification
		{
			get
			{
				return default(Vector2);
			}
		}

		public void Start()
		{
		}
	}
}
