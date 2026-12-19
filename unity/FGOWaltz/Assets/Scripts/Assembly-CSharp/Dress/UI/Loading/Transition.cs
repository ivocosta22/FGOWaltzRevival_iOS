using System.Runtime.InteropServices;
using UnityEngine;

namespace Dress.UI.Loading
{
	[StructLayout((LayoutKind)0, Size = 40)]
	internal struct Transition
	{
		public enum Func
		{
			Linear = 0,
			QuadIn = 1,
			QuadOut = 2,
			CubeInOut = 3
		}

		public bool active;

		public bool reverse;

		public Func func;

		public float time;

		private float now;

		public float value;

		public Color color;

		public void Init(Color c)
		{
		}

		public void Reset()
		{
		}

		public bool Update(float addTime)
		{
			return false;
		}
	}
}
