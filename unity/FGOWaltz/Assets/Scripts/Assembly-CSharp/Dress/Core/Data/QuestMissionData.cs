using System;
using System.Runtime.InteropServices;

namespace Dress.Core.Data
{
	[Serializable]
	public class QuestMissionData
	{
		[Serializable]
		[StructLayout((LayoutKind)0, Size = 8)]
		public struct Mission
		{
			public int Border;

			public int Reward;
		}

		public MissionType Type;

		public Mission[] Missions;

		public int ExBorder;
	}
}
