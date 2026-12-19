using System;
using UnityEngine;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRefGameObject : AddressedAssetRefT<GameObject>
	{
		public AddressedAssetRefGameObject(string guid)
			: base((string)null)
		{
		}
	}
}
