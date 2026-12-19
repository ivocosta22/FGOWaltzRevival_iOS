using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Home
{
	public class InformationWindow : MonoBehaviour
	{
		[StructLayout((LayoutKind)0, Size = 16)]
		public struct Margins
		{
			public int left;

			public int top;

			public int right;

			public int bottom;
		}

		[SerializeField]
		private bool closed;

		[SerializeField]
		private RectTransform viewArea;

		[SerializeField]
		private Button closeButton;

		private WebViewObject webView;

		private void Start()
		{
		}

		public void LoadURL(string url)
		{
		}

		public void LoadLocal(string filename)
		{
		}

		public void LoadHTML(string html, string baseUrl)
		{
		}

		public static Margins GetMargin(RectTransform rt)
		{
			return default(Margins);
		}
	}
}
