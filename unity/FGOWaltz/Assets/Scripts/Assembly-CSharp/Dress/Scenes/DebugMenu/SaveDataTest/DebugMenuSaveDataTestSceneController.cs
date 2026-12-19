using Dress.Core.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.SaveDataTest
{
	public class DebugMenuSaveDataTestSceneController : SceneController
	{
		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Button saveButton;

		[SerializeField]
		private Button loadButton;

		[SerializeField]
		private Button deleteButton;

		[SerializeField]
		private Button questDataEditButton;

		private TestSaveData savedata;

		private TestSaveData loaddata;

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
	}
}
