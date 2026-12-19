using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	public class MagicaSphereCollider : ColliderComponent
	{
		[SerializeField]
		public float radius;

		public float Radius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void OnValidate()
		{
		}

		public override int GetDataHash()
		{
			return 0;
		}

		protected override ChunkData CreateColliderParticleReal(int teamId)
		{
			return default(ChunkData);
		}

		public float GetScale()
		{
			return 0f;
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
