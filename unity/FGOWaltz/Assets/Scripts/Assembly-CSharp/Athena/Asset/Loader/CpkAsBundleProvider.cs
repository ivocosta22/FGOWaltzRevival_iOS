using System;
using System.ComponentModel;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Athena.Asset.Loader
{
	[DisplayName]
	public class CpkAsBundleProvider : ResourceProviderBase
	{
		public override void Provide(ProvideHandle providerInterface)
		{
		}

		public override Type GetDefaultType(IResourceLocation location)
		{
			return null;
		}

		public override bool CanProvide(Type t, IResourceLocation location)
		{
			return false;
		}

		public override void Release(IResourceLocation location, object asset)
		{
		}
	}
}
