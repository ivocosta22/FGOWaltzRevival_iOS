using System;
using System.Runtime.InteropServices;

namespace Dress.Core.Data
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 8)]
	public struct CustomizeFactorData
	{
		public int UnlockDp;

		public int PlayReward;
	}
}
