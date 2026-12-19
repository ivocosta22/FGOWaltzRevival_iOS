using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ColliderCollisionConstraint : PhysicsManagerConstraint
	{
		[BurstCompile]
		private struct CollisionJob : IJobParallelFor
		{
			public int frictionIndex;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float> radiusList;

			[ReadOnly]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<quaternion> nextRotList;

			[ReadOnly]
			public NativeArray<float3> posList;

			[ReadOnly]
			public NativeArray<quaternion> rotList;

			[ReadOnly]
			public NativeArray<float3> localPosList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<int> transformIndexList;

			[ReadOnly]
			public NativeMultiHashMap<int, int> colliderMap;

			[ReadOnly]
			public NativeArray<float3> boneSclList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[WriteOnly]
			public NativeArray<float3> outNextPosList;

			public NativeArray<float4> frictionList;

			public void Execute(int index)
			{
			}

			private bool SphereColliderDetection(ref float3 nextpos, float3 basepos, float radius, int cindex, bool keep)
			{
				return false;
			}

			private bool CapsuleColliderDetection(ref float3 nextpos, float3 basepos, float radius, int cindex, float3 dir, bool keep)
			{
				return false;
			}

			private bool PlaneColliderDetection(ref float3 nextpos, float radius, int cindex)
			{
				return false;
			}
		}

		public override void Create()
		{
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool useCollision)
		{
		}

		public override void Release()
		{
		}

		public override JobHandle SolverConstraint(float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			return default(JobHandle);
		}
	}
}
