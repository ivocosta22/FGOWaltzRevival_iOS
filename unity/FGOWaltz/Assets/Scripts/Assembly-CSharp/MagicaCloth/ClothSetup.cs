using System;

namespace MagicaCloth
{
	public class ClothSetup
	{
		private int teamBoneIndex;

		private int teamDirectionalDampingBoneIndex;

		private float distanceBlendRatio;

		public float DistanceBlendRatio
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void ClothInit(PhysicsTeam team, MeshData meshData, ClothData clothData, ClothParams param, Func<int, uint> funcUserFlag)
		{
		}

		public void ClothDispose(PhysicsTeam team)
		{
		}

		public void ClothActive(PhysicsTeam team, ClothParams param, ClothData clothData)
		{
		}

		public void ClothInactive(PhysicsTeam team)
		{
		}

		public void ChangeData(PhysicsTeam team, ClothParams param)
		{
		}
	}
}
