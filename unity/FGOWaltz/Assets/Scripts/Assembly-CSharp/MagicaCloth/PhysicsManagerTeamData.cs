using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class PhysicsManagerTeamData : PhysicsManagerAccess
	{
		public enum ForceMode
		{
			None = 0,
			VelocityAdd = 1,
			VelocityChange = 2,
			VelocityAddWithoutMass = 10,
			VelocityChangeWithoutMass = 11
		}

		[StructLayout((LayoutKind)0, Size = 172)]
		public struct TeamData
		{
			public ChunkData particleChunk;

			public uint flag;

			public float friction;

			public float selfCollisionRange;

			public int boneIndex;

			public int directionalDampingBoneIndex;

			public float3 directionalDampingLocalDir;

			public float time;

			public float addTime;

			public float timeScale;

			public float nowTime;

			public float startTime;

			public int updateCount;

			public int runCount;

			public float blendRatio;

			public float3 externalForce;

			public float forceMassInfluence;

			public float forceWindInfluence;

			public float forceWindRandomScale;

			public ForceMode forceMode;

			public float3 impactForce;

			public int restoreDistanceGroupIndex;

			public int triangleBendGroupIndex;

			public int clampDistanceGroupIndex;

			public int clampPositionGroupIndex;

			public int clampRotationGroupIndex;

			public int restoreRotationGroupIndex;

			public int adjustRotationGroupIndex;

			public int springGroupIndex;

			public int volumeGroupIndex;

			public int airLineGroupIndex;

			public int lineWorkerGroupIndex;

			public int selfCollisionGroupIndex;

			public int edgeCollisionGroupIndex;

			public bool IsActive()
			{
				return false;
			}

			public bool IsUpdate()
			{
				return false;
			}

			public bool IsRunning()
			{
				return false;
			}

			public bool IsInterpolate()
			{
				return false;
			}

			public bool IsFlag(uint flag)
			{
				return false;
			}

			public void SetFlag(uint flag, bool sw)
			{
			}

			public bool IsReset()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)0, Size = 128)]
		public struct WorldInfluence
		{
			public CurveParam moveInfluence;

			public CurveParam rotInfluence;

			public float3 nowPosition;

			public float3 oldPosition;

			public float3 moveOffset;

			public quaternion nowRotation;

			public quaternion oldRotation;

			public quaternion rotationOffset;

			public int resetTeleport;

			public float teleportDistance;

			public float teleportRotation;
		}

		[BurstCompile]
		private struct PreProcessTeamDataJob : IJobParallelFor
		{
			public float dtime;

			public float updateDeltaTime;

			public float globalTimeScale;

			public int maxUpdateCount;

			public float unityTimeScale;

			public float elapsedTime;

			public NativeArray<TeamData> teamData;

			public NativeArray<WorldInfluence> teamWorldInfluenceList;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			[ReadOnly]
			public NativeArray<PhysicsManagerWindData.WindData> windData;

			[ReadOnly]
			public int directionalWindId;

			public void Execute(int teamId)
			{
			}

			private void Wind(ref TeamData tdata, float3 pos)
			{
			}
		}

		[BurstCompile]
		private struct PostProcessTeamDataJob : IJobParallelFor
		{
			public NativeArray<TeamData> teamData;

			public NativeArray<WorldInfluence> teamWorldInfluenceList;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct UpdateTeamUpdateCountJob : IJobParallelFor
		{
			public NativeArray<TeamData> teamData;

			public void Execute(int index)
			{
			}
		}

		public const uint Flag_Enable = 1u;

		public const uint Flag_Interpolate = 2u;

		public const uint Flag_FixedNonRotation = 4u;

		public const uint Flag_DirectionalDamping = 8u;

		public const uint Flag_IgnoreClampPositionVelocity = 16u;

		public const uint Flag_Reset_WorldInfluence = 65536u;

		public const uint Flag_Reset_Position = 131072u;

		public const uint Flag_Collision_KeepShape = 262144u;

		public FixedNativeList<TeamData> teamDataList;

		public FixedNativeList<CurveParam> teamMassList;

		public FixedNativeList<CurveParam> teamGravityList;

		public FixedNativeList<CurveParam> teamDragList;

		public FixedNativeList<CurveParam> teamMaxVelocityList;

		public FixedNativeList<CurveParam> teamDirectionalDampingList;

		public FixedNativeList<WorldInfluence> teamWorldInfluenceList;

		public ExNativeMultiHashMap<int, int> colliderMap;

		private Dictionary<int, PhysicsTeam> teamComponentDict;

		private int activeTeamCount;

		public int TeamCount
		{
			get
			{
				return 0;
			}
		}

		public int TeamLength
		{
			get
			{
				return 0;
			}
		}

		public int ActiveTeamCount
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

		public override void Create()
		{
		}

		public override void Dispose()
		{
		}

		public int CreateTeam(PhysicsTeam team, uint flag)
		{
			return 0;
		}

		public void RemoveTeam(int teamId)
		{
		}

		public void SetEnable(int teamId, bool sw)
		{
		}

		public bool IsValid(int teamId)
		{
			return false;
		}

		public bool IsActive(int teamId)
		{
			return false;
		}

		public void SetFlag(int teamId, uint flag, bool sw)
		{
		}

		public void SetParticleChunk(int teamId, ChunkData chunk)
		{
		}

		public void SetFriction(int teamId, float friction)
		{
		}

		public void SetMass(int teamId, BezierParam mass)
		{
		}

		public void SetGravity(int teamId, BezierParam gravity)
		{
		}

		public void SetDirectionalDamping(int teamId, BezierParam directionalDamping)
		{
		}

		public void SetDrag(int teamId, BezierParam drag)
		{
		}

		public void SetMaxVelocity(int teamId, BezierParam maxVelocity)
		{
		}

		public void SetExternalForce(int teamId, float massInfluence, float windInfluence, float windRandomScale)
		{
		}

		public void SetWorldInfluence(int teamId, BezierParam moveInfluence, BezierParam rotInfluence, bool resetTeleport, float teleportDistance, float teleportRotation)
		{
		}

		public void SetSelfCollisionRange(int teamId, float range)
		{
		}

		public void SetBoneIndex(int teamId, int boneIndex)
		{
		}

		public void SetDirectionalDampingBoneIndex(int teamId, bool sw, int boneIndex, float3 upDir)
		{
		}

		public void AddCollider(int teamId, int particleIndex)
		{
		}

		public void RemoveCollider(int teamId, int particleIndex)
		{
		}

		public void RemoveCollider(int teamId)
		{
		}

		public void ResetFuturePredictionCollidere(int teamId)
		{
		}

		public void SetTimeScale(int teamId, float timeScale)
		{
		}

		public float GetTimeScale(int teamId)
		{
			return 0f;
		}

		public void SetBlendRatio(int teamId, float blendRatio)
		{
		}

		public float GetBlendRatio(int teamId)
		{
			return 0f;
		}

		public void SetImpactForce(int teamId, float3 force, ForceMode mode)
		{
		}

		public void PreUpdateTeamAlways()
		{
		}

		public int CalcMaxUpdateCount(int ups, float dtime, float updateDeltaTime)
		{
			return 0;
		}

		public void PreUpdateTeamData(float dtime, float updateDeltaTime, int ups, int maxUpdateCount)
		{
		}

		public void PostUpdateTeamData()
		{
		}

		public void UpdateTeamUpdateCount()
		{
		}
	}
}
