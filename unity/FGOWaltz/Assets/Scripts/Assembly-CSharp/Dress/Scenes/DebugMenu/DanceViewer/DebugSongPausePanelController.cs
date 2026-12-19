using System;
using System.Collections.Generic;
using Dress.Character;
using Dress.Core.Common;
using Dress.Scenes.Dance;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.DanceViewer
{
	public class DebugSongPausePanelController : MonoBehaviour
	{
		[SerializeField]
		private Slider slider;

		[SerializeField]
		private Button prevFrameButton;

		[SerializeField]
		private Button prev10FrameButton;

		[SerializeField]
		private Button nextFrameButton;

		[SerializeField]
		private Button next10FrameButton;

		[SerializeField]
		private Button submitButton;

		[SerializeField]
		private Button closeButton;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private GameObject contents;

		private DanceSetting setting;

		private FrameProvider frameProvider;

		private int nowFrame;

		private int targetFrame;

		private List<ActorController> actors;

		private bool pauseTrigger;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public bool GetPauseTrigger()
		{
			return false;
		}

		public void Initialize(DanceSetting setting, FrameProvider frameProvider, List<ActorController> actors, Action<int> submitAction, bool isViewer, Action backAction)
		{
		}

		private void Update()
		{
		}

		public void Open()
		{
		}

		public void Close()
		{
		}
	}
}
