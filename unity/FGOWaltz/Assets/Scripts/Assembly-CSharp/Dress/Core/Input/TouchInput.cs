using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Dress.Core.Input
{
	public class TouchInput : MonoBehaviour
	{
		[SerializeField]
		private float EnabledTime;

		[SerializeField]
		private float EnabledDegree;

		[SerializeField]
		private float EnabledLengthInScreenWidthRatio;

		[SerializeField]
		private RectTransform canvasRectTransform;

		private PointerEventData pointer;

		private List<RaycastResult> raycastResult;

		private TouchData[] touchData;

		private Subject<TouchData> onTappedSubject;

		private Subject<TouchData> onMovedSubject;

		private Subject<ValueTuple<TouchData, InputDirection>> onFlickStartSubject;

		private Subject<ValueTuple<TouchData, InputDirection>> onFlickedSubject;

		private Subject<TouchData> onFlickTimeoutSubject;

		public bool AllowedOverUI;

		private Vector2 flickVector;

		public IObservable<TouchData> OnTapped()
		{
			return null;
		}

		public IObservable<TouchData> OnMoved()
		{
			return null;
		}

		public IObservable<ValueTuple<TouchData, InputDirection>> OnFlickStart()
		{
			return null;
		}

		public IObservable<ValueTuple<TouchData, InputDirection>> OnFlicked()
		{
			return null;
		}

		public IObservable<TouchData> OnFlickTimeout()
		{
			return null;
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void UpdateData(TouchData data, Touch? touch)
		{
		}

		private void UpdateData(TouchData data, TouchPhase phase, Vector2 position)
		{
		}

		private void UpdateData(TouchData data, TouchPhase phase, Vector2 position, Vector2 rawPosition, int tapCount)
		{
		}

		private bool IsFlickTimeOver(TouchData data)
		{
			return false;
		}

		private bool IsFlickDistanceLess(TouchData data, Vector2 flickVector)
		{
			return false;
		}

		private bool IsOverUI(Vector2 pos)
		{
			return false;
		}

		private Vector2 ConvertPosition(Vector2 axis)
		{
			return default(Vector2);
		}

		public static InputDirection GetInputDirection(Vector2 vector, float degree)
		{
			return InputDirection.UP;
		}

		public TouchData GetData(int fingerId)
		{
			return null;
		}

		public static int GetTouchCount()
		{
			return 0;
		}

		public static bool GetTouchDown()
		{
			return false;
		}

		public static bool GetTouchUp()
		{
			return false;
		}

		public static Vector2 GetTouchPosition()
		{
			return default(Vector2);
		}
	}
}
