using System;

namespace Dress.Core.Data
{
	[Serializable]
	public class QuestSaveData
	{
		public SetListData[] SetListDatas;

		public QuestData[] QuestDatas;

		public float ExScrollPosition;

		public bool IsPrologueClear
		{
			get
			{
				return false;
			}
		}

		public bool IsActiveExhibition
		{
			get
			{
				return false;
			}
		}

		public bool IsEpilogueClear
		{
			get
			{
				return false;
			}
		}

		public bool IsActiveServantSelect
		{
			get
			{
				return false;
			}
		}

		public float ExhibitionUnlockRatio
		{
			get
			{
				return 0f;
			}
		}

		public SetListData GetSetList(SetListId id)
		{
			return null;
		}

		public void NewSetList(SetListId id)
		{
		}

		public QuestData GetQuest(int id)
		{
			return null;
		}

		public void NewQuest(int id)
		{
		}

		public bool IsCleared(int id)
		{
			return false;
		}

		public bool IsClosed(int id)
		{
			return false;
		}

		public void InitializeExhibitionQuest()
		{
		}

		public void CountExhibitionUnlock(int questId, out int unlocked, out int total, bool excludeServantSelect = true)
		{
			unlocked = default(int);
			total = default(int);
		}

		public void CountTotalExhibitionUnlock(out int unlocked, out int total)
		{
			unlocked = default(int);
			total = default(int);
		}
	}
}
