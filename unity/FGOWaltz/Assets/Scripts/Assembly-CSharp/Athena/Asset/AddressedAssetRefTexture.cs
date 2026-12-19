using System;
using UnityEngine;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRefTexture : AddressedAssetRefT<Texture>
	{
		public AddressedAssetRefTexture(string guid)
			: base((string)null)
		{
		}
	}
}
