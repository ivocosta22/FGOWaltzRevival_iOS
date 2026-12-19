using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine.Profiling;

namespace MagicaCloth
{
	public class PhysicsManagerCompute : PhysicsManagerAccess
	{
		[BurstCompile]
		private struct ForceAndVelocityJob : IJobParallelFor
		{
			public float updateDeltaTime;

			public float updatePower;

			public int loopIndex;

			public int frictionIndex;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<CurveParam> teamMassList;

			[ReadOnly]
			public NativeArray<CurveParam> teamGravityList;

			[ReadOnly]
			public NativeArray<CurveParam> teamDragList;

			[ReadOnly]
			public NativeArray<CurveParam> teamMaxVelocityList;

			[ReadOnly]
			public NativeArray<CurveParam> teamDirectionalDampingList;

			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[WriteOnly]
			public NativeArray<float3> nextPosList;

			[WriteOnly]
			public NativeArray<quaternion> nextRotList;

			public NativeArray<float4> frictionList;

			public NativeArray<float3> posList;

			public NativeArray<quaternion> rotList;

			public NativeArray<float3> velocityList;

			public NativeArray<float3> oldPosList;

			public NativeArray<quaternion> oldRotList;

			[WriteOnly]
			public NativeArray<float3> oldSlowPosList;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct FixPositionJob : IJobParallelFor
		{
			public float updatePower;

			public float updateDeltaTime;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<quaternion> nextRotList;

			[ReadOnly]
			public NativeArray<float4> frictionList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			public NativeArray<float3> velocityList;

			[WriteOnly]
			public NativeArray<quaternion> rotList;

			public NativeArray<float3> oldPosList;

			public NativeArray<quaternion> oldRotList;

			public NativeArray<float3> oldSlowPosList;

			public NativeArray<float3> posList;

			public void Execute(int index)
			{
			}
		}

		[BurstCompile]
		private struct PostUpdatePhysicsJob : IJobParallelFor
		{
			public float updateIntervalTime;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<float3> velocityList;

			public NativeArray<float3> oldPosList;

			public NativeArray<quaternion> oldRotList;

			[WriteOnly]
			public NativeArray<float3> posList;

			[WriteOnly]
			public NativeArray<quaternion> rotList;

			public NativeArray<float3> oldSlowPosList;

			public void Execute(int index)
			{
			}
		}

		private int solverIteration;

		private List<PhysicsManagerConstraint> constraints;

		private List<PhysicsManagerWorker> workers;

		private JobHandle jobHandle;

		private bool runMasterJob;

		private int swapIndex;

		public ClampPositionConstraint ClampPosition { get; private set; }

		public ClampDistanceConstraint ClampDistance { get; private set; }

		public ClampRotationConstraint ClampRotation { get; private set; }

		public SpringConstraint Spring { get; private set; }

		public RestoreDistanceConstraint RestoreDistance { get; private set; }

		public RestoreRotationConstraint RestoreRotation { get; private set; }

		public TriangleBendConstraint TriangleBend { get; private set; }

		public ColliderCollisionConstraint Collision { get; private set; }

		public RenderMeshWorker RenderMeshWorker { get; private set; }

		public VirtualMeshWorker VirtualMeshWorker { get; private set; }

		public MeshParticleWorker MeshParticleWorker { get; private set; }

		public SpringMeshWorker SpringMeshWorker { get; private set; }

		public AdjustRotationWorker AdjustRotationWorker { get; private set; }

		public LineWorker LineWorker { get; private set; }

		public CustomSampler SamplerWriteMesh { get; set; }

		public JobHandle MasterJob
		{
			get
			{
				return default(JobHandle);
			}
			set
			{
			}
		}

		public int SwapIndex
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

		public void RemoveTeam(int teamId)
		{
		}

		public void UpdateRestoreBone()
		{
		}

		public void UpdateReadBone()
		{
		}

		public void UpdateTeamAlways()
		{
		}

		public void UpdateStartSimulation(UpdateTimeManager update)
		{
		}

		public void UpdateCompleteSimulation()
		{
		}

		public void UpdateWriteBone()
		{
		}

		public void UpdateWriteMesh()
		{
		}

		public void UpdateReadWriteBone()
		{
		}

		public void UpdateSyncBuffer()
		{
		}

		public void UpdateSwapBuffer()
		{
		}

		public void InitJob()
		{
		}

		public void ScheduleJob()
		{
		}

		public void CompleteJob()
		{
		}

		private void UpdatePhysics(int updateCount, int loopIndex, float updatePower, float updateDeltaTime)
		{
		}

		private void PostUpdatePhysics(float updateIntervalTime)
		{
		}

		private void WarmupWorker()
		{
		}
	}
}
