using UnityEngine;

namespace MagicaCloth
{
	public abstract class CreateSingleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static T instance;

		private static T initInstance;

		public static T Instance
		{
			get
			{
				return null;
			}
		}

		private static void InitInstance()
		{
		}

		public static bool IsInstance()
		{
			return false;
		}

		protected virtual void Awake()
		{
		}

		protected virtual void DuplicateDetection(T duplicate)
		{
		}

		protected abstract void InitSingleton();
	}
}
