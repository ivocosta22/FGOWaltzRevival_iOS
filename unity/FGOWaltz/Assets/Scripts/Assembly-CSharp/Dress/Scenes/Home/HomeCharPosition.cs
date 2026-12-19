using System.Runtime.InteropServices;
using UnityEngine;

namespace Dress.Scenes.Home
{
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct HomeCharPosition
	{
		public Vector3 pos;

		public float off_y;

		public Quaternion rot;
	}
}
