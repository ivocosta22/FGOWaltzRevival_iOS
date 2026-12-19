using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	public abstract class ColliderComponent : ParticleComponent
	{
		[SerializeField]
		public bool isGlobal;

		protected override void OnInit()
		{
		}

		protected override void OnDispose()
		{
		}

		public override int GetDataHash()
		{
			return 0;
		}

		public abstract bool CalcNearPoint(Vector3 pos, out Vector3 p, out Vector3 dir, out Vector3 d);

		public Vector3 CalcLocalPos(Vector3 pos)
		{
			return default(Vector3);
		}

		public Vector3 CalcLocalDir(Vector3 dir)
		{
			return default(Vector3);
		}

		public ChunkData CreateColliderParticle(int teamId)
		{
			return default(ChunkData);
		}

		public void RemoveColliderParticle(int teamId)
		{
		}

		protected abstract ChunkData CreateColliderParticleReal(int teamId);
	}
}
