using System;

public class CriWareInitializer : CriMonoBehaviour
{
	public bool initializesFileSystem;

	public CriFsConfig fileSystemConfig;

	public bool initializesAtom;

	public CriAtomConfig atomConfig;

	public bool initializesMana;

	public CriManaConfig manaConfig;

	public bool useDecrypter;

	public CriWareDecrypterConfig decrypterConfig;

	public bool dontInitializeOnAwake;

	public bool dontDestroyOnLoad;

	private static int initializationCount;

	protected override void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	public override void CriInternalUpdate()
	{
	}

	public override void CriInternalLateUpdate()
	{
	}

	public void Initialize()
	{
	}

	public void Shutdown()
	{
	}

	protected override void OnDestroy()
	{
	}

	public static bool IsInitialized()
	{
		return false;
	}

	public static void AddAudioEffectInterface(IntPtr effect_interface)
	{
	}

	public static bool InitializeFileSystem(CriFsConfig config)
	{
		return false;
	}

	public static bool InitializeAtom(CriAtomConfig config)
	{
		return false;
	}

	public static bool InitializeMana(CriManaConfig config)
	{
		return false;
	}

	[Obsolete]
	public static bool InitializeDecrypter(CriWareDecrypterConfig config)
	{
		return false;
	}
}
