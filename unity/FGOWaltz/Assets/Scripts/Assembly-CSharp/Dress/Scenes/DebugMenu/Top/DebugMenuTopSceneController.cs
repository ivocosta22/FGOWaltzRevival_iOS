using System;
using Dress.Core.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.Top
{
	public class DebugMenuTopSceneController : SceneController
	{
		[Serializable]
		public class ButtonScene
		{
			public Button button;

			public SceneHandle scene;
		}

		[SerializeField]
		private ButtonScene[] buttonScenes;

		[SerializeField]
		private Button endRollButton;

		[SerializeField]
		private Button deleteDataButton;

		private Button GoHomeButton;

		public override SceneHandle SceneHandle
		{
			get
			{
				return SceneHandle.DebugMenuTop;
			}
		}

		public override HeaderKind HeaderKind
		{
			get
			{
				return HeaderKind.None;
			}
		}

		public override FooterKind FooterKind
		{
			get
			{
				return FooterKind.None;
			}
		}

		public override int ScreenNameId
		{
			get
			{
				return 0;
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		internal override void OnEnterScene()
		{
		}
	}
}
