using System;
using UnityEngine;

[CreateAssetMenu]
public class AutoIdleSetting : ScriptableObject
{
	[Serializable]
	public class AutoIdleBoneData
	{
		public HumanBodyBones bone;

		public Vector3 position;

		public Vector3 rotation;

		public float period;

		private Transform transform;

		private Vector3 OrgPosition { get; set; }

		private Quaternion OrgRotation { get; set; }

		public void Initialize(Animator animator)
		{
		}

		public void Update(float elapsed, float weight = 1f)
		{
		}
	}

	[Serializable]
	public class AutoIdleData
	{
		[SerializeField]
		private string animStateName;

		[SerializeField]
		public AutoIdleBoneData[] bones;

		private int animStateNameHash;

		public string AnimStateName
		{
			get
			{
				return null;
			}
		}

		public int AnimStateNameHash
		{
			get
			{
				return 0;
			}
		}

		public AutoIdleBoneData[] Bones
		{
			get
			{
				return null;
			}
		}
	}

	[SerializeField]
	private AutoIdleData[] list;

	public AutoIdleData[] GetList()
	{
		return null;
	}
}
