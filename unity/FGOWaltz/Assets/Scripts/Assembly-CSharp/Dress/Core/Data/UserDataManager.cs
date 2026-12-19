namespace Dress.Core.Data
{
	public sealed class UserDataManager
	{
		private MasterProfileData masterProfileData;

		private UserSettingData userSettingData;

		private QuestSaveData questSaveData;

		private UserSaveData userSaveData;

		private UserSaveDataEx userSaveDataEx;

		public bool ChangeDressFlag;

		public bool BirthdayDoneFlag;

		private static UserDataManager instance;

		public MasterProfileData MasterProfile
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UserSettingData UserSetting
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public QuestSaveData QuestData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UserSaveData UserData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UserSaveDataEx UserDataEx
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static UserDataManager Instance
		{
			get
			{
				return null;
			}
		}

		public bool IsMasterProfile()
		{
			return false;
		}

		public void SaveNewMasterProfile()
		{
		}

		public void SaveMasterProfile()
		{
		}

		public void SaveNewUserSetting()
		{
		}

		public void SaveUserSetting()
		{
		}

		public void SaveNewQuestSaveData()
		{
		}

		public void SaveQuestData()
		{
		}

		public void SaveNewUserSaveData()
		{
		}

		public void SaveUserData()
		{
		}

		public string GetDressId()
		{
			return null;
		}

		public void SaveNewUserSaveDataEx()
		{
		}

		public void SaveUserDataEx()
		{
		}

		public void Initialize()
		{
		}

		public void DeleteAll()
		{
		}

		private UserDataManager()
		{
		}
	}
}
