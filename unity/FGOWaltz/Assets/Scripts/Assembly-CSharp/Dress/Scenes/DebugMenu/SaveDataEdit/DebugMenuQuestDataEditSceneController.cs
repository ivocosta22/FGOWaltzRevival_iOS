using System.Threading;
using Dress.Core.Data;
using Dress.Core.SceneManagement;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.SaveDataEdit
{
	public class DebugMenuQuestDataEditSceneController : SceneController
	{
		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Dropdown setlistDropdown;

		[SerializeField]
		private Dropdown setlistStatus;

		[SerializeField]
		private Dropdown questDropdown;

		[SerializeField]
		private Dropdown questStatus;

		[SerializeField]
		private Dropdown questAssessment;

		[SerializeField]
		private InputField[] questMissionAchievement;

		[SerializeField]
		private Transform gridView;

		[SerializeField]
		private GameObject togglePrefab;

		[SerializeField]
		private Button submitButton;

		private SetListData setlistSelect;

		private QuestData questSelect;

		private Toggle[] customizeFactors;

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

		private void Awake()
		{
		}

		internal override UniTask OnCreateScene()
		{
			return default(UniTask);
		}
	}
}
