using System.Runtime.InteropServices;

namespace Dress.Core.Sound
{
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct CriAtomCuePath
	{
		public readonly string name;

		public readonly string cueSheetFilePath;

		public readonly string cueSheet;

		public readonly string cueName;

		public CriAtomCuePath(string name)
		{
			this.name = null;
			cueSheetFilePath = null;
			cueSheet = null;
			cueName = null;
		}
	}
}
