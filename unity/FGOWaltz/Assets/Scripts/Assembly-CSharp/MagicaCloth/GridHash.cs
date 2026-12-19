using System.Collections.Generic;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class GridHash
	{
		public class Point
		{
			public int id;

			public float3 pos;
		}

		protected Dictionary<uint, List<Point>> gridMap;

		protected float gridSize;

		public virtual void Create(float gridSize = 0.1f)
		{
		}

		public virtual void AddPoint(float3 pos, int id)
		{
		}

		public virtual void Remove(float3 pos, int id)
		{
		}

		public void Clear()
		{
		}

		public static int3 GetGridPos(float3 pos, float gridSize)
		{
			return default(int3);
		}

		public static uint GetGridHash(int3 pos)
		{
			return 0u;
		}

		public static uint GetGridHash(float3 pos, float gridSize)
		{
			return 0u;
		}
	}
}
