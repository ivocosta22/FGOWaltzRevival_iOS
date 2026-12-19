using System;
using UnityEngine;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRefT<TObject> : AddressedAssetRef
	{
		public AddressedAssetRefT(string guid)
			: base(null)
		{
		}

		public override bool ValidateAsset(UnityEngine.Object obj)
		{
			return false;
		}

		public override bool ValidateAsset(string path)
		{
			return false;
		}
	}
}
