using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Athena.Asset
{
	[Serializable]
	public class AddressedAssetRef : AssetReference
	{
		[SerializeField]
		private string mAddress;

		public string Address
		{
			get
			{
				return null;
			}
		}

		public AddressedAssetRef(string guid)
		{
		}

		[Obsolete]
		public new AsyncOperationHandle<GameObject> InstantiateAsync(Transform parent = null, bool instantiateInWorldSpace = false)
		{
			return default(AsyncOperationHandle<GameObject>);
		}

		[Obsolete]
		public new AsyncOperationHandle<GameObject> InstantiateAsync(Vector3 position, Quaternion rotation, Transform parent = null)
		{
			return default(AsyncOperationHandle<GameObject>);
		}

		[Obsolete]
		public new AsyncOperationHandle<TObject> LoadAssetAsync<TObject>()
		{
			return default(AsyncOperationHandle<TObject>);
		}

		[Obsolete]
		public AsyncOperationHandle<SceneInstance> LoadSceneAsync()
		{
			return default(AsyncOperationHandle<SceneInstance>);
		}

		[Obsolete]
		public new void ReleaseAsset()
		{
		}

		[Obsolete]
		public new void ReleaseInstance(GameObject obj)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
