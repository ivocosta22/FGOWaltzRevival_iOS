using System;

namespace MagicaCloth
{
	public abstract class PhysicsManagerAccess : IDisposable
	{
		protected MagicaPhysicsManager manager;

		protected PhysicsManagerParticleData Particle
		{
			get
			{
				return null;
			}
		}

		protected PhysicsManagerBoneData Bone
		{
			get
			{
				return null;
			}
		}

		protected PhysicsManagerMeshData Mesh
		{
			get
			{
				return null;
			}
		}

		protected PhysicsManagerTeamData Team
		{
			get
			{
				return null;
			}
		}

		protected PhysicsManagerWindData Wind
		{
			get
			{
				return null;
			}
		}

		protected PhysicsManagerCompute Compute
		{
			get
			{
				return null;
			}
		}

		public void SetParent(MagicaPhysicsManager manager)
		{
		}

		public abstract void Create();

		public abstract void Dispose();
	}
}
