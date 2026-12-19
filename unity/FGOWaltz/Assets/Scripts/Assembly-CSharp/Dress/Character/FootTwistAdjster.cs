using System;
using UnityEngine;

namespace Dress.Character
{
	public class FootTwistAdjster : MonoBehaviour
	{
		[Serializable]
		public class TwistData
		{
			public Transform transform;

			public Vector3 minLimit;

			public Vector3 maxLimit;

			public Quaternion orgRotation;

			public Quaternion orgInverseRotation;

			public Quaternion diffRotation;

			public Vector3 diffRotVector;

			public TwistData(Transform transform, Vector3 minLimit, Vector3 maxLimit)
			{
			}

			public void LateUpdate()
			{
			}
		}

		public TwistData[] twists;

		public bool pause;

		public void Initialize(Vector3 minLimit, Vector3 maxLimit)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
