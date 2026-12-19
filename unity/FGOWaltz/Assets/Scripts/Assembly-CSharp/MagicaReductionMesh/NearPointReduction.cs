using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class NearPointReduction
	{
		public class Point
		{
			public MeshData.ShareVertex shareVertex;

			public Vector3 pos;

			public Vector3Int grid;

			public Point nearPoint;

			public float nearDist;
		}

		protected MeshData meshData;

		private List<Point> pointList;

		protected Dictionary<Vector3Int, List<Point>> gridMap;

		protected float gridSize;

		private float searchRadius;

		private Dictionary<Point, List<Point>> nearPointDict;

		public int PointCount
		{
			get
			{
				return 0;
			}
		}

		public NearPointReduction(float radius = 0.05f)
		{
		}

		public void Create(MeshData meshData)
		{
		}

		public void Reduction()
		{
		}

		private Point AddPoint(MeshData.ShareVertex sv, Vector3 pos)
		{
			return null;
		}

		private void AddGrid(Point p)
		{
		}

		private void RemoveGrid(Point p)
		{
		}

		private void Move(Point p, Vector3 newpos)
		{
		}

		private void Remove(Point p)
		{
		}

		protected Vector3Int GetGridPos(Vector3 pos)
		{
			return default(Vector3Int);
		}

		private void SearchNearPointAll()
		{
		}

		private void SearchNearPoint(Point p, float radius, Point ignorePoint)
		{
		}

		private Point GetNearPointPair()
		{
			return null;
		}
	}
}
