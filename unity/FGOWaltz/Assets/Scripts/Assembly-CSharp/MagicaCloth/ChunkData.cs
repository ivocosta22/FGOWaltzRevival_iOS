using System.Runtime.InteropServices;

namespace MagicaCloth
{
	[StructLayout((LayoutKind)0, Size = 16)]
	public struct ChunkData
	{
		public int chunkNo;

		public int startIndex;

		public int dataLength;

		public int useLength;

		public void Clear()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
