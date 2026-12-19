using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class MagicaAvatarParts : MonoBehaviour, IDataVerify
	{
		private MagicaAvatar parentAvatar;

		private Dictionary<string, Transform> boneDict;

		public MagicaAvatar ParentAvatar
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool HasParent
		{
			get
			{
				return false;
			}
		}

		public int PartsId
		{
			get
			{
				return 0;
			}
		}

		private void OnDestroy()
		{
		}

		public void Dispose()
		{
		}

		public List<Transform> CheckOverlappingTransform()
		{
			return null;
		}

		public Dictionary<string, Transform> GetBoneDict()
		{
			return null;
		}

		public int GetVersion()
		{
			return 0;
		}

		public void CreateVerifyData()
		{
		}

		public Define.Error VerifyData()
		{
			return Define.Error.None;
		}

		public string GetInformation()
		{
			return null;
		}
	}
}
