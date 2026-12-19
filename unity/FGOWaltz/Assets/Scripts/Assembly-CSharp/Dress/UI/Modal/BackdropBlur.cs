using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Modal
{
	public class BackdropBlur : MonoBehaviour
	{
		private static readonly int Alpha;

		[SerializeField]
		private Image image;

		public float ImageAlpha
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static IEnumerator Capture(Action<Texture2D> setTexture)
		{
			return null;
		}

		public void SetTexture(Texture2D texture)
		{
		}
	}
}
