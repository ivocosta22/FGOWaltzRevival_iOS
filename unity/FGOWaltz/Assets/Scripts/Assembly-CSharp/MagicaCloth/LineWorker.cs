using System;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class LineWorker : PhysicsManagerWorker
	{
		[Serializable]
		[StructLayout((LayoutKind)0, Size = 40)]
		public struct LineRotationData
		{
			public int vertexIndex;

			public int childCount;

			public int childStartDataIndex;

			public float3 localPos;

			public quaternion localRot;
		}

		[Serializable]
		[StructLayout((LayoutKind)0, Size = 4)]
		public struct LineRotationRootInfo
		{
			public ushort startIndex;

			public ushort dataLength;
		}

		[StructLayout((LayoutKind)0, Size = 40)]
		public struct GroupData
		{
			public int teamId;

			public int avarage;

			public ChunkData dataChunk;

			public ChunkData rootInfoChunk;
		}

		[BurstCompile]
		private struct LineRotationJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<LineRotationData> dataList;

			[ReadOnly]
			public NativeArray<LineRotationRootInfo> rootInfoList;

			[ReadOnly]
			public NativeArray<int> rootTeamList;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> posList;

			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> rotList;

			public void Execute(int rootIndex)
			{
			}
		}

		private FixedChunkNativeArray<LineRotationData> dataList;

		private FixedChunkNativeArray<LineRotationRootInfo> rootInfoList;

		public FixedNativeList<GroupData> groupList;

		private FixedChunkNativeArray<int> rootTeamList;

		public override void Create()
		{
		}

		public override void Release()
		{
		}

		public int AddGroup(int teamId, bool avarage, LineRotationData[] dataArray, LineRotationRootInfo[] rootInfoArray)
		{
			return 0;
		}

		public override void RemoveGroup(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool avarage)
		{
		}

		public override void Warmup()
		{
		}

		public override JobHandle PreUpdate(JobHandle jobHandle)
		{
			return default(JobHandle);
		}

		public override JobHandle PostUpdate(JobHandle jobHandle)
		{
			return default(JobHandle);
		}
	}
}
