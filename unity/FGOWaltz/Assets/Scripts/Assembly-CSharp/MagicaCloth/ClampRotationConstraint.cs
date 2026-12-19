using System;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ClampRotationConstraint : PhysicsManagerConstraint
	{
		[Serializable]
		[StructLayout((LayoutKind)0, Size = 8)]
		public struct ClampRotationData
		{
			public int vertexIndex;

			public int parentVertexIndex;

			public bool IsValid()
			{
				return false;
			}
		}

		[Serializable]
		[StructLayout((LayoutKind)0, Size = 4)]
		public struct ClampRotationRootInfo
		{
			public ushort startIndex;

			public ushort dataLength;
		}

		[StructLayout((LayoutKind)0, Size = 60)]
		public struct GroupData
		{
			public int teamId;

			public int active;

			public CurveParam maxAngle;

			public float velocityInfluence;

			public ChunkData dataChunk;

			public ChunkData rootInfoChunk;
		}

		[BurstCompile]
		private struct ClampRotationJob : IJobParallelFor
		{
			public float maxMoveLength;

			[ReadOnly]
			public NativeArray<ClampRotationData> dataList;

			[ReadOnly]
			public NativeArray<ClampRotationRootInfo> rootInfoList;

			[ReadOnly]
			public NativeArray<int> rootTeamList;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<float4> frictionList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> nextPosList;

			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> nextRotList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> posList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float> lengthBuffer;

			public void Execute(int rootIndex)
			{
			}
		}

		private FixedChunkNativeArray<ClampRotationData> dataList;

		private FixedChunkNativeArray<ClampRotationRootInfo> rootInfoList;

		public FixedNativeList<GroupData> groupList;

		private FixedChunkNativeArray<int> rootTeamList;

		private FixedChunkNativeArray<float> lengthBuffer;

		public override void Create()
		{
		}

		public override void Release()
		{
		}

		public int AddGroup(int teamId, bool active, BezierParam maxAngle, float velocityInfluence, ClampRotationData[] dataArray, ClampRotationRootInfo[] rootInfoArray)
		{
			return 0;
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool active, BezierParam maxAngle, float velocityInfluence)
		{
		}

		public override JobHandle SolverConstraint(float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			return default(JobHandle);
		}
	}
}
