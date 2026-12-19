using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	public abstract class BaseCloth : PhysicsTeam
	{
		[SerializeField]
		public ClothParams clothParams;

		[SerializeField]
		public ClothData clothData;

		[SerializeField]
		public int clothDataHash;

		[SerializeField]
		public int clothDataVersion;

		[SerializeField]
		public SelectionData clothSelection;

		[SerializeField]
		public int clothSelectionHash;

		[SerializeField]
		public int clothSelectionVersion;

		public ClothSetup setup;

		public float oldBlendRatio;

		public float BlendWeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool DistanceDisable_Active
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Transform DistanceDisable_ReferenceObject
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float DistanceDisable_Distance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float DistanceDisable_FadeDistance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ExternalForce_MassInfluence
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ExternalForce_WindInfluence
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ExternalForce_WindRandomScale
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public ClothParams Params
		{
			get
			{
				return null;
			}
		}

		public ClothData ClothData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SelectionData ClothSelection
		{
			get
			{
				return null;
			}
		}

		public ClothSetup Setup
		{
			get
			{
				return null;
			}
		}

		public void ResetCloth()
		{
		}

		public void SetTimeScale(float timeScale)
		{
		}

		public float GetTimeScale()
		{
			return 0f;
		}

		public void AddForce(Vector3 force, PhysicsManagerTeamData.ForceMode mode)
		{
		}

		public override int GetDataHash()
		{
			return 0;
		}

		protected virtual void Reset()
		{
		}

		protected virtual void OnValidate()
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

		private void BaseClothInit()
		{
		}

		private void BaseClothDispose()
		{
		}

		private void LinkDeformerStatus(BaseMeshDeformer deformer, bool sw)
		{
		}

		protected virtual void ClothInit()
		{
		}

		protected virtual void ClothActive()
		{
		}

		protected virtual void ClothInactive()
		{
		}

		protected virtual void ClothDispose()
		{
		}

		protected abstract uint UserFlag(int vindex);

		protected abstract Transform UserTransform(int vindex);

		protected abstract float3 UserTransformLocalPosition(int vindex);

		protected abstract quaternion UserTransformLocalRotation(int vindex);

		public abstract int GetDeformerCount();

		public abstract BaseMeshDeformer GetDeformer(int index);

		protected abstract MeshData GetMeshData();

		protected abstract void WorkerInit();

		private void SetUseMesh(bool sw)
		{
		}

		private void SetUseVertex(bool sw)
		{
		}

		protected abstract void SetDeformerUseVertex(bool sw, BaseMeshDeformer deformer, int deformerIndex);

		public void UpdateBlend()
		{
		}

		public override void CreateVerifyData()
		{
		}

		public override Define.Error VerifyData()
		{
			return Define.Error.None;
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
