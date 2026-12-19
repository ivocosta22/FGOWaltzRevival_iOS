using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class VirtualMeshWorker : PhysicsManagerWorker
	{
		[BurstCompile]
		private struct ReadMeshPositionJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[ReadOnly]
			public NativeArray<short> virtualVertexMeshIndexList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<int> virtualTransformIndexList;

			[ReadOnly]
			public NativeArray<uint> sharedVirtualVertexInfoList;

			[ReadOnly]
			public NativeArray<MeshData.VertexWeight> sharedVirtualWeightList;

			[ReadOnly]
			public NativeArray<float3> transformPosList;

			[ReadOnly]
			public NativeArray<quaternion> transformRotList;

			[ReadOnly]
			public NativeArray<float3> transformSclList;

			[WriteOnly]
			public NativeArray<float3> virtualPosList;

			[WriteOnly]
			public NativeArray<quaternion> virtualRotList;

			[WriteOnly]
			public NativeArray<byte> virtualVertexFlagList;

			public void Execute(int vindex)
			{
			}
		}

		[BurstCompile]
		private struct CalcMeshTriangleNormalTangentJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[ReadOnly]
			public NativeArray<ushort> virtualTriangleMeshIndexList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<float3> virtualPosList;

			[ReadOnly]
			public NativeArray<int> sharedTriangles;

			[ReadOnly]
			public NativeArray<float2> sharedMeshUv;

			[WriteOnly]
			public NativeArray<float3> virtualTriangleNormalList;

			[WriteOnly]
			public NativeArray<float3> virtualTriangleTangentList;

			public void Execute(int tindex)
			{
			}
		}

		[BurstCompile]
		private struct CalcVertexNormalTangentFromTriangleJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[ReadOnly]
			public NativeArray<short> virtualVertexMeshIndexList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexFlagList;

			[ReadOnly]
			public NativeArray<uint> sharedVirtualVertexToTriangleInfoList;

			[ReadOnly]
			public NativeArray<int> sharedVirtualVertexToTriangleIndexList;

			[ReadOnly]
			public NativeArray<float3> virtualTriangleNormalList;

			[ReadOnly]
			public NativeArray<float3> virtualTriangleTangentList;

			[WriteOnly]
			public NativeArray<quaternion> virtualRotList;

			public void Execute(int vindex)
			{
			}
		}

		public override void Create()
		{
		}

		public override void Release()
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
