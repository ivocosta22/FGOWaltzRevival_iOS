using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class RenderMeshWorker : PhysicsManagerWorker
	{
		[BurstCompile]
		private struct CalcVertexUseFlagJob : IJobParallelFor
		{
			public uint updateFlag;

			public NativeArray<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedRenderMeshInfo> sharedRenderMeshInfoList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexFixList;

			[ReadOnly]
			public NativeArray<uint> sharedChildVertexInfoList;

			[ReadOnly]
			public NativeArray<MeshData.VertexWeight> sharedChildVertexWeightList;

			[ReadOnly]
			public NativeArray<float3> sharedRenderVertices;

			[ReadOnly]
			public NativeArray<float3> sharedRenderNormals;

			[ReadOnly]
			public NativeArray<float4> sharedRenderTangents;

			[ReadOnly]
			public NativeArray<BoneWeight> sharedBoneWeightList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderNormalList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float4> renderTangentList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<BoneWeight> renderBoneWeightList;

			[NativeDisableParallelForRestriction]
			public NativeArray<uint> renderVertexFlagList;

			public void Execute(int rmindex)
			{
			}
		}

		[BurstCompile]
		private struct CollectLocalPositionNormalTangentJob3 : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList;

			[ReadOnly]
			public NativeArray<float3> transformPosList;

			[ReadOnly]
			public NativeArray<quaternion> transformRotList;

			[ReadOnly]
			public NativeArray<float3> transformSclList;

			[ReadOnly]
			public NativeArray<uint> sharedChildVertexInfoList;

			[ReadOnly]
			public NativeArray<MeshData.VertexWeight> sharedChildVertexWeightList;

			[ReadOnly]
			public NativeArray<float3> virtualPosList;

			[ReadOnly]
			public NativeArray<quaternion> virtualRotList;

			[ReadOnly]
			public NativeArray<uint> renderVertexFlagList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderNormalList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float4> renderTangentList;

			public void Execute(int rmindex)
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
