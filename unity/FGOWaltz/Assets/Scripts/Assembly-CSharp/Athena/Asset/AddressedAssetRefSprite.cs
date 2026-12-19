using System;
using UnityEngine;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRefSprite : AddressedAssetRefT<Sprite>
	{
		public AddressedAssetRefSprite(string guid)
			: base((string)null)
		{
		}

		public override bool ValidateAsset(string path)
		{
			return false;
		}
	}
}
