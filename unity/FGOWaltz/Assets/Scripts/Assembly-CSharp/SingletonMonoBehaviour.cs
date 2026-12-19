using UnityEngine;

public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T instance;

	public static T Instance
	{
		get
		{
			return null;
		}
	}

	protected virtual void Awake()
	{
	}

	protected bool CheckInstance()
	{
		return false;
	}
}
