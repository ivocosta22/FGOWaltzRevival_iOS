using System;
using UnityEngine.ResourceManagement;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Athena.Asset.Loader
{
	[Serializable]
	public class AthenaAssetBundleRequestOptions : AssetBundleRequestOptions
	{
		public override long ComputeSize(IResourceLocation location, ResourceManager resourceManager)
		{
			return 0L;
		}
	}
}
