using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	[Serializable]
	public class FinalData
	{
		[Serializable]
		public class MeshIndexData
		{
			public List<uint> meshIndexPackList;
		}

		[Serializable]
		public class MeshInfo
		{
			public int meshIndex;

			public Mesh mesh;

			public List<Vector3> vertices;

			public List<Vector3> normals;

			public List<Vector4> tangents;

			public List<BoneWeight> boneWeights;

			public List<int> parents;

			public int VertexCount
			{
				get
				{
					return 0;
				}
			}
		}

		public List<Vector3> vertices;

		public List<Vector3> normals;

		public List<Vector4> tangents;

		public List<Vector2> uvs;

		public List<BoneWeight> boneWeights;

		public List<Matrix4x4> bindPoses;

		public List<Transform> bones;

		public List<int> lines;

		public List<int> triangles;

		public List<int> tetras;

		public List<float> tetraSizes;

		public List<Matrix4x4> vertexBindPoses;

		public List<MeshIndexData> vertexToMeshIndexList;

		public List<int> vertexToTriangleCountList;

		public List<int> vertexToTriangleStartList;

		public List<int> vertexToTriangleIndexList;

		public List<MeshInfo> meshList;

		public bool IsValid
		{
			get
			{
				return false;
			}
		}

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

		public int BoneCount
		{
			get
			{
				return 0;
			}
		}

		public bool IsSkinning
		{
			get
			{
				return false;
			}
		}

		public int MeshCount
		{
			get
			{
				return 0;
			}
		}
	}
}
