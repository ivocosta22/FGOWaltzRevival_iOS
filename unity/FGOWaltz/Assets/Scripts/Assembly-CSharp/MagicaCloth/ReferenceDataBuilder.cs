using System;
using System.Collections.Generic;

namespace MagicaCloth
{
	public class ReferenceDataBuilder<T> where T : unmanaged
	{
		private int indexCount;

		private List<T> dataList;

		private List<List<int>> indexToDataIndexList;

		private List<List<int>> dataIndexToIndexList;

		public void Init(int indexCount)
		{
		}

		public void AddData(T data, params int[] indexes)
		{
		}

		public ValueTuple<List<ReferenceDataIndex>, List<T>> GetDirectReferenceData()
		{
			return default(ValueTuple<List<ReferenceDataIndex>, List<T>>);
		}

		public ValueTuple<List<ReferenceDataIndex>, List<int>, List<List<int>>> GetIndirectReferenceData()
		{
			return default(ValueTuple<List<ReferenceDataIndex>, List<int>, List<List<int>>>);
		}
	}
}
