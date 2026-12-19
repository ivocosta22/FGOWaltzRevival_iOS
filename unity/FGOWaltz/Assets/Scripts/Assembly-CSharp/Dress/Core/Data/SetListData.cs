using System;

namespace Dress.Core.Data
{
	[Serializable]
	public class SetListData
	{
		public QuestStatus Status;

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

		public void Open()
		{
		}
	}
}
