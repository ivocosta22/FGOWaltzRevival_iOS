using UnityEngine;

namespace Dress.UI
{
	public class AndroidEscape : MonoBehaviour
	{
		private class PositiveButtonListner : AndroidJavaProxy
		{
			private AndroidEscape _parent;

			public PositiveButtonListner(AndroidEscape d)
				: base((string)null)
			{
			}

			public void onClick(AndroidJavaObject obj, int value)
			{
			}
		}

		private class NegativeButtonListner : AndroidJavaProxy
		{
			private AndroidEscape _parent;

			public NegativeButtonListner(AndroidEscape d)
				: base((string)null)
			{
			}

			public void onClick(AndroidJavaObject obj, int value)
			{
			}
		}

		private static AndroidEscape instance;

		public static AndroidEscape Instance
		{
			get
			{
				return null;
			}
		}

		public bool IsExistAlert { get; set; }

		public static void Enable(bool enable)
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
