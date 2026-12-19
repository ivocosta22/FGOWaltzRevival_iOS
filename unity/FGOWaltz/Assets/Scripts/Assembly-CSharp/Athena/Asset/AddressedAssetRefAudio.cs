using System;
using UnityEngine;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRefAudio : AddressedAssetRefT<AudioClip>
	{
		public AddressedAssetRefAudio(string guid)
			: base((string)null)
		{
		}
	}
}
