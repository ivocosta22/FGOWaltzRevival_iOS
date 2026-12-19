using System;
using System.Runtime.InteropServices;

namespace MagicaCloth
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 8)]
	public struct ReferenceDataIndex
	{
		public int startIndex;

		public int count;
	}
}
