using UnityEngine;

public class CriAtomListener : CriMonoBehaviour
{
	public bool activateListenerOnEnable;

	private Vector3 lastPosition;

	public static CriAtomListener activeListener { get; private set; }

	public static CriAtomEx3dListener sharedNativeListener { get; private set; }

	public static void CreateSharedNativeListener()
	{
	}

	public static void DestroySharedNativeListener()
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

	public void ActivateListener()
	{
	}
}
