using OneLine;
using UnityEngine;

namespace Dress.Character
{
	[CreateAssetMenu]
	public class CharacterGlobalSetting : ScriptableObject
	{
		[Separator]
		[SerializeField]
		public float[] heightDiffs;

		[SerializeField]
		private Vector3 dofAdjust;

		[Separator]
		[SerializeField]
		public EyeLookAt.EyeAdjustData eyeLookAtOuter;

		[SerializeField]
		public EyeLookAt.EyeAdjustData eyeLookAtInner;

		[SerializeField]
		public EyeLookAt.EyeAdjustData eyeLookAtUp;

		[SerializeField]
		public EyeLookAt.EyeAdjustData eyeLookAtDown;

		[SerializeField]
		public float ikHeadWeight;

		[Separator]
		[SerializeField]
		public EyeLookAt.EyeAdjustData homeEyeLookAtOuter;

		[SerializeField]
		public EyeLookAt.EyeAdjustData homeEyeLookAtInner;

		[SerializeField]
		public EyeLookAt.EyeAdjustData homeEyeLookAtUp;

		[SerializeField]
		public EyeLookAt.EyeAdjustData homeEyeLookAtDown;

		[SerializeField]
		public float homeIkHeadWeight;

		public Vector3 DofAdjust
		{
			get
			{
				return default(Vector3);
			}
		}
	}
}
