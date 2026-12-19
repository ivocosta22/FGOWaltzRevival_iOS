using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class SpringMeshWorker : PhysicsManagerWorker
	{
		[StructLayout((LayoutKind)0, Size = 8)]
		public struct SpringData
		{
			public int particleIndex;

			public float weight;
		}

		[BurstCompile]
		private struct SpringJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> springVertexList;

			[ReadOnly]
			public NativeMultiHashMap<int, SpringData> springMap;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> particlePosList;

			[ReadOnly]
			public NativeArray<quaternion> particleRotList;

			[ReadOnly]
			public NativeArray<float3> particleBasePosList;

			[ReadOnly]
			public NativeArray<quaternion> particleBaseRotList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> virtualPosList;

			private NativeMultiHashMapIterator<int> iterator;

			public void Execute(int index)
			{
			}
		}

		private ExNativeMultiHashMap<int, SpringData> springMap;

		private FixedNativeListWithCount<int> springVertexList;

		private Dictionary<int, List<int>> groupIndexDict;

		public override void Create()
		{
		}

		public override void Release()
		{
		}

		public void Add(int group, int vertexIndex, int particleIndex, float weight)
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
