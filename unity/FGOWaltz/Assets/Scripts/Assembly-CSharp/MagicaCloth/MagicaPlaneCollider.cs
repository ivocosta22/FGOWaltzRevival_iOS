using UnityEngine;

namespace MagicaCloth
{
	public class MagicaPlaneCollider : ColliderComponent
	{
		protected override ChunkData CreateColliderParticleReal(int teamId)
		{
			return default(ChunkData);
		}

		public override bool CalcNearPoint(Vector3 pos, out Vector3 p, out Vector3 dir, out Vector3 d)
		{
			p = default(Vector3);
			dir = default(Vector3);
			d = default(Vector3);
			return false;
		}
	}
}
