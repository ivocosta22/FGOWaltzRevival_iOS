using UniRx;
using UnityEngine;

namespace Dress.UI
{
	public class UICameraManager
	{
		private readonly ReactiveProperty<Camera> camera;

		private static UICameraManager instance;

		public IReadOnlyReactiveProperty<Camera> Camera
		{
			get
			{
				return null;
			}
		}

		public static UICameraManager Instance
		{
			get
			{
				return null;
			}
		}

		internal void PushUICamera(Camera camera)
		{
		}

		private UICameraManager()
		{
		}

		public Vector3 ObjectPositionToUiLocalPoint(RectTransform canvasRectTransform, Vector3 fromPosition)
		{
			return default(Vector3);
		}
	}
}
