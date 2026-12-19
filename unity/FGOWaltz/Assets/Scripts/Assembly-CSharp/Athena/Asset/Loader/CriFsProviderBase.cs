using System;
using System.Collections.Generic;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Athena.Asset.Loader
{
	public abstract class CriFsProviderBase : ResourceProviderBase
	{
		protected Dictionary<int, uint> hashBindIdDic;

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

		public virtual void AddBinderId(CriFsBinder binder, uint bindId)
		{
		}

		public override void Release(IResourceLocation location, object asset)
		{
		}
	}
}
