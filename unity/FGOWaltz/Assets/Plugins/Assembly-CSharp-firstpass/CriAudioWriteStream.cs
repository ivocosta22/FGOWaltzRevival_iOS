using System;

public class CriAudioWriteStream
{
	private delegate uint InternalDelegate(IntPtr cbobj, IntPtr data, uint numSamples);

	public delegate uint Delegate(float[][] buffer, uint numSamples);

	private InternalDelegate internalDelegate;

	public IntPtr callbackFunction { get; private set; }

	public IntPtr callbackPointer { get; private set; }

	public CriAudioWriteStream(IntPtr callbackFunction, IntPtr callbackPointer)
	{
	}

	public CriAudioWriteStream(Delegate callback, int numChannels, int bufferSize = 256)
	{
	}
}
