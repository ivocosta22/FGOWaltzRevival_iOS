using System;
using System.Collections.Generic;

namespace Dress.Core.Data
{
	[Serializable]
	public class UserSaveDataEx
	{
		public int PrevQuestId;

		public DressFlag[] DressFlags;

		private Dictionary<string, DressFlag> dressFlagCache;

		public DressFlag GetDressFlag(string actorId)
		{
			return null;
		}

		public static UserSaveDataEx CreateFromJSON(string json)
		{
			return null;
		}

		public string ToJSON()
		{
			return null;
		}
	}
}
