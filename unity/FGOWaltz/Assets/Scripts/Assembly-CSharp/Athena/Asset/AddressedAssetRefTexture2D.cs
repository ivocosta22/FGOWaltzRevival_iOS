using System;
using UnityEngine;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRefTexture2D : AddressedAssetRefT<Texture2D>
	{
		public AddressedAssetRefTexture2D(string guid)
			: base((string)null)
		{
		}
	}
}
