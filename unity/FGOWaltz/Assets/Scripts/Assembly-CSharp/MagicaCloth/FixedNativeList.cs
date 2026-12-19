using System;
using System.Collections.Generic;
using Unity.Collections;

namespace MagicaCloth
{
	public class FixedNativeList<T> : IDisposable where T : unmanaged
	{
		private NativeArray<T> nativeArray0;

		private NativeArray<T> nativeArray1;

		private int nativeLength;

		private Queue<int> emptyStack;

		private HashSet<int> useIndexSet;

		private int useLength;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		public T get_Item(int index)
		{
			return default(T);
		}

		public void set_Item(int index, T value)
		{
		}

		public void Dispose()
		{
		}

		public int Add(T element)
		{
			return 0;
		}

		public void Remove(int index)
		{
		}

		public bool Exists(int index)
		{
			return false;
		}

		public void Clear()
		{
		}

		public NativeArray<T> ToJobArray()
		{
			return default(NativeArray<T>);
		}

		public NativeArray<T> ToJobArray(int bufferIndex)
		{
			return default(NativeArray<T>);
		}

		public void SyncBuffer()
		{
		}
	}
}
