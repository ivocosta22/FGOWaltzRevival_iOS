using System.Collections.Generic;
using Dress.Core.Common;
using Dress.Core.Input;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class DanceTrickSkillCommondUI : MonoBehaviour
	{
		[SerializeField]
		private Sprite iconUpSprite;

		[SerializeField]
		private Sprite iconDownSprite;

		[SerializeField]
		private Sprite iconRightSprite;

		[SerializeField]
		private Sprite iconLeftSprite;

		[SerializeField]
		private GameObject icon1;

		[SerializeField]
		private GameObject icon2;

		[SerializeField]
		private GameObject icon3;

		private const int maxCount = 3;

		private List<Image> arrows;

		private FrameProvider frameProvider;

		private const int resetFrame = 88;

		private int nextResetFrame;

		private CanvasGroup canvasGroup;

		[SerializeField]
		private CanvasGroup bgCanvasGroup;

		private void Awake()
		{
		}

		public void Initialize(FrameProvider frameProvider)
		{
		}

		private void InstantiateAddImage()
		{
		}

		public void ResetIconTimerSet()
		{
		}

		public void ResetIcon()
		{
		}

		public void ShowArrow(int count, InputDirection direction)
		{
		}

		public void UIVisible(bool visible)
		{
		}
	}
}
