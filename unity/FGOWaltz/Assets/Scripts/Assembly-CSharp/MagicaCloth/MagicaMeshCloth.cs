using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	public class MagicaMeshCloth : BaseCloth
	{
		private const int DATA_VERSION = 3;

		[SerializeField]
		public MagicaVirtualDeformer virtualDeformer;

		[SerializeField]
		public int virtualDeformerHash;

		[SerializeField]
		public int virtualDeformerVersion;

		public VirtualMeshDeformer Deformer
		{
			get
			{
				return null;
			}
		}

		public override int GetDataHash()
		{
			return 0;
		}

		protected override void Reset()
		{
		}

		protected override void OnValidate()
		{
		}

		protected override void OnInit()
		{
		}

		protected override void OnActive()
		{
		}

		protected override void OnInactive()
		{
		}

		protected override void OnDispose()
		{
		}

		protected override uint UserFlag(int index)
		{
			return 0u;
		}

		protected override Transform UserTransform(int index)
		{
			return null;
		}

		protected override float3 UserTransformLocalPosition(int vindex)
		{
			return default(float3);
		}

		protected override quaternion UserTransformLocalRotation(int vindex)
		{
			return default(quaternion);
		}

		public override int GetDeformerCount()
		{
			return 0;
		}

		public override BaseMeshDeformer GetDeformer(int index)
		{
			return null;
		}

		protected override MeshData GetMeshData()
		{
			return null;
		}

		protected override void WorkerInit()
		{
		}

		protected override void SetDeformerUseVertex(bool sw, BaseMeshDeformer deformer, int deformerIndex)
		{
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

		public bool IsValidPointSelect()
		{
			return false;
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

		public override List<int> GetSelectionList()
		{
			return null;
		}

		public override List<int> GetUseList()
		{
			return null;
		}

		public override List<ShareDataObject> GetAllShareDataObject()
		{
			return null;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			return null;
		}

		private void ResetParams()
		{
		}
	}
}
