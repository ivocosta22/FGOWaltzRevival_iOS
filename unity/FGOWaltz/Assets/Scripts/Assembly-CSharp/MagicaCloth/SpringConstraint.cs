using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class SpringConstraint : PhysicsManagerConstraint
	{
		[StructLayout((LayoutKind)0, Size = 12)]
		public struct GroupData
		{
			public int teamId;

			public int active;

			public float spring;
		}

		[BurstCompile]
		private struct SpringJob : IJobParallelFor
		{
			public float updatePower;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			public NativeArray<float3> nextPosList;

			public void Execute(int index)
			{
			}
		}

		public FixedNativeList<GroupData> groupList;

		public int ActiveCount
		{
			get
			{
				return 0;
			}
		}

		public override void Create()
		{
		}

		public override void Release()
		{
		}

		public int AddGroup(int teamId, bool active, float spring)
		{
			return 0;
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool active, float spring)
		{
		}

		public override JobHandle SolverConstraint(float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			return default(JobHandle);
		}
	}
}
