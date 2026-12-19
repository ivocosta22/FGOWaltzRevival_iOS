using System;
using UnityEngine;

namespace Dress.Map.MapEffect
{
	public class MapTrigger : MonoBehaviour
	{
		[Serializable]
		private class TargetInfo
		{
			public MapGimmick gimmick;

			public Animator animator;
		}

		[SerializeField]
		private TargetInfo[] targets;

		private readonly int AidStart;

		private void Start()
		{
		}

		public void OnStart()
		{
		}

		public void SetPause(bool pause)
		{
		}
	}
}
