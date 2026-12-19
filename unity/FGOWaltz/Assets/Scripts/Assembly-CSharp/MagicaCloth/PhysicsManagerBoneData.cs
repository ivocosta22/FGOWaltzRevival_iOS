using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace MagicaCloth
{
	public class PhysicsManagerBoneData : PhysicsManagerAccess
	{
		[BurstCompile]
		private struct RestoreBoneJob : IJobParallelForTransform
		{
			[ReadOnly]
			public NativeArray<float3> localPosList;

			[ReadOnly]
			public NativeArray<quaternion> localRotList;

			public void Execute(int index, TransformAccess transform)
			{
			}
		}

		[BurstCompile]
		private struct ReadBoneJob0 : IJobParallelForTransform
		{
			[WriteOnly]
			public NativeArray<float3> bonePosList;

			[WriteOnly]
			public NativeArray<quaternion> boneRotList;

			[WriteOnly]
			public NativeArray<float3> basePosList;

			[WriteOnly]
			public NativeArray<quaternion> baseRotList;

			public void Execute(int index, TransformAccess transform)
			{
			}
		}

		[BurstCompile]
		private struct ReadBoneJob1 : IJobParallelForTransform
		{
			public float ratio;

			[WriteOnly]
			public NativeArray<float3> bonePosList;

			[WriteOnly]
			public NativeArray<quaternion> boneRotList;

			public NativeArray<float3> basePosList;

			public NativeArray<quaternion> baseRotList;

			public void Execute(int index, TransformAccess transform)
			{
			}
		}

		[BurstCompile]
		private struct ConvertWorldToLocalJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> writeBoneIndexList;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			[ReadOnly]
			public NativeArray<float3> boneSclList;

			[ReadOnly]
			public NativeArray<int> boneParentIndexList;

			[WriteOnly]
			public NativeArray<float3> writeBonePosList;

			[WriteOnly]
			public NativeArray<quaternion> writeBoneRotList;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct WriteBontToTransformJob2 : IJobParallelForTransform
		{
			[ReadOnly]
			public NativeArray<int> writeBoneIndexList;

			[ReadOnly]
			public NativeArray<int> boneParentIndexList;

			[ReadOnly]
			public NativeArray<float3> writeBonePosList;

			[ReadOnly]
			public NativeArray<quaternion> writeBoneRotList;

			public void Execute(int index, TransformAccess transform)
			{
			}
		}

		[BurstCompile]
		private struct CopyBoneJob0 : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			[WriteOnly]
			public NativeArray<float3> backBonePosList;

			[WriteOnly]
			public NativeArray<quaternion> backBoneRotList;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct CopyBoneJob1 : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> writeBoneIndexList;

			[WriteOnly]
			public NativeArray<int> backWriteBoneIndexList;

			public void Execute(int index)
			{
			}
		}

		public FixedTransformAccessArray boneList;

		public FixedNativeList<float3> bonePosList;

		public FixedNativeList<quaternion> boneRotList;

		public FixedNativeList<float3> boneSclList;

		public FixedNativeList<int> boneParentIndexList;

		public FixedNativeList<float3> basePosList;

		public FixedNativeList<quaternion> baseRotList;

		public FixedTransformAccessArray restoreBoneList;

		public FixedNativeList<float3> restoreBoneLocalPosList;

		public FixedNativeList<quaternion> restoreBoneLocalRotList;

		public FixedTransformAccessArray writeBoneList;

		public FixedNativeList<int> writeBoneIndexList;

		public ExNativeMultiHashMap<int, int> writeBoneParticleIndexMap;

		private Dictionary<int, int> boneToWriteIndexDict;

		public FixedNativeList<float3> writeBonePosList;

		public FixedNativeList<quaternion> writeBoneRotList;

		public bool hasBoneChanged { get; private set; }

		public int RestoreBoneCount
		{
			get
			{
				return 0;
			}
		}

		public int ReadBoneCount
		{
			get
			{
				return 0;
			}
		}

		public int WriteBoneCount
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

		public int AddRestoreBone(Transform target, float3 lpos, quaternion lrot)
		{
			return 0;
		}

		public void RemoveRestoreBone(int restoreBoneIndex)
		{
		}

		public int AddBone(Transform target, int pindex = -1, bool addParent = false)
		{
			return 0;
		}

		public bool RemoveBone(int boneIndex, int pindex = -1)
		{
			return false;
		}

		public void ResetFuturePrediction(int boneIndex)
		{
		}

		public void ResetBoneFromTransform()
		{
		}

		public void ReadBoneFromTransform()
		{
		}

		public void ConvertWorldToLocal()
		{
		}

		public void WriteBoneToTransform(int bufferIndex)
		{
		}

		public void CopyBoneBuffer()
		{
		}
	}
}
