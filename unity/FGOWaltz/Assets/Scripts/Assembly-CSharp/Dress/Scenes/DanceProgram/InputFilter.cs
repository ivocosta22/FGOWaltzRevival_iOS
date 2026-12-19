using System;
using UnityEngine;

namespace Dress.Scenes.DanceProgram
{
	public class InputFilter : IDisposable
	{
		private static int refCount;

		private static GameObject screenMask;

		public static bool isOn
		{
			get
			{
				return false;
			}
		}

		public InputFilter(GameObject mask = null)
		{
		}

		public void Dispose()
		{
		}
	}
}
