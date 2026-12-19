using System;
using System.Runtime.InteropServices;

public class CriStructMemory<Type> : IDisposable
{
	private GCHandle gch;

	public byte[] bytes { get; private set; }

	public IntPtr ptr
	{
		get
		{
			return (IntPtr)0;
		}
	}

	public CriStructMemory()
	{
	}

	public CriStructMemory(int num)
	{
	}

	public void Dispose()
	{
	}
}
