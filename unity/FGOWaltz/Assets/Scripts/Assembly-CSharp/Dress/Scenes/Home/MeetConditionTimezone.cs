using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Dress.Scenes.Home
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 8)]
	public struct MeetConditionTimezone
	{
		[SerializeField]
		public bool[] zone;
	}
}
