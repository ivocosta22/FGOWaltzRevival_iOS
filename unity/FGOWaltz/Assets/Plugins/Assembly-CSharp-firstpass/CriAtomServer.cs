using System;

public class CriAtomServer : CriMonoBehaviour
{
	private static CriAtomServer _instance;

	public Action<bool> onApplicationPausePreProcess;

	public Action<bool> onApplicationPausePostProcess;

	public static CriAtomServer instance
	{
		get
		{
			return null;
		}
	}

	public static void CreateInstance()
	{
	}

	public static void DestroyInstance()
	{
	}

	protected override void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public override void CriInternalUpdate()
	{
	}

	public override void CriInternalLateUpdate()
	{
	}

	private void OnApplicationPause(bool appPause)
	{
	}

	private void ProcessApplicationPause(bool appPause)
	{
	}
}
