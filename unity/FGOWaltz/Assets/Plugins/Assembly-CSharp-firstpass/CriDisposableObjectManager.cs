using System;
using System.Collections.Generic;

public static class CriDisposableObjectManager
{
	public enum ModuleType
	{
		Atom = 0,
		AtomMic = 1,
		Fs = 2,
		FsWeb = 3,
		Mana = 4,
		Lips = 5
	}

	public struct ObjectRef
	{
		public Guid guid;

		public ModuleType type;

		public WeakReference weakRef;

		public ObjectRef(Guid _guid, WeakReference _weakRef, ModuleType _type)
		{
			guid = default(Guid);
			type = ModuleType.Atom;
			weakRef = null;
		}
	}

	private static List<ObjectRef> refList;

	private static int SearchForDisposable(CriDisposable disposable)
	{
		return 0;
	}

	public static void Register(CriDisposable disposable, ModuleType type)
	{
	}

	public static bool Unregister(CriDisposable disposable)
	{
		return false;
	}

	public static bool IsDisposed(CriDisposable disposable)
	{
		return false;
	}

	public static void CallOnModuleFinalization(ModuleType type)
	{
	}

	private static int GetNextWithType(ModuleType type)
	{
		return 0;
	}

	public static void DisposeAll(ModuleType type)
	{
	}
}
