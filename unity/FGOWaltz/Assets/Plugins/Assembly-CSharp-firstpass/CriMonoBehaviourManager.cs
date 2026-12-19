using System.Collections.Generic;
using UnityEngine;

public class CriMonoBehaviourManager : MonoBehaviour
{
	private static CriMonoBehaviourManager _instance;

	private static List<CriMonoBehaviour> criMonoBehaviourList;

	public static CriMonoBehaviourManager instance
	{
		get
		{
			return null;
		}
	}

	public static void CreateInstance()
	{
	}

	private static int GetIndex(CriMonoBehaviour criMonoBehaviour)
	{
		return 0;
	}

	public bool Register(CriMonoBehaviour criMonoBehaviour)
	{
		return false;
	}

	public static bool UnRegister(CriMonoBehaviour criMonoBehaviour)
	{
		return false;
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}
}
