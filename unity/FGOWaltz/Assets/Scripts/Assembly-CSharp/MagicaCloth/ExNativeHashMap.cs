using System;
using System.Collections.Generic;
using Unity.Collections;

namespace MagicaCloth
{
	public class ExNativeHashMap<TKey, TValue> where TKey : unmanaged, IEquatable<TKey> where TValue : unmanaged
	{
		private NativeHashMap<TKey, TValue> nativeHashMap;

		private int nativeLength;

		private HashSet<TKey> useKeySet;

		private int NativeCount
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

		public NativeHashMap<TKey, TValue> Map
		{
			get
			{
				return default(NativeHashMap<TKey, TValue>);
			}
		}

		public HashSet<TKey> UseKeySet
		{
			get
			{
				return null;
			}
		}

		public void Dispose()
		{
		}

		public void Add(TKey key, TValue value)
		{
		}

		public TValue Get(TKey key)
		{
			return default(TValue);
		}

		public void Remove(Func<TKey, TValue, bool> func)
		{
		}

		public void Replace(Func<TKey, TValue, bool> func, Func<TValue, TValue> datafunc)
		{
		}

		public void Remove(TKey key)
		{
		}

		public void Clear()
		{
		}
	}
}
