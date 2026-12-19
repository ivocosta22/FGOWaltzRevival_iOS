using System;
using UnityEngine;

namespace Dress.Scenes.Dance.Model
{
	[Serializable]
	public class Beat
	{
		[SerializeField]
		private float value;

		public float Value
		{
			get
			{
				return value;
			}
		}

		public int Frame(DanceSetting setting)
		{
			return 0;
		}
	}
}
