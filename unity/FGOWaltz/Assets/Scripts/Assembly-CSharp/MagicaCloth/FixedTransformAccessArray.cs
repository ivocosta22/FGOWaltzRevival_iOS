using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Jobs;

namespace MagicaCloth
{
	public class FixedTransformAccessArray : IDisposable
	{
		private TransformAccessArray transformArray;

		private int nativeLength;

		private Queue<int> emptyStack;

		private Dictionary<int, int> useIndexDict;

		private Dictionary<int, int> indexDict;

		private Dictionary<int, int> referenceDict;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int Length
		{
			get
			{
				return 0;
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		public Transform get_Item(int index)
		{
			return null;
		}

		public FixedTransformAccessArray(int desiredJobCount = -1)
		{
		}

		public FixedTransformAccessArray(int capacity, int desiredJobCount)
		{
		}

		public int Add(Transform element)
		{
			return 0;
		}

		public void Remove(int index)
		{
		}

		public bool Exist(int index)
		{
			return false;
		}

		public bool Exist(Transform element)
		{
			return false;
		}

		public int GetIndex(Transform element)
		{
			return 0;
		}

		public void Clear()
		{
		}

		public void Dispose()
		{
		}

		public TransformAccessArray GetTransformAccessArray()
		{
			return default(TransformAccessArray);
		}
	}
}
