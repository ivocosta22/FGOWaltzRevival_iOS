using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance
{
	public class CircleButton : Button, ICanvasRaycastFilter
	{
		public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			return false;
		}
	}
}
