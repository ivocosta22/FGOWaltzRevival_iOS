using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[Serializable]
	public abstract class ShareDataObject : ScriptableObject, IDataVerify, IDataHash
	{
		[SerializeField]
		protected int dataHash;

		[SerializeField]
		protected int dataVersion;

		public int SaveDataHash
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int SaveDataVersion
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public abstract int GetDataHash();

		public abstract int GetVersion();

		public abstract Define.Error VerifyData();

		public virtual void CreateVerifyData()
		{
		}

		public virtual string GetInformation()
		{
			return null;
		}

		public static T CreateShareData<T>(string dataName) where T : ShareDataObject
		{
			return null;
		}

		public static bool RemoveNullAndDuplication<T>(List<T> data)
		{
			return false;
		}

		public static T Clone<T>(T source) where T : ShareDataObject
		{
			return null;
		}
	}
}
