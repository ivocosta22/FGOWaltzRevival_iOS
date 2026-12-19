using System;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class VolumeConstraint : PhysicsManagerConstraint
	{
		[Serializable]
		[StructLayout((LayoutKind)0, Size = 76)]
		public struct VolumeData
		{
			public int vindex0;

			public int vindex1;

			public int vindex2;

			public int vindex3;

			public float3x3 ivMat;

			public float depth;

			public int direction;

			public int writeIndex0;

			public int writeIndex1;

			public int writeIndex2;

			public int writeIndex3;

			public bool IsValid()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)0, Size = 104)]
		public struct GroupData
		{
			public int teamId;

			public int active;

			public CurveParam stretchStiffness;

			public CurveParam shearStiffness;

			public ChunkData dataChunk;

			public ChunkData groupIndexChunk;

			public ChunkData refDataChunk;

			public ChunkData writeDataChunk;
		}

		[BurstCompile]
		private struct VolumeCalcJob : IJobParallelFor
		{
			public float updatePower;

			[ReadOnly]
			public NativeArray<GroupData> groupDataList;

			[ReadOnly]
			public NativeArray<VolumeData> dataList;

			[ReadOnly]
			public NativeArray<short> groupIndexList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<float3> nextPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> writeBuffer;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct VolumeSumJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<GroupData> groupDataList;

			[ReadOnly]
			public NativeArray<ReferenceDataIndex> refDataList;

			[ReadOnly]
			public NativeArray<float3> writeBuffer;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			public NativeArray<float3> inoutNextPosList;

			public void Execute(int pindex)
			{
			}
		}

		private FixedChunkNativeArray<VolumeData> dataList;

		private FixedChunkNativeArray<short> groupIndexList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		private FixedChunkNativeArray<float3> writeBuffer;

		private FixedNativeList<GroupData> groupList;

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

		public int AddGroup(int teamId, bool active, BezierParam stretchStiffness, BezierParam shearStiffness, VolumeData[] dataArray, ReferenceDataIndex[] refDataArray, int writeBufferCount)
		{
			return 0;
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool active, BezierParam stretchStiffness, BezierParam shearStiffness)
		{
		}

		public override int GetIterationCount()
		{
			return 0;
		}

		public override JobHandle SolverConstraint(float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			return default(JobHandle);
		}
	}
}
