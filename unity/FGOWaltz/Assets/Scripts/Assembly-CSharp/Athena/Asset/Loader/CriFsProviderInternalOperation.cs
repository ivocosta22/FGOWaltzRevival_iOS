using System.Collections;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Athena.Asset.Loader
{
	public class CriFsProviderInternalOperation
	{
		private ProvideHandle m_ProvideHandle;

		private AssetBundleRequest m_RequestOperation;

		private CriFsBinder binder;

		private CriFsProviderBase provider;

		private string assetPath;

		public void Start(ProvideHandle provideHandle, CriFsProviderBase bindProvider)
		{
		}

		public float ProgressCallback()
		{
			return 0f;
		}

		private IEnumerator BindFromAssetPathAsync()
		{
			return null;
		}

		protected void BeginOperation()
		{
		}
	}
}
