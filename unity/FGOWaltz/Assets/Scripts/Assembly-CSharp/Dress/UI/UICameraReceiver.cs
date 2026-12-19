using UnityEngine;

namespace Dress.UI
{
	[DisallowMultipleComponent]
	public abstract class UICameraReceiver : MonoBehaviour
	{
		private Canvas canvas;

		protected Canvas Canvas
		{
			get
			{
				return null;
			}
		}

		protected virtual void Awake()
		{
		}
	}
}
