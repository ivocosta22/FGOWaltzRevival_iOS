using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Athena.Asset
{
	public class BaseAssetManager : SingletonMonoBehaviour<BaseAssetManager>
	{
		private IResourceLocator ResourceLocator;

		public static Action<string, Action> RetryDlgCaller;

		private static Action AssetBundleDLRetryActions;

		private static bool isDLRetryDlgOpened;

		private Dictionary<string, AsyncOperationHandle<SceneInstance>> sceneInstancePool;

		public static IResourceLocator GetLocator()
		{
			return null;
		}

		public static void AssetBundleDLRetryPool(Action cb)
		{
		}

		private static void OnCloseRetryDlg()
		{
		}

		public static void Initialize(Action OnEnds)
		{
		}

		public static AsyncOperationHandle<IResourceLocator> Initialize()
		{
			return default(AsyncOperationHandle<IResourceLocator>);
		}

		private void StartInitializeCoroutine(Action OnEnds)
		{
		}

		private IEnumerator InitializeAddressableSystem(Action OnEnds)
		{
			return null;
		}

		public static void InitializeAddressableSystem(Action<bool> OnEnds)
		{
		}

		public static void Download(string Key, Action OnDownloadEnds)
		{
		}

		public static AsyncOperationHandle Download(string Key)
		{
			return default(AsyncOperationHandle);
		}

		private void StartDownloadCoroutine(string Key, Action OnDownloadEnds)
		{
		}

		private IEnumerator DownloadDependancies(string Key, Action OnDownloadEnds)
		{
			return null;
		}

		public static void Download(IList<string> Keys, Action OnDownloadEnds)
		{
		}

		public static AsyncOperationHandle Download(IList<string> Keys)
		{
			return default(AsyncOperationHandle);
		}

		private void StartDownloadCoroutine(IList<string> Keys, Action OnDownloadEnds)
		{
		}

		private IEnumerator DownloadDependancies(IList<string> Keys, Action OnDownloadEnds)
		{
			return null;
		}

		public static void GetDownloadSize(string key, Action<long> onCalcEnd)
		{
		}

		public static void GetDownloadSize(IList<string> keys, Action<long> onCalcEnd)
		{
		}

		private void StartDownloadSizeCoroutine(string key, Action<long> onCalcEnd)
		{
		}

		private void StartDownloadSizeCoroutine(IList<string> keys, Action<long> onCalcEnd)
		{
		}

		private IEnumerator DownloadSize(string key, Action<long> onCalcEnd)
		{
			return null;
		}

		private IEnumerator DownloadSize(IList<string> keys, Action<long> onCalcEnd)
		{
			return null;
		}

		public static void Instantiate(string Key, Action<GameObject> OnEnds, Transform parent = null, bool instantiateInWorldSpace = false)
		{
		}

		public static AsyncOperationHandle<GameObject> Instantiate(string Key)
		{
			return default(AsyncOperationHandle<GameObject>);
		}

		private void StartInstantiate(string Key, Action<GameObject> OnEnds, Transform parent, bool instantiateInWorldSpace)
		{
		}

		private IEnumerator InstantiateAddressable(string Key, Action<GameObject> OnEnds, Transform parent, bool instantiateInWorldSpace)
		{
			return null;
		}

		public static void Instantiate(string Key, Action<GameObject> OnEnds, Vector3 position, Quaternion rotation, Transform parent = null)
		{
		}

		public static AsyncOperationHandle<GameObject> Instantiate(string Key, Vector3 position, Quaternion rotation, Transform parent)
		{
			return default(AsyncOperationHandle<GameObject>);
		}

		private void StartInstantiate(string Key, Action<GameObject> OnEnds, Vector3 position, Quaternion rotation, Transform parent)
		{
		}

		private IEnumerator InstantiateAddressable(string Key, Action<GameObject> OnEnds, Vector3 position, Quaternion rotation, Transform parent)
		{
			return null;
		}

		public static void Instantiate(string Key, Action<GameObject> OnEnds, InstantiationParameters instantiateParameters)
		{
		}

		public static AsyncOperationHandle<GameObject> Instantiate(string Key, InstantiationParameters instantiateParameters)
		{
			return default(AsyncOperationHandle<GameObject>);
		}

		private void StartInstantiate(string Key, Action<GameObject> OnEnds, InstantiationParameters instantiateParameters)
		{
		}

		private IEnumerator InstantiateAddressable(string Key, Action<GameObject> OnEnds, InstantiationParameters instantiateParameters)
		{
			return null;
		}

		public static void Instantiate(IList<string> Keys, Action<List<GameObject>> OnEnds, Vector3 position, Quaternion rotation, Transform parent = null)
		{
		}

		public static AsyncOperationHandle<GameObject> Instantiate(IList<string> Keys, Vector3 position, Quaternion rotation, Transform parent = null)
		{
			return default(AsyncOperationHandle<GameObject>);
		}

		private void StartInstantiate(IList<string> Keys, Action<List<GameObject>> OnEnds, Vector3 position, Quaternion rotation, Transform parent)
		{
		}

		private IEnumerator InstantiateAddressable(IList<string> Keys, Action<List<GameObject>> OnEnds, Vector3 position, Quaternion rotation, Transform parent)
		{
			return null;
		}

		public static void LoadAsset<TObject>(string Key, Action<TObject> OnEnds)
		{
		}

		public static AsyncOperationHandle<TObject> LoadAsset<TObject>(string Key)
		{
			return default(AsyncOperationHandle<TObject>);
		}

		private void StartLoad<TObject>(string Key, Action<TObject> OnEnds)
		{
		}

		private IEnumerator LoadAddressable<TObject>(string Key, Action<TObject> OnEnds)
		{
			return null;
		}

		public static void LoadAllAssetsWithLabel<TObject>(string Key, Action<IList<TObject>> OnLabelEnds, Action<TObject> OnItemEnds)
		{
		}

		public static AsyncOperationHandle<IList<TObject>> LoadAllAssetsWithLabel<TObject>(string Key, Action<TObject> OnItemEnds)
		{
			return default(AsyncOperationHandle<IList<TObject>>);
		}

		private void StartLoadMulti<TObject>(string Key, Action<IList<TObject>> OnLabelEnds, Action<TObject> OnItemEnds)
		{
		}

		private IEnumerator LoadAddressables<TObject>(string Key, Action<IList<TObject>> OnLabelEnds, Action<TObject> OnItemEnds)
		{
			return null;
		}

		public static void LoadAssets<TObject>(IList<string> Keys, Action<IList<TObject>> OnListEnds, Action<TObject> OnItemEnds)
		{
		}

		public static AsyncOperationHandle<IList<TObject>> LoadAllAssetsWithLabel<TObject>(IList<string> Keys, Action<TObject> OnItemEnds)
		{
			return default(AsyncOperationHandle<IList<TObject>>);
		}

		private void StartLoadMulti<TObject>(IList<string> Keys, Action<IList<TObject>> OnListEnds, Action<TObject> OnItemEnds)
		{
		}

		private IEnumerator LoadAddressables<TObject>(IList<string> Keys, Action<IList<TObject>> OnListEnds, Action<TObject> OnItemEnds)
		{
			return null;
		}

		private static void LoadCatalog(string dataPath, Action OnEnds)
		{
		}

		private static AsyncOperationHandle<IResourceLocator> LoadCatalog(string dataPath)
		{
			return default(AsyncOperationHandle<IResourceLocator>);
		}

		private void StartLoadCatalog(string dataPath, Action OnEnds)
		{
		}

		private IEnumerator LoadCatalogsFromPath(string dataPath, Action OnEnds)
		{
			return null;
		}

		public static void TryLoadCatalog(string path, Action<bool> OnEnds)
		{
		}

		public static void LoadScene(string Key, Action<Scene> OnEnds, LoadSceneMode loadSceneMode = LoadSceneMode.Single)
		{
		}

		public static AsyncOperationHandle<SceneInstance> LoadScene(string Key, LoadSceneMode loadSceneMode = LoadSceneMode.Single)
		{
			return default(AsyncOperationHandle<SceneInstance>);
		}

		private void StartLoadScene(string Key, Action<Scene> OnEnds, LoadSceneMode loadSceneMode)
		{
		}

		private IEnumerator LoadAddreassableScene(string Key, Action<Scene> OnEnds, LoadSceneMode loadSceneMode)
		{
			return null;
		}

		public static void UnloadScene(Scene scene, Action OnEnds = null)
		{
		}

		public static AsyncOperationHandle<SceneInstance> UnloadScene(SceneInstance sceneInstance)
		{
			return default(AsyncOperationHandle<SceneInstance>);
		}

		private void StartUnloadScene(Scene scene, Action OnEnds)
		{
		}

		private IEnumerator UnloadAddreassableScene(Scene scene, Action OnEnds)
		{
			return null;
		}

		private void SceneEnPool(AsyncOperationHandle<SceneInstance> sceneInstanceHandle)
		{
		}

		private AsyncOperationHandle<SceneInstance> SceneDePool(Scene scene)
		{
			return default(AsyncOperationHandle<SceneInstance>);
		}

		public static void ReleaseAsset<TObject>(TObject asset)
		{
		}

		public static void ReleaseAsset(AsyncOperationHandle op)
		{
		}

		public static bool ReleaseInstance(GameObject instance)
		{
			return false;
		}

		public static void Logger(AsyncOperationHandle op)
		{
		}

		public static void AbortIntialize()
		{
		}

		public static void TryUpdateCatalogs(Action OnEnds)
		{
		}

		public static void CheckForCatalogUpdate(Action<List<string>> result)
		{
		}

		public static void UpdateCatalogs(Action OnEnds)
		{
		}
	}
}
