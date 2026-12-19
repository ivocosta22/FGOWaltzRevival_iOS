using UnityEngine;

namespace Dress.Scenes.Dance.UI
{
	public class ItemComponentBase : MonoBehaviour
	{
		protected GameObject FindGameObject(Transform transform, string nodeName)
		{
			return null;
		}

		protected T FindComponent<T>(Transform t, string nodeName)
		{
			return default(T);
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
