using System;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class AdjustRotationWorker : PhysicsManagerWorker
	{
		[Serializable]
		[StructLayout((LayoutKind)0, Size = 20)]
		public struct AdjustRotationData
		{
			public int keyIndex;

			public int targetIndex;

			public float3 localPos;

			public bool IsValid()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)0, Size = 40)]
		public struct GroupData
		{
			public int teamId;

			public int active;

			public int adjustMode;

			public float3 axisRotationPower;

			public ChunkData chunk;
		}

		[BurstCompile]
		private struct AdjustRotationJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<AdjustRotationData> dataList;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeMultiHashMap<int, int> particleMap;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<float3> posList;

			[WriteOnly]
			public NativeArray<quaternion> rotList;

			public void Execute(int index)
			{
			}
		}

		private const int AdjustMode_None = 0;

		private const int AdjustMode_XYMove = 1;

		private const int AdjustMode_XZMove = 2;

		private const int AdjustMode_YZMove = 3;

		private FixedChunkNativeArray<AdjustRotationData> dataList;

		public FixedNativeList<GroupData> groupList;

		private ExNativeMultiHashMap<int, int> particleMap;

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

		public int AddGroup(int teamId, bool active, int adjustMode, float3 axisRotationPower, AdjustRotationData[] dataArray)
		{
			return 0;
		}

		public override void RemoveGroup(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool active, int adjustMode, float3 axisRotationPower)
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
