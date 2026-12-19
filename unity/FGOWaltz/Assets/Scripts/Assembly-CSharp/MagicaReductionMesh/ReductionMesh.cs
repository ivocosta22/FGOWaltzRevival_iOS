using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class ReductionMesh
	{
		public enum ReductionWeightMode
		{
			Distance = 0,
			Average = 1
		}

		private MeshData meshData;

		private ReductionData reductionData;

		private DebugData debugData;

		public ReductionWeightMode WeightMode { get; set; }

		public MeshData MeshData
		{
			get
			{
				return null;
			}
		}

		public ReductionData ReductionData
		{
			get
			{
				return null;
			}
		}

		public DebugData DebugData
		{
			get
			{
				return null;
			}
		}

		public int AddMesh(bool isSkinning, Mesh mesh, List<Transform> bones, Matrix4x4[] bindPoseList, BoneWeight[] boneWeightList)
		{
			return 0;
		}

		public int AddMesh(Renderer ren)
		{
			return 0;
		}

		public int AddMesh(Transform root, List<Vector3> posList, List<Vector3> norList = null, List<Vector4> tanList = null, List<Vector2> uvList = null)
		{
			return 0;
		}

		public void Reduction(float zeroRadius, float radius, float polygonLength, bool createTetra)
		{
		}

		public FinalData GetFinalData(Transform root)
		{
			return null;
		}
	}
}
