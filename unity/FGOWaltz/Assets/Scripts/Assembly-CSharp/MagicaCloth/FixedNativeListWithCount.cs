using System;
using System.Collections.Generic;
using Unity.Collections;

namespace MagicaCloth
{
	public class FixedNativeListWithCount<T> : IDisposable where T : unmanaged
	{
		private NativeList<T> nativeList;

		private int nativeLength;

		private Queue<int> emptyStack;

		private HashSet<int> useIndexSet;

		private Dictionary<T, int> indexDict;

		private Dictionary<T, int> countDict;

		private T emptyElement;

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

		public FixedNativeListWithCount()
		{
		}

		public FixedNativeListWithCount(int capacity)
		{
		}

		public void Dispose()
		{
		}

		public void SetEmptyElement(T empty)
		{
		}

		public int Add(T element)
		{
			return 0;
		}

		public void Remove(T element)
		{
		}

		public bool Exist(T element)
		{
			return false;
		}

		public int GetUseCount(T element)
		{
			return 0;
		}

		public void Clear()
		{
		}

		public T[] ToArray()
		{
			return null;
		}

		public NativeArray<T> ToJobArray()
		{
			return default(NativeArray<T>);
		}
	}
}
