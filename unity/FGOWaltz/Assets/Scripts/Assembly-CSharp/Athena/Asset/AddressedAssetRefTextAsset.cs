using System;
using UnityEngine;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRefTextAsset : AddressedAssetRefT<TextAsset>
	{
		public AddressedAssetRefTextAsset(string guid)
			: base((string)null)
		{
		}
	}
}
