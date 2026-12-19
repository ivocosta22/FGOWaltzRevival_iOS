using System;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class RestoreDistanceConstraint : PhysicsManagerConstraint
	{
		[Serializable]
		[StructLayout((LayoutKind)0, Size = 4)]
		public struct RestoreDistanceData
		{
			public ushort vertexIndex;

			public ushort targetVertexIndex;

			public bool IsValid()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)0, Size = 176)]
		public struct RestoreDistanceGroupData
		{
			public int teamId;

			public CurveParam mass;

			public float velocityInfluence;

			public CurveParam structStiffness;

			public ChunkData structDataChunk;

			public ChunkData structRefChunk;

			public int useBend;

			public CurveParam bendStiffness;

			public ChunkData bendDataChunk;

			public ChunkData bendRefChunk;

			public int useNear;

			public CurveParam nearStiffness;

			public ChunkData nearDataChunk;

			public ChunkData nearRefChunk;

			public bool IsValid(int type)
			{
				return false;
			}

			public CurveParam GetStiffness(int type)
			{
				return default(CurveParam);
			}

			public ChunkData GetDataChunk(int type)
			{
				return default(ChunkData);
			}

			public ChunkData GetRefChunk(int type)
			{
				return default(ChunkData);
			}
		}

		[BurstCompile]
		private struct DistanceJob : IJobParallelFor
		{
			public float updatePower;

			public int type;

			[ReadOnly]
			public NativeArray<RestoreDistanceData> restoreDistanceDataList;

			[ReadOnly]
			public NativeArray<RestoreDistanceGroupData> restoreDistanceGroupDataList;

			[ReadOnly]
			public NativeArray<ReferenceDataIndex> refDataList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<float4> frictionList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<float3> nextPosList;

			[WriteOnly]
			public NativeArray<float3> outNextPosList;

			public NativeArray<float3> posList;

			public void Execute(int index)
			{
			}
		}

		public const int StructType = 0;

		public const int BendType = 1;

		public const int NearType = 2;

		public const int TypeCount = 3;

		private FixedChunkNativeArray<RestoreDistanceData>[] dataList;

		private FixedChunkNativeArray<ReferenceDataIndex>[] refDataList;

		public FixedNativeList<RestoreDistanceGroupData> groupList;

		public override void Create()
		{
		}

		public override void Release()
		{
		}

		public int AddGroup(int teamId, BezierParam mass, float velocityInfluence, BezierParam structStiffness, RestoreDistanceData[] structDataArray, ReferenceDataIndex[] structRefDataArray, bool useBend, BezierParam bendStiffness, RestoreDistanceData[] bendDataArray, ReferenceDataIndex[] bendRefDataArray, bool useNear, BezierParam nearStiffness, RestoreDistanceData[] nearDataArray, ReferenceDataIndex[] nearRefDataArray)
		{
			return 0;
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public void ChangeParam(int teamId, BezierParam mass, float velocityInfluence, BezierParam structStiffness, bool useBend, BezierParam bendStiffness, bool useNear, BezierParam nearStiffness)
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
