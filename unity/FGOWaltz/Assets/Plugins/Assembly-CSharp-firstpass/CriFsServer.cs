using System.Collections.Generic;

public class CriFsServer : CriMonoBehaviour
{
	private static CriFsServer _instance;

	private List<CriFsRequest> requestList;

	public static CriFsServer instance
	{
		get
		{
			return null;
		}
	}

	public int installBufferSize { get; private set; }

	public static void CreateInstance()
	{
	}

	public static void DestroyInstance()
	{
	}

	protected override void Awake()
	{
	}

	protected override void OnDestroy()
	{
	}

	public override void CriInternalUpdate()
	{
	}

	public override void CriInternalLateUpdate()
	{
	}

	public void AddRequest(CriFsRequest request)
	{
	}

	public CriFsLoadFileRequest LoadFile(CriFsBinder binder, string path, CriFsRequest.DoneDelegate doneDelegate, int readUnitSize)
	{
		return null;
	}

	public CriFsLoadAssetBundleRequest LoadAssetBundle(CriFsBinder binder, string path, int readUnitSize)
	{
		return null;
	}

	public CriFsInstallRequest Install(CriFsBinder srcBinder, string srcPath, string dstPath, CriFsRequest.DoneDelegate doneDelegate)
	{
		return null;
	}

	public CriFsInstallRequest WebInstall(string srcPath, string dstPath, CriFsRequest.DoneDelegate doneDelegate)
	{
		return null;
	}

	public CriFsBindRequest BindCpk(CriFsBinder targetBinder, CriFsBinder srcBinder, string path)
	{
		return null;
	}

	public CriFsBindRequest BindDirectory(CriFsBinder targetBinder, CriFsBinder srcBinder, string path)
	{
		return null;
	}

	public CriFsBindRequest BindFile(CriFsBinder targetBinder, CriFsBinder srcBinder, string path)
	{
		return null;
	}
}
