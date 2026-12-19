using System;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class PhysicsManagerParticleData : PhysicsManagerAccess
	{
		[StructLayout((LayoutKind)0, Size = 4)]
		public struct ParticleFlag
		{
			public uint flag;

			public ParticleFlag(params uint[] flags)
			{
				flag = 0u;
			}

			public bool IsFlag(uint flag)
			{
				return false;
			}

			public void SetFlag(uint flag, bool sw)
			{
			}

			public bool IsValid()
			{
				return false;
			}

			public void SetEnable(bool sw)
			{
			}

			public bool IsFixed()
			{
				return false;
			}

			public bool IsKinematic()
			{
				return false;
			}

			public bool IsCollision()
			{
				return false;
			}

			public bool IsHold()
			{
				return false;
			}

			public bool IsCollider()
			{
				return false;
			}

			public bool IsReadTransform()
			{
				return false;
			}

			public bool IsWriteTransform()
			{
				return false;
			}

			public bool IsRestoreTransform()
			{
				return false;
			}

			public bool IsReadSclTransform()
			{
				return false;
			}

			public bool IsParentTransform()
			{
				return false;
			}
		}

		[BurstCompile]
		private struct CopyBoneToParticleJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamData;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.WorldInfluence> teamWorldInfluenceList;

			[ReadOnly]
			public NativeArray<ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<int> transformIndexList;

			[ReadOnly]
			public NativeArray<float3> localPosList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			public NativeArray<float3> posList;

			public NativeArray<float3> oldPosList;

			public NativeArray<float3> oldSlowPosList;

			[WriteOnly]
			public NativeArray<quaternion> rotList;

			[WriteOnly]
			public NativeArray<float3> basePosList;

			[WriteOnly]
			public NativeArray<quaternion> baseRotList;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct ResetParticleJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamData;

			public NativeArray<ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[WriteOnly]
			public NativeArray<float3> posList;

			[WriteOnly]
			public NativeArray<quaternion> rotList;

			[WriteOnly]
			public NativeArray<float3> oldPosList;

			[WriteOnly]
			public NativeArray<quaternion> oldRotList;

			[WriteOnly]
			public NativeArray<float3> oldSlowPosList;

			[WriteOnly]
			public NativeArray<float3> velocityList;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct CopyParticleToBoneJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> posList;

			[ReadOnly]
			public NativeArray<quaternion> rotList;

			[ReadOnly]
			public NativeMultiHashMap<int, int> transformParticleIndexMap;

			[ReadOnly]
			public NativeArray<int> writeBoneIndexList;

			[NativeDisableParallelForRestriction]
			[WriteOnly]
			public NativeArray<float3> bonePosList;

			[NativeDisableParallelForRestriction]
			[WriteOnly]
			public NativeArray<quaternion> boneRotList;

			public void Execute(int index)
			{
			}
		}

		public const uint Flag_Enable = 1u;

		public const uint Flag_Kinematic = 2u;

		public const uint Flag_Hold = 4u;

		public const uint Flag_Collision = 8u;

		public const uint Flag_Collider = 16u;

		public const uint Flag_Plane = 32u;

		public const uint Flag_CapsuleX = 64u;

		public const uint Flag_CapsuleY = 128u;

		public const uint Flag_CapsuleZ = 256u;

		public const uint Flag_Box = 512u;

		public const uint Flag_Transform_Read_Pos = 4096u;

		public const uint Flag_Transform_Read_Rot = 8192u;

		public const uint Flag_Transform_Read_Base = 16384u;

		public const uint Flag_Transform_Read_Local = 32768u;

		public const uint Flag_Transform_Read_Scl = 65536u;

		public const uint Flag_Transform_Write = 131072u;

		public const uint Flag_Transform_Restore = 262144u;

		public const uint Flag_Transform_Parent = 524288u;

		public const uint Flag_Step_Update = 16777216u;

		public const uint Flag_Reset_Position = 33554432u;

		public FixedChunkNativeArray<ParticleFlag> flagList;

		public FixedChunkNativeArray<int> teamIdList;

		public FixedChunkNativeArray<float3> posList;

		public FixedChunkNativeArray<quaternion> rotList;

		public FixedChunkNativeArray<float3> oldPosList;

		public FixedChunkNativeArray<quaternion> oldRotList;

		public FixedChunkNativeArray<float3> oldSlowPosList;

		public FixedChunkNativeArray<float3> localPosList;

		public FixedChunkNativeArray<float3> basePosList;

		public FixedChunkNativeArray<quaternion> baseRotList;

		public FixedChunkNativeArray<float> depthList;

		public FixedChunkNativeArray<float> radiusList;

		public FixedChunkNativeArray<int> restoreTransformIndexList;

		public FixedChunkNativeArray<int> transformIndexList;

		public FixedChunkNativeArray<float4> frictionList;

		public int frictionIndex;

		public FixedChunkNativeArray<float3> velocityList;

		private FixedChunkNativeArray<float3> nextPos0List;

		private FixedChunkNativeArray<float3> nextPos1List;

		private int nextPosSwitch;

		private FixedChunkNativeArray<quaternion> nextRot0List;

		private FixedChunkNativeArray<quaternion> nextRot1List;

		private int nextRotSwitch;

		private int colliderCount;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public int ColliderCount
		{
			get
			{
				return 0;
			}
		}

		public FixedChunkNativeArray<float3> InNextPosList
		{
			get
			{
				return null;
			}
		}

		public FixedChunkNativeArray<float3> OutNextPosList
		{
			get
			{
				return null;
			}
		}

		public FixedChunkNativeArray<quaternion> InNextRotList
		{
			get
			{
				return null;
			}
		}

		public FixedChunkNativeArray<quaternion> OutNextRotList
		{
			get
			{
				return null;
			}
		}

		public override void Create()
		{
		}

		public override void Dispose()
		{
		}

		public ChunkData CreateParticle(uint flag, int team, float3 wpos, quaternion wrot, float depth, float radius, float3 targetLocalPos)
		{
			return default(ChunkData);
		}

		public ChunkData CreateParticle(int team, int count, Func<int, uint> funcFlag, Func<int, float3> funcWpos, Func<int, quaternion> funcWrot, Func<int, float> funcDepth, Func<int, float> funcRadius, Func<int, float3> funcTargetLocalPos)
		{
			return default(ChunkData);
		}

		public void RemoveParticle(ChunkData c)
		{
		}

		public void SetEnable(ChunkData c, bool sw, Func<int, Transform> funcTarget, Func<int, float3> funcLpos, Func<int, quaternion> funcLrot)
		{
		}

		public void SetRadius(int index, float radius)
		{
		}

		public void SetLocalPos(int index, Vector3 lpos)
		{
		}

		public void SetCollision(int index, bool sw)
		{
		}

		public bool IsValid(int index)
		{
			return false;
		}

		public int GetTeamId(int index)
		{
			return 0;
		}

		public void ResetFuturePredictionTransform(int index)
		{
		}

		public void ResetFuturePredictionTransform(ChunkData c)
		{
		}

		public void SwitchingNextPosList()
		{
		}

		public void SwitchingNextRotList()
		{
		}

		public void UpdateBoneToParticle()
		{
		}

		public void UpdateResetParticle()
		{
		}

		public bool UpdateParticleToBone()
		{
			return false;
		}
	}
}
