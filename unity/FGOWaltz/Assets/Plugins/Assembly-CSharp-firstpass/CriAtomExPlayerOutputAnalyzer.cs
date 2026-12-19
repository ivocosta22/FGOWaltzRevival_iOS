using System;
using System.Runtime.InteropServices;

[Obsolete]
public class CriAtomExPlayerOutputAnalyzer : CriAtomExOutputAnalyzer
{
	public enum Type
	{
		LevelMeter = 0,
		SpectrumAnalyzer = 1,
		PcmCapture = 2
	}

	[StructLayout((LayoutKind)0, Size = 8)]
	public new struct Config
	{
		public int num_spectrum_analyzer_bands;

		public int num_stored_output_data;

		public Config(int num_spectrum_analyzer_bands = 8, int num_stored_output_data = 4096)
		{
			this.num_spectrum_analyzer_bands = 0;
			this.num_stored_output_data = 0;
		}
	}

	public CriAtomExPlayerOutputAnalyzer(Type[] types, Config[] configs = null)
		: base(default(CriAtomExOutputAnalyzer.Config))
	{
	}
}
