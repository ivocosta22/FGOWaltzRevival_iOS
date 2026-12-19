using UnityEngine;

namespace MagicaCloth
{
	public class MagicaPhysicsManager : CreateSingleton<MagicaPhysicsManager>
	{
		[SerializeField]
		private UpdateTimeManager updateTime;

		private PhysicsManagerParticleData particle;

		private PhysicsManagerBoneData bone;

		private PhysicsManagerMeshData mesh;

		private PhysicsManagerTeamData team;

		private PhysicsManagerWindData wind;

		private PhysicsManagerCompute compute;

		private bool useDelay;

		public UpdateTimeManager.UpdateCount UpdatePerSeccond
		{
			get
			{
				return (UpdateTimeManager.UpdateCount)0;
			}
			set
			{
			}
		}

		public UpdateTimeManager.UpdateMode UpdateMode
		{
			get
			{
				return UpdateTimeManager.UpdateMode.UnscaledTime;
			}
			set
			{
			}
		}

		public float FuturePredictionRate
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public UpdateTimeManager UpdateTime
		{
			get
			{
				return null;
			}
		}

		public PhysicsManagerParticleData Particle
		{
			get
			{
				return null;
			}
		}

		public PhysicsManagerBoneData Bone
		{
			get
			{
				return null;
			}
		}

		public PhysicsManagerMeshData Mesh
		{
			get
			{
				return null;
			}
		}

		public PhysicsManagerTeamData Team
		{
			get
			{
				return null;
			}
		}

		public PhysicsManagerWindData Wind
		{
			get
			{
				return null;
			}
		}

		public PhysicsManagerCompute Compute
		{
			get
			{
				return null;
			}
		}

		public bool IsDelay
		{
			get
			{
				return false;
			}
		}

		public void SetGlobalTimeScale(float timeScale)
		{
		}

		public float GetGlobalTimeScale()
		{
			return 0f;
		}

		protected override void Awake()
		{
		}

		protected override void InitSingleton()
		{
		}

		protected override void DuplicateDetection(MagicaPhysicsManager duplicate)
		{
		}

		private void OnDestroy()
		{
		}

		private void AfterUpdate()
		{
		}

		private void BeforeLateUpdate()
		{
		}

		private void AfterLateUpdate()
		{
		}

		private void PostLateUpdate()
		{
		}

		private void AfterRendering()
		{
		}

		[RuntimeInitializeOnLoadMethod]
		private static void InitCustomGameLoop()
		{
		}
	}
}
