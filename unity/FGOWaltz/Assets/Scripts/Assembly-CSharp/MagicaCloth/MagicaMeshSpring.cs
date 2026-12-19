using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class MagicaMeshSpring : BaseCloth
	{
		public enum Axis
		{
			X = 0,
			Y = 1,
			Z = 2,
			InverseX = 3,
			InverseY = 4,
			InverseZ = 5
		}

		private const int DATA_VERSION = 3;

		[SerializeField]
		private MagicaVirtualDeformer virtualDeformer;

		[SerializeField]
		private int virtualDeformerHash;

		[SerializeField]
		private int virtualDeformerVersion;

		[SerializeField]
		private Transform centerTransform;

		[SerializeField]
		private Axis directionAxis;

		[SerializeField]
		private SpringData springData;

		[SerializeField]
		private int springDataHash;

		[SerializeField]
		private int springDataVersion;

		public VirtualMeshDeformer Deformer
		{
			get
			{
				return null;
			}
		}

		public SpringData SpringData
		{
			get
			{
				return null;
			}
		}

		public int UseVertexCount
		{
			get
			{
				return 0;
			}
		}

		public Transform CenterTransform
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Axis DirectionAxis
		{
			get
			{
				return Axis.X;
			}
			set
			{
			}
		}

		public Vector3 CenterTransformDirection
		{
			get
			{
				return default(Vector3);
			}
		}

		public override int GetDataHash()
		{
			return 0;
		}

		public SpringData.DeformerData GetDeformerData()
		{
			return null;
		}

		protected override void Reset()
		{
		}

		protected override void OnValidate()
		{
		}

		protected override void ClothInit()
		{
		}

		protected override void ClothActive()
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

		public void VerifyDeformer()
		{
		}

		public override void ReplaceBone(Dictionary<Transform, Transform> boneReplaceDict)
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
