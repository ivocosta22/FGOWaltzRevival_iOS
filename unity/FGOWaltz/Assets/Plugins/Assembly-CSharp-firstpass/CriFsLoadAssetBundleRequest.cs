using UnityEngine;

public class CriFsLoadAssetBundleRequest : CriFsRequest
{
	private CriFsLoadFileRequest loadFileReq;

	private AssetBundleCreateRequest assetBundleReq;

	public string path { get; private set; }

	public AssetBundle assetBundle { get; private set; }

	public CriFsLoadAssetBundleRequest(CriFsBinder binder, string path, int readUnitSize)
	{
	}

	public override void Update()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}
}
