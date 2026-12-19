using System;
using UnityEngine.U2D;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRefSpriteAtlas : AddressedAssetRefT<SpriteAtlas>
	{
		public AddressedAssetRefSpriteAtlas(string guid)
			: base((string)null)
		{
		}
	}
}
