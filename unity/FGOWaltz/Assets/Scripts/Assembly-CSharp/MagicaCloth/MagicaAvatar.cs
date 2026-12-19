using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class MagicaAvatar : CoreComponent
	{
		private const int DATA_VERSION = 1;

		[SerializeField]
		private bool dataReset;

		private MagicaAvatarRuntime runtime;

		public bool DataReset
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public MagicaAvatarRuntime Runtime
		{
			get
			{
				return null;
			}
		}

		public int AttachAvatarParts(GameObject avatarPartsPrefab, Action<GameObject> instanceAction = null)
		{
			return 0;
		}

		public void DetachAvatarParts(int partsId)
		{
		}

		public void DetachAvatarParts(GameObject avatarPartsObject)
		{
		}

		public void DetachAvatarParts(MagicaAvatarParts parts)
		{
		}

		public override int GetDataHash()
		{
			return 0;
		}

		private void Reset()
		{
		}

		private void OnValidate()
		{
		}

		protected override void OnInit()
		{
		}

		protected override void OnDispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnActive()
		{
		}

		protected override void OnInactive()
		{
		}

		public override int GetVersion()
		{
			return 0;
		}

		public override void CreateVerifyData()
		{
		}

		public override Define.Error VerifyData()
		{
			return Define.Error.None;
		}

		public override string GetInformation()
		{
			return null;
		}

		public override List<ShareDataObject> GetAllShareDataObject()
		{
			return null;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			return null;
		}
	}
}
