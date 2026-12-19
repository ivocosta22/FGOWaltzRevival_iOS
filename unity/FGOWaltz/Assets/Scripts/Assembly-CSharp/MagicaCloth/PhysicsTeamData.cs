using System;
using System.Collections.Generic;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	[Serializable]
	public class PhysicsTeamData : IDataHash
	{
		[SerializeField]
		public List<ColliderComponent> colliderList;

		[SerializeField]
		public float userBlendRatio;

		public int ColliderCount
		{
			get
			{
				return 0;
			}
		}

		public List<ColliderComponent> ColliderList
		{
			get
			{
				return null;
			}
		}

		public float UserBlendRatio
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int GetDataHash()
		{
			return 0;
		}

		public void Init(int teamId)
		{
		}

		public void Dispose(int teamId)
		{
		}

		public void ValidateColliderList()
		{
		}
	}
}
