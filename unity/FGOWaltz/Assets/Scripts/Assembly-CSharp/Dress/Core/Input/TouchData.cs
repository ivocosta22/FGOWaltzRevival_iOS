using UnityEngine;

namespace Dress.Core.Input
{
	public class TouchData
	{
		public int fingerId;

		public TouchPhase phase;

		public Vector2 deltaPosition;

		public float deltaTime;

		public Vector2 position;

		public Vector2 rawPosition;

		public int tapCount;

		public float totalTime;

		public Vector2 startPosition;

		public float time;

		public Vector3 prevPosition;

		public bool isTimeout;

		public bool startFlick;

		public TouchData(int fingerId)
		{
		}

		public void Reset()
		{
		}

		public bool IsEnable()
		{
			return false;
		}
	}
}
