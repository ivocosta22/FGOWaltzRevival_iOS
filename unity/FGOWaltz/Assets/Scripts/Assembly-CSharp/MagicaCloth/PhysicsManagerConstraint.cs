using Unity.Jobs;

namespace MagicaCloth
{
	public abstract class PhysicsManagerConstraint
	{
		public int iteration;

		public MagicaPhysicsManager Manager { get; set; }

		public void Init(MagicaPhysicsManager manager)
		{
		}

		public abstract void Create();

		public abstract void RemoveTeam(int teamId);

		public abstract void Release();

		public virtual int GetIterationCount()
		{
			return 0;
		}

		public abstract JobHandle SolverConstraint(float dtime, float updatePower, int iteration, JobHandle jobHandle);
	}
}
