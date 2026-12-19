using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class PhysicsManagerMeshData : PhysicsManagerAccess
	{
		[StructLayout((LayoutKind)0, Size = 80)]
		public struct SharedVirtualMeshInfo
		{
			public int uid;

			public int useCount;

			public int sharedChildMeshStartIndex;

			public int sharedChildMeshCount;

			public ChunkData vertexChunk;

			public ChunkData weightChunk;

			public ChunkData triangleChunk;

			public ChunkData vertexToTriangleChunk;
		}

		[StructLayout((LayoutKind)0, Size = 64)]
		public struct VirtualMeshInfo
		{
			public uint flag;

			public int sharedVirtualMeshIndex;

			public int meshUseCount;

			public int vertexUseCount;

			public ChunkData vertexChunk;

			public ChunkData boneChunk;

			public ChunkData triangleChunk;

			public bool IsFlag(uint flag)
			{
				return false;
			}

			public void SetFlag(uint flag, bool sw)
			{
			}

			public bool IsActive()
			{
				return false;
			}

			public bool IsUse()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)0, Size = 56)]
		public struct SharedChildMeshInfo
		{
			public long cuid;

			public int sharedVirtualMeshIndex;

			public int virtualMeshIndex;

			public int meshUseCount;

			public ChunkData vertexChunk;

			public ChunkData weightChunk;
		}

		[StructLayout((LayoutKind)0, Size = 64)]
		public struct SharedRenderMeshInfo
		{
			public int uid;

			public int useCount;

			public uint flag;

			public ChunkData vertexChunk;

			public ChunkData bonePerVertexChunk;

			public ChunkData boneWeightsChunk;

			public int rendererBoneIndex;

			public bool IsFlag(uint flag)
			{
				return false;
			}

			public void SetFlag(uint flag, bool sw)
			{
			}

			public bool IsSkinning()
			{
				return false;
			}
		}

		public class SharedRenderMeshBuffer
		{
			public Vector3[] vertices;

			public Vector3[] normals;

			public Vector4[] tangents;

			public BoneWeight[] boneWeights;
		}

		[StructLayout((LayoutKind)0, Size = 132)]
		public struct RenderMeshInfo
		{
			public uint flag;

			public int renderSharedMeshIndex;

			public int sharedRenderMeshVertexStartIndex;

			public int meshUseCount;

			public int4 childMeshVertexStartIndex;

			public int4 childMeshWeightStartIndex;

			public int4 virtualMeshVertexStartIndex;

			public int4 sharedVirtualMeshVertexStartIndex;

			public int4 linkMeshCount;

			public ChunkData vertexChunk;

			public ChunkData boneWeightsChunk;

			public int transformIndex;

			public bool IsFlag(uint flag)
			{
				return false;
			}

			public void SetFlag(uint flag, bool sw)
			{
			}

			public bool IsActive()
			{
				return false;
			}

			public bool InUse()
			{
				return false;
			}

			public bool IsLinkMesh(int index)
			{
				return false;
			}

			public bool AddLinkMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart)
			{
				return false;
			}

			public bool RemoveLinkMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart)
			{
				return false;
			}
		}

		public class RenderMeshState
		{
			public uint flag;

			public int RenderSharedMeshIndex;

			public int RenderSharedMeshId;

			public int VertexChunkStart;

			public int BoneWeightChunkStart;

			public int BoneWeightChunkLength;

			public bool IsFlag(uint flag)
			{
				return false;
			}

			public void SetFlag(uint flag, bool sw)
			{
			}
		}

		private HashSet<BaseMeshDeformer> meshSet;

		public const uint MeshFlag_Active = 1u;

		public const uint MeshFlag_Skinning = 4u;

		public const uint Meshflag_CalcNormal = 8u;

		public const uint Meshflag_CalcTangent = 16u;

		public const uint MeshFlag_ExistNormals = 65536u;

		public const uint MeshFlag_ExistTangents = 131072u;

		public const uint MeshFlag_ExistWeights = 262144u;

		public const uint MeshFlag_UpdateUseVertexFront = 16777216u;

		public const uint MeshFlag_UpdateUseVertexBack = 33554432u;

		public const uint MeshFlag_MeshLink = 268435456u;

		public FixedNativeList<SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

		public Dictionary<int, int> sharedVirtualMeshIdToIndexDict;

		public FixedChunkNativeArray<float2> sharedVirtualUvList;

		public FixedChunkNativeArray<uint> sharedVirtualVertexInfoList;

		public FixedChunkNativeArray<MeshData.VertexWeight> sharedVirtualWeightList;

		public FixedChunkNativeArray<int> sharedVirtualTriangleList;

		public FixedChunkNativeArray<uint> sharedVirtualVertexToTriangleInfoList;

		public FixedChunkNativeArray<int> sharedVirtualVertexToTriangleIndexList;

		public const byte VirtualVertexFlag_Use = 1;

		public FixedNativeList<VirtualMeshInfo> virtualMeshInfoList;

		public FixedChunkNativeArray<short> virtualVertexMeshIndexList;

		public FixedChunkNativeArray<byte> virtualVertexUseList;

		public FixedChunkNativeArray<byte> virtualVertexFixList;

		public FixedChunkNativeArray<byte> virtualVertexFlagList;

		public FixedChunkNativeArray<float3> virtualPosList;

		public FixedChunkNativeArray<quaternion> virtualRotList;

		public FixedChunkNativeArray<int> virtualTransformIndexList;

		public FixedChunkNativeArray<float3> virtualTriangleNormalList;

		public FixedChunkNativeArray<float3> virtualTriangleTangentList;

		public FixedChunkNativeArray<ushort> virtualTriangleMeshIndexList;

		public FixedNativeList<SharedChildMeshInfo> sharedChildMeshInfoList;

		public Dictionary<long, int> sharedChildMeshIdToSharedVirtualMeshIndexDict;

		public FixedChunkNativeArray<uint> sharedChildVertexInfoList;

		public FixedChunkNativeArray<MeshData.VertexWeight> sharedChildWeightList;

		public FixedNativeList<SharedRenderMeshInfo> sharedRenderMeshInfoList;

		public Dictionary<int, int> sharedRenderMeshIdToIndexDict;

		public FixedChunkNativeArray<float3> sharedRenderVertices;

		public FixedChunkNativeArray<float3> sharedRenderNormals;

		public FixedChunkNativeArray<float4> sharedRenderTangents;

		public FixedChunkNativeArray<BoneWeight> sharedBoneWeightList;

		public Dictionary<int, SharedRenderMeshBuffer> sharedRenderMeshIdToBufferDict;

		public const uint RenderVertexFlag_Use = 65536u;

		public const int MaxRenderMeshLinkCount = 4;

		public const uint RenderStateFlag_Use = 1u;

		public const uint RenderStateFlag_ExistNormal = 2u;

		public const uint RenderStateFlag_ExistTangent = 4u;

		public const uint RenderStateFlag_DelayedCalculated = 256u;

		public FixedNativeList<RenderMeshInfo> renderMeshInfoList;

		public Dictionary<int, RenderMeshState> renderMeshStateDict;

		public FixedChunkNativeArray<uint> renderVertexFlagList;

		public FixedChunkNativeArray<float3> renderPosList;

		public FixedChunkNativeArray<float3> renderNormalList;

		public FixedChunkNativeArray<float4> renderTangentList;

		public FixedChunkNativeArray<BoneWeight> renderBoneWeightList;

		public int SharedVirtualMeshCount
		{
			get
			{
				return 0;
			}
		}

		public int VirtualMeshCount
		{
			get
			{
				return 0;
			}
		}

		public int VirtualMeshVertexCount
		{
			get
			{
				return 0;
			}
		}

		public int VirtualMeshTriangleCount
		{
			get
			{
				return 0;
			}
		}

		public int VirtualMeshVertexUseCount
		{
			get
			{
				return 0;
			}
		}

		public int VirtualMeshUseCount
		{
			get
			{
				return 0;
			}
		}

		public int SharedRenderMeshCount
		{
			get
			{
				return 0;
			}
		}

		public int SharedChildMeshCount
		{
			get
			{
				return 0;
			}
		}

		public int RenderMeshCount
		{
			get
			{
				return 0;
			}
		}

		public int RenderMeshVertexCount
		{
			get
			{
				return 0;
			}
		}

		public int RenderMeshUseCount
		{
			get
			{
				return 0;
			}
		}

		public int RenderMeshVertexUseCount
		{
			get
			{
				return 0;
			}
		}

		public override void Create()
		{
		}

		public override void Dispose()
		{
		}

		public void AddMesh(BaseMeshDeformer bmesh)
		{
		}

		public void RemoveMesh(BaseMeshDeformer bmesh)
		{
		}

		public bool ContainsMesh(BaseMeshDeformer bmesh)
		{
			return false;
		}

		public int AddVirtualMesh(int uid, int vertexCount, int weightCount, int boneCount, int triangleCount, int vertexToTriangleIndexCount)
		{
			return 0;
		}

		public bool IsEmptySharedVirtualMesh(int uid)
		{
			return false;
		}

		public void SetSharedVirtualMeshData(int virtualMeshIndex, uint[] sharedVertexInfoList, MeshData.VertexWeight[] sharedWeightList, Vector2[] sharedUv, int[] sharedTriangles, uint[] vertexToTriangleInfoList, int[] vertexToTriangleIndexList)
		{
		}

		public void RemoveVirtualMesh(int virtualMeshIndex)
		{
		}

		public bool ExistsVirtualMesh(int virtualMeshIndex)
		{
			return false;
		}

		public VirtualMeshInfo GetVirtualMeshInfo(int virtualMeshIndex)
		{
			return default(VirtualMeshInfo);
		}

		public bool IsUseVirtualMesh(int virtualMeshIndex)
		{
			return false;
		}

		public bool IsActiveVirtualMesh(int virtualMeshIndex)
		{
			return false;
		}

		public void SetVirtualMeshActive(int virtualMeshIndex, bool sw)
		{
		}

		public void AddUseVirtualMesh(int virtualMeshIndex)
		{
		}

		public void RemoveUseVirtualMesh(int virtualMeshIndex)
		{
		}

		public bool AddUseVirtualVertex(int virtualMeshIndex, int vindex, bool fix)
		{
			return false;
		}

		public bool RemoveUseVirtualVertex(int virtualMeshIndex, int vindex, bool fix)
		{
			return false;
		}

		public void CopyToVirtualMeshWorldData(int virtualMeshIndex, Vector3[] vertices, Vector3[] normals, Vector3[] tangents)
		{
		}

		public int AddSharedChildMesh(long cuid, int virtualMeshIndex, int vertexCount, int weightCount)
		{
			return 0;
		}

		public bool IsEmptySharedChildMesh(long cuid)
		{
			return false;
		}

		public void SetSharedChildMeshData(int sharedMeshIndex, uint[] sharedVertexInfoList, MeshData.VertexWeight[] sharedVertexWeightList)
		{
		}

		public void RemoveSharedChildMesh(int sharedChildMeshIndex)
		{
		}

		public int AddRenderMesh(int uid, bool isSkinning, int vertexCount, int rendererBoneIndex, int boneWeightCount)
		{
			return 0;
		}

		public void UpdateMeshState(int renderMeshIndex)
		{
		}

		public void AddRenderMeshBone(int renderMeshIndex, Transform rendererTransform)
		{
		}

		public bool IsEmptySharedRenderMesh(int uid)
		{
			return false;
		}

		public void SetRenderSharedMeshData(int renderMeshIndex, Vector3[] sharedVertices, Vector3[] sharedNormals, Vector4[] sharedTangents, BoneWeight[] sharedBoneWeights)
		{
		}

		public void RemoveRenderMesh(int renderMeshIndex)
		{
		}

		public void RemoveRenderMeshBone(int renderMeshIndex)
		{
		}

		public bool IsUseRenderMesh(int renderMeshIndex)
		{
			return false;
		}

		public bool IsActiveRenderMesh(int renderMeshIndex)
		{
			return false;
		}

		public void SetRenderMeshFlag(int renderMeshIndex, uint flag, bool sw)
		{
		}

		public bool IsRenderMeshFlag(int renderMeshIndex, uint flag)
		{
			return false;
		}

		public void SetRenderMeshActive(int renderMeshIndex, bool sw)
		{
		}

		public void AddUseRenderMesh(int renderMeshIndex)
		{
		}

		public void RemoveUseRenderMesh(int renderMeshIndex)
		{
		}

		public void LinkRenderMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart)
		{
		}

		public void UnlinkRenderMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart)
		{
		}

		public void CopyToRenderMeshLocalPositionData(int renderMeshIndex, Mesh mesh, int bufferIndex)
		{
		}

		public void CopyToRenderMeshLocalNormalTangentData(int renderMeshIndex, Mesh mesh, int bufferIndex, bool normal, bool tangent)
		{
		}

		public void CopyToRenderMeshBoneWeightData(int renderMeshIndex, Mesh mesh, Mesh sharedMesh, int bufferIndex)
		{
		}

		public void CopyToRenderMeshWorldData(int renderMeshIndex, Transform target, Vector3[] vertices, Vector3[] normals, Vector3[] tangents)
		{
		}

		public void AddVirtualMeshBone(int virtualMeshIndex, List<Transform> boneList)
		{
		}

		public void RemoveVirtualMeshBone(int virtualMeshIndex)
		{
		}

		public void ResetFuturePredictionVirtualMeshBone(int virtualMeshIndex)
		{
		}

		public void FinishMesh(int bufferIndex)
		{
		}
	}
}
