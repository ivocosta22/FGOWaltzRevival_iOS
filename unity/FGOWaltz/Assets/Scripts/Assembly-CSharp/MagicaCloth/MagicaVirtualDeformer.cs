using System.Collections.Generic;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	public class MagicaVirtualDeformer : CoreComponent
	{
		private const int DATA_VERSION = 1;

		[SerializeField]
		public VirtualMeshDeformer deformer;

		[SerializeField]
		public int deformerHash;

		[SerializeField]
		public int deformerVersion;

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

		private void OnValidate()
		{
		}

		protected override void OnInit()
		{
		}

		protected override void OnDispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnActive()
		{
		}

		protected override void OnInactive()
		{
		}

		private void LinkRenderDeformerStatus(bool sw)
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
	}
}
