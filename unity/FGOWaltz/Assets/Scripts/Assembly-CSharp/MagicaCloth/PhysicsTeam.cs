using System;
using Unity.Mathematics;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	public abstract class PhysicsTeam : CoreComponent
	{
		[SerializeField]
		public PhysicsTeamData teamData;

		public int teamId;

		public ChunkData particleChunk;

		public Transform influenceTarget;

		public int TeamId
		{
			get
			{
				return 0;
			}
		}

		public PhysicsTeamData TeamData
		{
			get
			{
				return null;
			}
		}

		public ChunkData ParticleChunk
		{
			get
			{
				return default(ChunkData);
			}
		}

		public Transform InfluenceTarget
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override int GetDataHash()
		{
			return 0;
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

		public bool IsActive()
		{
			return false;
		}

		public bool IsValid()
		{
			return false;
		}

		public ChunkData CreateParticle(int team, int count, Func<int, uint> funcFlag, Func<int, float3> funcWpos, Func<int, quaternion> funcWrot, Func<int, float> funcDepth, Func<int, float> funcRadius, Func<int, float3> funcTargetLocalPos)
		{
			return default(ChunkData);
		}

		public void RemoveAllParticle()
		{
		}

		public void EnableParticle(Func<int, Transform> funcTarget, Func<int, float3> funcLpos, Func<int, quaternion> funcLrot)
		{
		}

		public void DisableParticle(Func<int, Transform> funcTarget, Func<int, float3> funcLpos, Func<int, quaternion> funcLrot)
		{
		}

		public override Define.Error VerifyData()
		{
			return Define.Error.None;
		}
	}
}
