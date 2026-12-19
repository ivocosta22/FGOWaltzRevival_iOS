using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class CoreComponent : MonoBehaviour, IShareDataObject, IDataVerify, IEditorMesh, IEditorCloth, IDataHash, IBoneReplace
	{
		[SerializeField]
		protected int dataHash;

		[SerializeField]
		protected int dataVersion;

		protected RuntimeStatus status;

		public RuntimeStatus Status
		{
			get
			{
				return null;
			}
		}

		protected int ActiveCount { get; private set; }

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

		public void ReplaceComponentBone(Dictionary<Transform, Transform> boneReplaceDict)
		{
		}

		public abstract int GetDataHash();

		protected virtual void Start()
		{
		}

		public virtual void OnEnable()
		{
		}

		public virtual void OnDisable()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		public void Init()
		{
		}

		protected abstract void OnInit();

		protected abstract void OnDispose();

		protected abstract void OnUpdate();

		protected abstract void OnActive();

		protected abstract void OnInactive();

		protected virtual void OnUpdateStatus()
		{
		}

		protected virtual void OnDisconnectedStatus()
		{
		}

		public virtual List<ShareDataObject> GetAllShareDataObject()
		{
			return null;
		}

		public abstract ShareDataObject DuplicateShareDataObject(ShareDataObject source);

		protected void SetUserEnable(bool sw)
		{
		}

		public abstract int GetVersion();

		public virtual Define.Error VerifyData()
		{
			return Define.Error.None;
		}

		public Define.Error VerityDataVersion()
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

		public void ChangeAvatar(Dictionary<Transform, Transform> boneReplaceDict)
		{
		}

		public virtual void ReplaceBone(Dictionary<Transform, Transform> boneReplaceDict)
		{
		}

		public virtual int GetEditorPositionNormalTangent(out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList)
		{
			wposList = null;
			wnorList = null;
			wtanList = null;
			return 0;
		}

		public virtual List<int> GetEditorTriangleList()
		{
			return null;
		}

		public virtual List<int> GetEditorLineList()
		{
			return null;
		}

		public virtual List<int> GetSelectionList()
		{
			return null;
		}

		public virtual List<int> GetUseList()
		{
			return null;
		}
	}
}
