using System;

namespace Dress.Core.Data
{
	[Serializable]
	public class QuestData
	{
		public QuestStatus Status;

		public AssessmentId Assessment;

		public int[] MissionAchievement;

		public bool FirstClearReward;

		public string[] ActorIdsList;

		public int ActorSet;

		public bool[] CustomizeFactorUnlock;

		public bool[] CustomizeFactorFirstPlayed;

		public ExhibitionSetting Setting;

		public ArraySegment<string> ActorIds
		{
			get
			{
				return default(ArraySegment<string>);
			}
		}

		public bool IsCleared
		{
			get
			{
				return false;
			}
		}

		public bool IsClosed
		{
			get
			{
				return false;
			}
		}

		public string GetActorId(int set, int slot)
		{
			return null;
		}

		public string GetActorId(int slot)
		{
			return null;
		}

		public void SetActorId(int slot, string value)
		{
		}

		public void Open()
		{
		}

		public bool IsActiveDressChange(int slot)
		{
			return false;
		}

		public bool IsActiveRandomDress(int slot)
		{
			return false;
		}

		public void InitializeActorIds(QuestMasterData masterData)
		{
		}

		public QuestData Clone()
		{
			return null;
		}
	}
}
