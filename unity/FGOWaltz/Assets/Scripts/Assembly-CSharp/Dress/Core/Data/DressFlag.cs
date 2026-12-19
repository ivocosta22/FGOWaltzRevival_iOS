using System;

namespace Dress.Core.Data
{
	[Serializable]
	public class DressFlag
	{
		public string id;

		public bool favoriteUsed;

		public int[] questUsed;

		public bool IsFavoriteUsed
		{
			get
			{
				return false;
			}
		}

		private void InitializeData()
		{
		}

		public bool IsQuestUsed(int questId, int slot)
		{
			return false;
		}

		public void SetQuestUsed(int questId, int slot)
		{
		}
	}
}
