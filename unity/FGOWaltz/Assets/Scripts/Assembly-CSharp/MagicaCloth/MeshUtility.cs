using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public static class MeshUtility
	{
		private class TetraVertex
		{
			public int index;

			public Vector3 pos;

			public TetraVertex()
			{
			}

			public TetraVertex(Vector3 pos, int index)
			{
			}
		}

		private class Tetra
		{
			public List<TetraVertex> vertexList;

			public Vector3 circumCenter;

			public float circumRadius;

			public Vector3 tetraCenter;

			public float tetraSize;

			public Tetra()
			{
			}

			public Tetra(TetraVertex a, TetraVertex b, TetraVertex c, TetraVertex d)
			{
			}

			public ulong GetTetraHash()
			{
				return 0uL;
			}

			public void CalcCircumcircle()
			{
			}

			public bool IntersectCircumcircle(Vector3 pos)
			{
				return false;
			}

			public bool CheckSame(Tetra tri)
			{
				return false;
			}

			public bool ContainsPoint(TetraVertex p1)
			{
				return false;
			}

			public bool ContainsPoint(TetraVertex p1, TetraVertex p2, TetraVertex p3, TetraVertex p4)
			{
				return false;
			}

			public void CalcSize()
			{
			}

			public bool Verification()
			{
				return false;
			}
		}

		public static GameObject ReplaceSkinnedMeshRendererToMeshRenderer(SkinnedMeshRenderer sren, bool replaceSkinnedMeshRenderer)
		{
			return null;
		}

		public static bool CalcMeshWorldPositionNormalTangent(MeshData meshData, List<Transform> boneList, out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList)
		{
			wposList = null;
			wnorList = null;
			wtanList = null;
			return false;
		}

		public static bool CalcMeshWorldPositionNormalTangent(Renderer ren, Mesh mesh, out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList)
		{
			wposList = null;
			wnorList = null;
			wtanList = null;
			return false;
		}

		public static bool CalcMeshLocalNormalTangent(List<int> selectList, Vector3[] vlist, Vector2[] uvlist, int[] triangles, out List<Vector3> lnorList, out List<Vector3> ltanList)
		{
			lnorList = null;
			ltanList = null;
			return false;
		}

		public static List<HashSet<int>> GetTriangleToVertexLinkList(int vcnt, List<int> lineList, List<int> triangleList)
		{
			return null;
		}

		public static Dictionary<uint, List<int>> GetTriangleEdgePair(List<int> triangleList)
		{
			return null;
		}

		private static void AddTriangleEdge(int v0, int v1, int tindex, Dictionary<uint, List<int>> triangleEdgeDict)
		{
		}

		public static List<ulong> GetTrianglePackList(List<int> triangleList)
		{
			return null;
		}

		public static void CalcTetraMesh(List<Vector3> posList, out int tetraCount, out List<int> tetraIndexList, out List<float> tetraSizeList)
		{
			tetraCount = default(int);
			tetraIndexList = null;
			tetraSizeList = null;
		}

		public static Transform GetReplaceBone(Transform now, Dictionary<Transform, Transform> boneReplaceDict)
		{
			return null;
		}
	}
}
