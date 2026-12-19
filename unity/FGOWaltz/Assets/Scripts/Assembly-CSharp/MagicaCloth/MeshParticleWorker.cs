using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class MeshParticleWorker : PhysicsManagerWorker
	{
		[StructLayout((LayoutKind)0, Size = 8)]
		private struct CreateData
		{
			public int vertexIndex;

			public int particleIndex;
		}

		[BurstCompile]
		private struct VertexToParticleJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> vertexToParticleList;

			[ReadOnly]
			public NativeMultiHashMap<int, int> vertexToParticleMap;

			[ReadOnly]
			public NativeArray<float3> posList;

			[ReadOnly]
			public NativeArray<quaternion> rotList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> basePosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> baseRotList;

			private NativeMultiHashMapIterator<int> iterator;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct ParticleToVertexJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> vertexToParticleList;

			[ReadOnly]
			public NativeMultiHashMap<int, int> vertexToParticleMap;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> virtualPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> virtualRotList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<byte> virtualVertexFlagList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> particleFlagList;

			[ReadOnly]
			public NativeArray<float3> particlePosList;

			[ReadOnly]
			public NativeArray<quaternion> particleRotList;

			private NativeMultiHashMapIterator<int> iterator;

			public void Execute(int index)
			{
			}
		}

		private ExNativeMultiHashMap<int, int> vertexToParticleMap;

		private FixedNativeListWithCount<int> vertexToParticleList;

		private Dictionary<int, List<CreateData>> groupCreateDict;

		public override void Create()
		{
		}

		public override void Release()
		{
		}

		public void Add(int group, int vindex, int pindex)
		{
		}

		public override void RemoveGroup(int group)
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
