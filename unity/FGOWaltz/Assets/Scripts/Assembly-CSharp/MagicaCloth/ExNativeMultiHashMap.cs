using System;
using System.Collections.Generic;
using Unity.Collections;

namespace MagicaCloth
{
	public class ExNativeMultiHashMap<TKey, TValue> where TKey : unmanaged, IEquatable<TKey> where TValue : unmanaged
	{
		private NativeMultiHashMap<TKey, TValue> nativeMultiHashMap;

		private int nativeLength;

		private Dictionary<TKey, int> useKeyDict;

		private int NativeCount
		{
			get
			{
				return 0;
			}
		}

		public bool IsCreated
		{
			get
			{
				return false;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public NativeMultiHashMap<TKey, TValue> Map
		{
			get
			{
				return default(NativeMultiHashMap<TKey, TValue>);
			}
		}

		public void Dispose()
		{
		}

		public void Add(TKey key, TValue value)
		{
		}

		public void Remove(TKey key, TValue value)
		{
		}

		public void Remove(Func<TKey, TValue, bool> func)
		{
		}

		public void Replace(Func<TKey, TValue, bool> func, Func<TValue, TValue> datafunc)
		{
		}

		public void Process(Action<TKey, TValue> act)
		{
		}

		public void Process(TKey key, Action<TValue> act)
		{
		}

		public bool Contains(TKey key, TValue value)
		{
			return false;
		}

		public bool Contains(TKey key)
		{
			return false;
		}

		public void Remove(TKey key)
		{
		}

		public void Clear()
		{
		}
	}
}
