using System.Collections.Generic;

namespace Dress.Core.Data
{
	public class MasterDataCache<KT, VT>
	{
		private readonly SortedDictionary<KT, VT> cache;

		public VT[] Values { get; private set; }

		public KT[] Keys { get; private set; }

		public VT Get(KT key)
		{
			return default(VT);
		}

		public void AddCache(KT key, VT value)
		{
		}

		public void ResetCacheAll()
		{
		}
	}
}
