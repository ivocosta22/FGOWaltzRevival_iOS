using System;
using TMPro;
using UnityEngine;

namespace Dress.Scenes.Tutorial
{
	[CreateAssetMenu]
	public class TutorialSetting : ScriptableObject
	{
		[Serializable]
		public class Content
		{
			public TutorialConstants step;

			[Multiline]
			public string descriptionText;

			public TextAlignmentOptions textAlignment;

			public bool displayTouchIcon;
		}

		[SerializeField]
		private Content[] contents;

		public Content[] Contents
		{
			get
			{
				return null;
			}
		}
	}
}
