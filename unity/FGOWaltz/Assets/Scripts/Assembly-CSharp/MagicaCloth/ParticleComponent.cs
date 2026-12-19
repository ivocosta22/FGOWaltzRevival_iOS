using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class ParticleComponent : MonoBehaviour, IDataHash
	{
		protected Dictionary<int, ChunkData> particleDict;

		protected RuntimeStatus status;

		public RuntimeStatus Status
		{
			get
			{
				return null;
			}
		}

		public int CenterParticleIndex
		{
			get
			{
				return 0;
			}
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

		private void Init()
		{
		}

		protected void OnUpdateStatus()
		{
		}

		public virtual bool VerifyData()
		{
			return false;
		}

		protected virtual void OnInit()
		{
		}

		protected virtual void OnDispose()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void OnActive()
		{
		}

		protected virtual void OnInactive()
		{
		}

		protected void EnableParticle()
		{
		}

		protected void DisableParticle()
		{
		}

		protected void EnableTeamParticle(int teamId)
		{
		}

		protected void DisableTeamParticle(int teamId)
		{
		}

		protected ChunkData CreateParticle(uint flag, int teamId, float depth, float radius, Vector3 localPos)
		{
			return default(ChunkData);
		}

		protected void RemoveParticle()
		{
		}

		protected void RemoveTeamParticle(int teamId)
		{
		}

		protected Transform UserTransform(int vindex)
		{
			return null;
		}

		protected float3 UserTransformLocalPosition(int vindex)
		{
			return default(float3);
		}

		protected quaternion UserTransformLocalRotation(int vindex)
		{
			return default(quaternion);
		}
	}
}
