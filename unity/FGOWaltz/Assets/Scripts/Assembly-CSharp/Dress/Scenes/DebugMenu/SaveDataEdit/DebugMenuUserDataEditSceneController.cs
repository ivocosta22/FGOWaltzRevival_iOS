using System.Threading;
using Dress.Core.SceneManagement;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.SaveDataEdit
{
	public class DebugMenuUserDataEditSceneController : SceneController
	{
		[SerializeField]
		private Button backButton;

		[SerializeField]
		private InputField dp;

		[SerializeField]
		private InputField favoriteDress;

		[SerializeField]
		private Toggle[] achievement;

		[SerializeField]
		private Toggle exhibitionOpen;

		[SerializeField]
		private Toggle thisIllusionOpen;

		[SerializeField]
		private Toggle birthdayNotice;

		[SerializeField]
		private Toggle exhibitionComplete;

		[SerializeField]
		private Toggle favoriteDressOpen;

		[SerializeField]
		private Dropdown tutorialStep;

		[SerializeField]
		private Button submitButton;

		private CancellationToken cancellationToken;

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

		internal override UniTask OnCreateScene()
		{
			return default(UniTask);
		}
	}
}
