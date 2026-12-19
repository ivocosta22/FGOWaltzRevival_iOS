using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class MeshData : ReductionMeshAccess
	{
		public class WeightData
		{
			public int boneIndex;

			public float boneWeight;
		}

		public class Vertex
		{
			public int meshIndex;

			public int vertexIndex;

			public Vector3 wpos;

			public Vector3 wnor;

			public Vector3 wtan;

			public float tanw;

			public Vector2 uv;

			public int parentIndex;

			public List<WeightData> boneWeightList;
		}

		public class MeshInfo
		{
			public int index;

			public Mesh mesh;

			public int vertexCount;

			public List<Vertex> vertexList;
		}

		public class ShareVertex
		{
			public int sindex;

			public Vector3 wpos;

			public Vector3 wnor;

			public Vector3 wtan;

			public float tanw;

			public Vector2 uv;

			public Matrix4x4 worldToLocalMatrix;

			public Matrix4x4 bindpose;

			public List<WeightData> boneWeightList;

			public List<Vertex> vertexList;

			public HashSet<ShareVertex> linkShareVertexSet;

			public HashSet<Triangle> linkTriangleSet;

			public void AddLink(ShareVertex mv)
			{
			}

			public void ReplaseLink(ShareVertex old, ShareVertex mv)
			{
			}

			public void RecalcCoordinate()
			{
			}

			public void CalcNormalTangentFromTriangle()
			{
			}

			public Vector3 CalcLocalPos(Vector3 pos)
			{
				return default(Vector3);
			}

			public Vector3 CalcLocalDir(Vector3 dir)
			{
				return default(Vector3);
			}

			public Matrix4x4 CalcWorldToLocalMatrix()
			{
				return default(Matrix4x4);
			}

			public void CalcBoneWeight(ReductionMesh.ReductionWeightMode weightMode, float weightPow)
			{
			}

			private void CalcBoneWeight_Average()
			{
			}

			private void AdjustWeight(List<WeightData> sumlist)
			{
			}

			private void CalcBoneWeight_Distance(float weightPow)
			{
			}

			public BoneWeight GetBoneWeight()
			{
				return default(BoneWeight);
			}
		}

		public class Triangle
		{
			public int tindex;

			public List<ShareVertex> shareVertexList;

			public Vector3 wnor;

			public Vector3 wtan;

			public bool flipLock;

			public void GetEdge(out uint edge0, out uint edge1, out uint edge2)
			{
				edge0 = default(uint);
				edge1 = default(uint);
				edge2 = default(uint);
			}

			public Vector3 CalcTriangleNormal()
			{
				return default(Vector3);
			}

			public void Flip()
			{
			}

			public Vector3 CalcTriangleTangent()
			{
				return default(Vector3);
			}

			public ShareVertex GetNonEdgeVertex(int edgev0, int edgev1)
			{
				return null;
			}
		}

		private class Line
		{
			public List<ShareVertex> shareVertexList;
		}

		public enum UvWrapMode
		{
			None = 0,
			Sphere = 1
		}

		public class Tetra
		{
			public List<ShareVertex> shareVertexList;

			public Vector3 circumCenter;

			public float circumRadius;

			public Vector3 tetraCenter;

			public float tetraSize;

			public Tetra()
			{
			}

			public Tetra(ShareVertex a, ShareVertex b, ShareVertex c, ShareVertex d)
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

			public bool ContainsPoint(ShareVertex p1)
			{
				return false;
			}

			public bool ContainsPoint(ShareVertex p1, ShareVertex p2, ShareVertex p3, ShareVertex p4)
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

		private class LinkInfo
		{
			public ShareVertex sv;

			public float length;

			public int count;
		}

		private class VertexLengthInfo
		{
			public ShareVertex sv;

			public float length;
		}

		public List<Vertex> originalVertexList;

		public List<MeshInfo> meshInfoList;

		public List<ShareVertex> shareVertexList;

		private Dictionary<ulong, Triangle> triangleDict;

		private Dictionary<uint, Line> lineDict;

		public List<Transform> boneList;

		private List<Tetra> tetraList;

		private float weightPow;

		private int maxWeightCount;

		private float sameSurfaceAngle;

		public int VertexCount
		{
			get
			{
				return 0;
			}
		}

		public int LineCount
		{
			get
			{
				return 0;
			}
		}

		public int TriangleCount
		{
			get
			{
				return 0;
			}
		}

		public int TetraCount
		{
			get
			{
				return 0;
			}
		}

		public int MeshCount
		{
			get
			{
				return 0;
			}
		}

		public float WeightPow
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int MaxWeightCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float SameSurfaceAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int AddMesh(bool isSkinning, Mesh mesh, List<Transform> bones, Matrix4x4[] bindPoseList, BoneWeight[] boneWeightList)
		{
			return 0;
		}

		public int AddMesh(Transform root, List<Vector3> posList, List<Vector3> norList = null, List<Vector4> tanList = null, List<Vector2> uvList = null)
		{
			return 0;
		}

		public void CombineVertex(ShareVertex sv0, ShareVertex sv1)
		{
		}

		public void UpdateMeshData(bool createTetra)
		{
		}

		private void CalcVertexIndex()
		{
		}

		private void CalcUV(UvWrapMode wrapMode)
		{
		}

		private void CreateTriangleAndLine()
		{
		}

		private void CalcShareVertexWeight()
		{
		}

		private void AdjustTriangleNormal()
		{
		}

		private bool CheckTwoTriangleOpen(Triangle tri1, Triangle tri2, uint edge)
		{
			return false;
		}

		private float CalcTwoTriangleAngle(Triangle tri1, Triangle tri2, uint edge)
		{
			return 0f;
		}

		private Dictionary<uint, List<ulong>> GetEdgeToTriangleDict()
		{
			return null;
		}

		private void CalcVertexNormalFromTriangle()
		{
		}

		private void CreateTetraMesh()
		{
		}

		private Bounds CalcBounding()
		{
			return default(Bounds);
		}

		public FinalData GetFinalData(Transform root)
		{
			return null;
		}

		private void CreateOriginalMeshInfo(FinalData final, Transform root, float weightLength)
		{
		}

		private void AddVertexToMeshIndexData(FinalData final, int sindex, int meshIndex, int meshVertexIndex)
		{
		}

		private List<ShareVertex> SearchNearPointList(Vector3 basePos, ShareVertex sv, float weightLength, int maxCount)
		{
			return null;
		}

		public void CalcMeshWorldPositionNormalTangent(bool isSkinning, Mesh mesh, List<Transform> bones, Matrix4x4[] bindPoseList, BoneWeight[] boneWeightList, out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector4> wtanList)
		{
			wposList = null;
			wnorList = null;
			wtanList = null;
		}
	}
}
