using System;
using System.Collections.Generic;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	[Serializable]
	public class VirtualMeshDeformer : BaseMeshDeformer, IBoneReplace
	{
		private const int DATA_VERSION = 1;

		[SerializeField]
		public List<MagicaRenderDeformer> renderDeformerList;

		[SerializeField]
		public List<int> renderDeformerHashList;

		[SerializeField]
		public int renderDeformerVersion;

		[SerializeField]
		public float mergeVertexDistance;

		[SerializeField]
		public float mergeTriangleDistance;

		[SerializeField]
		public float sameSurfaceAngle;

		[SerializeField]
		public bool useSkinning;

		[SerializeField]
		public int maxWeightCount;

		[SerializeField]
		public float weightPow;

		[SerializeField]
		public List<Transform> boneList;

		public List<int> sharedChildMeshIndexList;

		public float MergeVertexDistance
		{
			get
			{
				return 0f;
			}
		}

		public float MergeTriangleDistance
		{
			get
			{
				return 0f;
			}
		}

		public float SameSurfaceAngle
		{
			get
			{
				return 0f;
			}
		}

		public int MaxWeightCount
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
		}

		public int RenderDeformerCount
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

		protected override void OnInit()
		{
		}

		public override void Dispose()
		{
		}

		protected override void OnActive()
		{
		}

		protected override void OnInactive()
		{
		}

		public override void Finish(int bufferIndex)
		{
		}

		public void ReplaceBone(Dictionary<Transform, Transform> boneReplaceDict)
		{
		}

		public BaseMeshDeformer GetDeformer()
		{
			return null;
		}

		public MagicaRenderDeformer GetRenderDeformer(int index)
		{
			return null;
		}

		public int GetRenderMeshDeformerIndex(RenderMeshDeformer deformer)
		{
			return 0;
		}

		public List<MeshData> GetRenderDeformerMeshList()
		{
			return null;
		}

		public override bool IsMeshUse()
		{
			return false;
		}

		public override bool IsActiveMesh()
		{
			return false;
		}

		public override void AddUseMesh(object parent)
		{
		}

		public override void RemoveUseMesh(object parent)
		{
		}

		public override bool AddUseVertex(int vindex, bool fix)
		{
			return false;
		}

		public override bool RemoveUseVertex(int vindex, bool fix)
		{
			return false;
		}

		public override void ResetFuturePrediction()
		{
		}

		public override int GetEditorPositionNormalTangent(out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList)
		{
			wposList = null;
			wnorList = null;
			wtanList = null;
			return 0;
		}

		public override List<int> GetEditorTriangleList()
		{
			return null;
		}

		public override List<int> GetEditorLineList()
		{
			return null;
		}

		public override int GetVersion()
		{
			return 0;
		}

		public override void CreateVerifyData()
		{
		}

		public override Define.Error VerifyData()
		{
			return Define.Error.None;
		}

		public override string GetInformation()
		{
			return null;
		}
	}
}
