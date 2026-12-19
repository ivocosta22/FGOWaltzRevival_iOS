using System;
using OneLine;
using UnityEngine;

namespace Dress.Scenes.Home
{
	[Serializable]
	public class MeetCondition
	{
		[SerializeField]
		public string label;

		[SerializeField]
		public int no;

		[SerializeField]
		[OneLine]
		public MeetConditionTimezone timezone;

		[SerializeField]
		public MeetConditionDayOfWeek dayofweek;

		[SerializeField]
		public MeetConditionStyle style;

		[SerializeField]
		public bool birthday;

		[SerializeField]
		public bool tutorial;

		[SerializeField]
		public bool exhibition;

		[SerializeField]
		public string dress;
	}
}
