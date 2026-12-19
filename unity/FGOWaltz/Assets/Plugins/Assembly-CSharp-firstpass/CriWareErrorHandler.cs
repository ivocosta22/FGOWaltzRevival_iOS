using System;
using System.Runtime.InteropServices;

public class CriWareErrorHandler : CriMonoBehaviour
{
	public delegate void ErrorCallbackFunc(string errmsg);

	public bool enableDebugPrintOnTerminal;

	public bool enableForceCrashOnError;

	public bool dontDestroyOnLoad;

	private static int initializationCount;

	public static string errorMessage { get; set; }

	protected override void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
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

	protected override void OnDestroy()
	{
	}

	private static void OutputErrorMessage()
	{
	}

	private static void OutputLog(string errmsg)
	{
	}

	private static void ErrorCallbackFromNative(string errmsg)
	{
	}

	[PreserveSig]
	private static extern void CRIWARE9E7A5F99();

	[PreserveSig]
	private static extern void CRIWAREA00567D1();

	[PreserveSig]
	private static extern IntPtr CRIWAREAA6E64CF();

	[PreserveSig]
	private static extern void CRIWARE24B8FE60();

	[PreserveSig]
	private static extern void CRIWARE6872EBF9(bool sw);

	[PreserveSig]
	private static extern void CRIWAREE3C232C9(bool sw);

	[PreserveSig]
	private static extern void criWareUnity_SetErrorCallback(ErrorCallbackFunc callback);
}
