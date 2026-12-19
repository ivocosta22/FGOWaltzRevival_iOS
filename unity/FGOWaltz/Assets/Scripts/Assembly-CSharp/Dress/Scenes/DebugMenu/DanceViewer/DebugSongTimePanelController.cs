using Dress.Core.Common;
using Dress.Core.Sound;
using Dress.Scenes.Dance;
using TMPro;
using UnityEngine;

namespace Dress.Scenes.DebugMenu.DanceViewer
{
	public class DebugSongTimePanelController : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI timeText;

		private DanceSetting setting;

		private FrameProvider frameProvider;

		private SongPlayer songPlayer;

		private string judgeString;

		public void Initialize(DanceSetting setting, FrameProvider frameProvider, SongPlayer songPlayer)
		{
		}

		public void UpdateSongPlayer(SongPlayer songPlayer)
		{
		}
	}
}
