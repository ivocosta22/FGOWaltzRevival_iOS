using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Dress.Scenes.Home
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct MeetParts
	{
		public string name;

		public Vector3 pos;

		public Vector3 rot;
	}
}
