using System;
using System.Collections.Generic;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	[Serializable]
	public class RenderMeshDeformer : BaseMeshDeformer, IBoneReplace
	{
		public enum RecalculateMode
		{
			None = 0,
			UpdateNormalPerFrame = 1,
			UpdateNormalAndTangentPerFrame = 2
		}

		private const int DATA_VERSION = 2;

		[SerializeField]
		public RecalculateMode normalAndTangentUpdateMode;

		[SerializeField]
		public Mesh sharedMesh;

		[SerializeField]
		public int meshOptimize;

		public MeshFilter meshFilter;

		public SkinnedMeshRenderer skinMeshRenderer;

		public Transform[] originalBones;

		public Transform[] boneList;

		public Mesh mesh;

		public bool oldUse;

		public bool IsChangePosition { get; set; }

		public bool IsChangeNormalTangent { get; set; }

		public bool IsChangeBoneWeights { get; set; }

		public Mesh SharedMesh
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

		public void OnValidate()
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

		public override void Dispose()
		{
		}

		private void SetRecalculateNormalAndTangentMode()
		{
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

		public override void Finish(int bufferIndex)
		{
		}

		public void ReplaceBone(Dictionary<Transform, Transform> boneReplaceDict)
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
