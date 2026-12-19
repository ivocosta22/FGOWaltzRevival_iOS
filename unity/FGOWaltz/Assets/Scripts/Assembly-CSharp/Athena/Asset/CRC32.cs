using System.IO;

namespace Athena.Asset
{
	public static class CRC32
	{
		private const int TABLE_LENGTH = 256;

		private const int BUFF_SIZE = 8192;

		private static uint[] crcTable;

		private static byte[] fileBuff;

		private static bool tableInited;

		private static void BuildTable()
		{
		}

		public static uint Calc(byte[] buf)
		{
			return 0u;
		}

		public static uint CalcFile(string filePath)
		{
			return 0u;
		}

		public static uint CalcStream(Stream byteStream)
		{
			return 0u;
		}
	}
}
