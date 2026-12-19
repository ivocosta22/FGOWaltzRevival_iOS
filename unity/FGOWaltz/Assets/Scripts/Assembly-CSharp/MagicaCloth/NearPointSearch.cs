using System.Collections.Generic;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class NearPointSearch : GridHash
	{
		private float radius;

		private Dictionary<int, int> nearDict;

		private Dictionary<int, float> distDict;

		private HashSet<uint> lockPairSet;

		public void Create(float3[] positionList, float radius)
		{
		}

		public void SearchNearPointAll()
		{
		}

		public void SearchNearPoint(int id, float3 pos)
		{
		}

		public void SearchNearPoint(float3 pos, float r)
		{
		}

		public override void AddPoint(float3 pos, int id)
		{
		}

		public override void Remove(float3 pos, int id)
		{
		}

		public void AddLockPair(int id1, int id2)
		{
		}

		public bool GetNearPointPair(out int id1, out int id2)
		{
			id1 = default(int);
			id2 = default(int);
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
