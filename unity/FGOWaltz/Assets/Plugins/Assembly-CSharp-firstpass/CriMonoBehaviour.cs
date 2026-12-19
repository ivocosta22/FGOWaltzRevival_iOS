using System;
using UnityEngine;

public abstract class CriMonoBehaviour : MonoBehaviour
{
	public Guid guid;

	public CriMonoBehaviour()
	{
	}

	protected virtual void Awake()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public abstract void CriInternalUpdate();

	public abstract void CriInternalLateUpdate();
}
