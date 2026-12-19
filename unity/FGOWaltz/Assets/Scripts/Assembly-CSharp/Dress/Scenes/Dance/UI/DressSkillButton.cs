using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class DressSkillButton : MonoBehaviour
	{
		[Serializable]
		public class SkillButtonImageSet
		{
			public Sprite EnableSprite;

			public Sprite DisabledSprite;
		}

		[SerializeField]
		private Button button;

		[SerializeField]
		private List<SkillButtonImageSet> imageSet;

		public Button Button
		{
			get
			{
				return null;
			}
		}

		public bool Interactable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void ChangeImage(int level)
		{
		}

		public void Blink()
		{
		}
	}
}
