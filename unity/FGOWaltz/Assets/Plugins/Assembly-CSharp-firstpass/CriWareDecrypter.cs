using System;
using System.Runtime.InteropServices;

public static class CriWareDecrypter
{
	public delegate ulong CallbackFromNativeDelegate(IntPtr ptr1);

	private static ulong temporalStorage;

	public static bool Initialize(CriWareDecrypterConfig config)
	{
		return false;
	}

	public static bool Initialize(string key, string authenticationFile, bool enableAtomDecryption, bool enableManaDecryption)
	{
		return false;
	}

	private static ulong CallbackFromNative(IntPtr ptr1)
	{
		return 0uL;
	}

	[PreserveSig]
	public static extern int CRIWARE3A537A62(bool enable_atom_decryption, bool enable_mana_decryption, CallbackFromNativeDelegate func, IntPtr obj);
}
