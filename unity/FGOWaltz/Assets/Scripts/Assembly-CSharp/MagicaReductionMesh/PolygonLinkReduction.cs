using System.Collections.Generic;

namespace MagicaReductionMesh
{
	public class PolygonLinkReduction
	{
		public class Point
		{
			public MeshData.ShareVertex shareVertex;

			public Point nearPoint;

			public float nearDist;
		}

		protected MeshData meshData;

		private float reductionLength;

		private List<Point> pointList;

		private Dictionary<MeshData.ShareVertex, Point> pointDict;

		public int PointCount
		{
			get
			{
				return 0;
			}
		}

		public PolygonLinkReduction(float length)
		{
		}

		public void Create(MeshData meshData)
		{
		}

		public void Reduction()
		{
		}

		private void AddPoint(MeshData.ShareVertex sv)
		{
		}

		private Point GetPoint(MeshData.ShareVertex sv)
		{
			return null;
		}

		private void Remove(Point p)
		{
		}

		private void SearchNearPointAll()
		{
		}

		private void SearchNearPoint(Point p)
		{
		}

		private Point GetNearPointPair()
		{
			return null;
		}
	}
}
