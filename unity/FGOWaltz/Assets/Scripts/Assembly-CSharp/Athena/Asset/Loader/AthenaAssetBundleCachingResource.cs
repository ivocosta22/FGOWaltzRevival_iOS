using System.IO;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Athena.Asset.Loader
{
	public class AthenaAssetBundleCachingResource : WebAssetCacherOperationBase, IAssetBundleResource
	{
		private AssetBundle m_AssetBundle;

		private bool crcFailed;

		private static byte[] unityFsHeader;

		public new AssetBundle GetAssetBundle()
		{
			return null;
		}

		public override void Start(ProvideHandle provideHandle)
		{
		}

		protected override void BeginOperation()
		{
		}

		private void LoadFromFileStream(string path)
		{
		}

		private static bool isStreamUnityFs(Stream byteStream)
		{
			return false;
		}

		private void LocalRequestOperationCompleted(AsyncOperation op)
		{
		}

		protected override void OnWebRequestResultSucceed()
		{
		}

		protected override void OnWebRequestResultFailed()
		{
		}

		public void Unload()
		{
		}
	}
}
