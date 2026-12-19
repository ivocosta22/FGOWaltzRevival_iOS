using UnityEngine;

namespace MagicaCloth
{
	public class MagicaDirectionalWind : WindComponent
	{
		[SerializeField]
		private float main;

		[SerializeField]
		private float turbulence;

		private float oldMain;

		private float oldTurbulence;

		public float Main
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Turbulence
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Vector3 MainDirection
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 CurrentDirection
		{
			get
			{
				return default(Vector3);
			}
		}

		protected override void CreateWind()
		{
		}

		protected override void OnUpdate()
		{
		}
	}
}
