using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ClampPositionConstraint : PhysicsManagerConstraint
	{
		[StructLayout((LayoutKind)0, Size = 40)]
		public struct GroupData
		{
			public int teamId;

			public int active;

			public CurveParam limitLength;

			public float3 axisRatio;

			public float velocityInfluence;

			public bool IsAxisCheck()
			{
				return false;
			}
		}

		[BurstCompile]
		private struct ClampPositionJob : IJobParallelFor
		{
			public float maxMoveLength;

			[ReadOnly]
			public NativeArray<GroupData> clampPositionGroupList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<float4> frictionList;

			public NativeArray<float3> nextPosList;

			public NativeArray<float3> posList;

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

		public int AddGroup(int teamId, bool active, BezierParam limitLength, float3 axisRatio, float velocityInfluence)
		{
			return 0;
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool active, BezierParam limitLength, float3 axisRatio, float velocityInfluence)
		{
		}

		public override JobHandle SolverConstraint(float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			return default(JobHandle);
		}
	}
}
