using System;

namespace Dress.Scenes.Home
{
	[Serializable]
	public class HomeCameraSetting
	{
		public float nearLimit;

		public float farLimit;

		public float upLimit;

		public float downLimit;

		public float horizontalLimit;

		public float defaultDistance;

		public float offsetY;

		public float sensitivity;
	}
}
