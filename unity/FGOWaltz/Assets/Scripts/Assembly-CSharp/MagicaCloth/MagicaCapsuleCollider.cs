using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	public class MagicaCapsuleCollider : ColliderComponent
	{
		public enum Axis
		{
			X = 0,
			Y = 1,
			Z = 2
		}

		[SerializeField]
		public Axis axis;

		[SerializeField]
		public float length;

		[SerializeField]
		public float startRadius;

		[SerializeField]
		public float endRadius;

		public Axis AxisMode
		{
			get
			{
				return Axis.X;
			}
			set
			{
			}
		}

		public float Length
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float StartRadius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float EndRadius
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

		private uint GetCapsuleFlag()
		{
			return 0u;
		}

		public Vector3 GetLocalDir()
		{
			return default(Vector3);
		}

		public Vector3 GetLocalUp()
		{
			return default(Vector3);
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
