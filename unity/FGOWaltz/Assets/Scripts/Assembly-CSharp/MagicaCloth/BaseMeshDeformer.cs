using System;
using System.Collections.Generic;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	[Serializable]
	public abstract class BaseMeshDeformer : IEditorMesh, IDataVerify, IDataHash
	{
		[SerializeField]
		public MeshData meshData;

		[SerializeField]
		public GameObject targetObject;

		[SerializeField]
		public int dataHash;

		[SerializeField]
		public int dataVersion;

		public RuntimeStatus status;

		public MonoBehaviour parent;

		public MonoBehaviour Parent
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual MeshData MeshData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public GameObject TargetObject
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public RuntimeStatus Status
		{
			get
			{
				return null;
			}
		}

		public int MeshIndex { get; protected set; }

		public int VertexCount { get; protected set; }

		public int SkinningVertexCount { get; protected set; }

		public int TriangleCount { get; protected set; }

		public bool IsSkinning
		{
			get
			{
				return false;
			}
		}

		public int BoneCount
		{
			get
			{
				return 0;
			}
		}

		public int SaveDataHash
		{
			get
			{
				return 0;
			}
		}

		public int SaveDataVersion
		{
			get
			{
				return 0;
			}
		}

		public virtual void Init()
		{
		}

		protected virtual void OnInit()
		{
		}

		public virtual void Dispose()
		{
		}

		public virtual void OnEnable()
		{
		}

		public virtual void OnDisable()
		{
		}

		public virtual void Update()
		{
		}

		public abstract void Finish(int bufferIndex);

		protected void OnUpdateStatus()
		{
		}

		protected virtual void OnActive()
		{
		}

		protected virtual void OnInactive()
		{
		}

		public virtual bool IsMeshUse()
		{
			return false;
		}

		public virtual bool IsActiveMesh()
		{
			return false;
		}

		public virtual void AddUseMesh(object parent)
		{
		}

		public virtual void RemoveUseMesh(object parent)
		{
		}

		public virtual bool AddUseVertex(int vindex, bool fix)
		{
			return false;
		}

		public virtual bool RemoveUseVertex(int vindex, bool fix)
		{
			return false;
		}

		public virtual void ResetFuturePrediction()
		{
		}

		public virtual int GetDataHash()
		{
			return 0;
		}

		public abstract int GetVersion();

		public virtual Define.Error VerifyData()
		{
			return Define.Error.None;
		}

		public virtual void CreateVerifyData()
		{
		}

		public virtual string GetInformation()
		{
			return null;
		}

		public abstract int GetEditorPositionNormalTangent(out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList);

		public abstract List<int> GetEditorTriangleList();

		public abstract List<int> GetEditorLineList();
	}
}
