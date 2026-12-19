using System.Runtime.InteropServices;

namespace CriTimeline.Atom
{
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct CriAtomClipPlayConfig
	{
		public readonly string cueSheetName;

		public readonly string cueName;

		public readonly long startTimeMs;

		public readonly double speedRate;

		public CriAtomClipPlayConfig(string cueSheetName, string cueName, long startTimeMs, double speedRate)
		{
			this.cueSheetName = null;
			this.cueName = null;
			this.startTimeMs = 0L;
			this.speedRate = 0.0;
		}
	}
}
