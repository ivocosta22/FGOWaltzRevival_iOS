using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[Serializable]
	public class ClothData : ShareDataObject
	{
		private class RestoreDistanceWork
		{
			public uint vertexPair;

			public float dist;
		}

		private class VertexInfo
		{
			public int vertexIndex;

			public int parentVertexIndex;

			public List<int> childVertexList;

			public VertexInfo parentInfo;

			public List<VertexInfo> childInfoList;
		}

		private const int DATA_VERSION = 4;

		public const uint VertexFlag_End = 65536u;

		public List<int> useVertexList;

		public List<int> selectionData;

		public uint maxLevel;

		public List<uint> vertexFlagLevelList;

		public List<float> vertexDepthList;

		public List<int> rootList;

		public List<int> parentList;

		public Vector3 directionalDampingUpDir;

		public RestoreDistanceConstraint.RestoreDistanceData[] structDistanceDataList;

		public ReferenceDataIndex[] structDistanceReferenceList;

		public RestoreDistanceConstraint.RestoreDistanceData[] bendDistanceDataList;

		public ReferenceDataIndex[] bendDistanceReferenceList;

		public RestoreDistanceConstraint.RestoreDistanceData[] nearDistanceDataList;

		public ReferenceDataIndex[] nearDistanceReferenceList;

		public ClampDistanceConstraint.ClampDistanceData[] rootDistanceDataList;

		public ReferenceDataIndex[] rootDistanceReferenceList;

		public RestoreRotationConstraint.RotationData[] restoreRotationDataList;

		public ReferenceDataIndex[] restoreRotationReferenceList;

		public ClampRotationConstraint.ClampRotationData[] clampRotationDataList;

		public ClampRotationConstraint.ClampRotationRootInfo[] clampRotationRootInfoList;

		public AdjustRotationWorker.AdjustRotationData[] adjustRotationDataList;

		public TriangleBendConstraint.TriangleBendData[] triangleBendDataList;

		public ReferenceDataIndex[] triangleBendReferenceList;

		public int triangleBendWriteBufferCount;

		public VolumeConstraint.VolumeData[] volumeDataList;

		public ReferenceDataIndex[] volumeReferenceList;

		public int volumeWriteBufferCount;

		public LineWorker.LineRotationData[] lineRotationDataList;

		public LineWorker.LineRotationRootInfo[] lineRotationRootInfoList;

		public EdgeCollisionConstraint.EdgeCollisionData[] edgeCollisionDataList;

		public ReferenceDataIndex[] edgeCollisionReferenceList;

		public int edgeCollisionWriteBufferCount;

		public int VertexUseCount
		{
			get
			{
				return 0;
			}
		}

		public int StructDistanceConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int BendDistanceConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int NearDistanceConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int ClampDistanceConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int RestoreRotationConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int ClampRotationConstraintDataCount
		{
			get
			{
				return 0;
			}
		}

		public int ClampRotationConstraintRootCount
		{
			get
			{
				return 0;
			}
		}

		public int AdjustRotationConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int TriangleBendConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int EdgeCollisionConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int VolumeConstraintCount
		{
			get
			{
				return 0;
			}
		}

		public int LineRotationWorkerCount
		{
			get
			{
				return 0;
			}
		}

		public override int GetDataHash()
		{
			return 0;
		}

		public bool IsInvalidVertex(int vindex)
		{
			return false;
		}

		public bool IsFixedVertex(int vindex)
		{
			return false;
		}

		public bool IsMoveVertex(int vindex)
		{
			return false;
		}

		public bool IsExtendVertex(int vindex)
		{
			return false;
		}

		public bool IsLastLevel(int vindex)
		{
			return false;
		}

		public bool IsFlag(int vindex, uint flag)
		{
			return false;
		}

		public void SetFlag(int vindex, uint flag)
		{
		}

		public int GetLevel(int vindex)
		{
			return 0;
		}

		public override int GetVersion()
		{
			return 0;
		}

		public override Define.Error VerifyData()
		{
			return Define.Error.None;
		}

		public void CreateData(PhysicsTeam team, ClothParams clothParams, PhysicsTeamData teamData, MeshData meshData, IEditorMesh editMesh, List<int> selData, Action<List<int>, List<int>, List<Vector3>, List<Vector3>, List<Vector3>, List<int>, List<int>> extensionAction = null)
		{
		}

		private void CreateVertexData(int vertexCount, List<int> lineList, List<int> triangleList)
		{
		}

		private void CreateConstraintData(PhysicsTeam team, ClothParams clothParams, PhysicsTeamData teamData, int vertexCount, List<Vector3> wposList, List<Vector3> wnorList, List<Vector3> wtanList, List<int> lineList, List<int> triangleList)
		{
		}

		private List<int> SortTetra(int v0, int v1, int v2, int v3, List<float> meshVertexDepthList)
		{
			return null;
		}

		private List<int> CheckTetraDirection(int v0, int v1, int v2, int v3, HashSet<ulong> trianglePackSet, List<float> meshVertexDepthList)
		{
			return null;
		}

		private bool CalcTriangleBendRestAngle(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, out float restAngle)
		{
			restAngle = default(float);
			return false;
		}

		private int RestTriangleVertex(int tindex, int v0, int v1, List<int> triangleList)
		{
			return 0;
		}

		private List<float> GetMeshVertexDepthList(int vertexCount, List<float> depthList)
		{
			return null;
		}

		private List<int> GetUseParentVertexList(int vertexCount, List<HashSet<int>> vlink, List<Vector3> wposList, List<float> depthList)
		{
			return null;
		}

		private List<int> GetUseRootVertexList(List<int> parentVertexList)
		{
			return null;
		}

		private List<VertexInfo> GetUseVertexInfoList(List<int> parentVertexList)
		{
			return null;
		}

		private List<List<int>> GetUseRootLineList(List<int> parentVertexList)
		{
			return null;
		}
	}
}
