using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Data;
using Dress.UI.Layer;
using TMPro;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.HomeMenuBar
{
	public class HomeMenuBarLayerController : UILayerController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__51 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HomeMenuBarLayerController _003C_003E4__this;

			private UniTask<Sprite>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COpen_003Ed__62 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HomeMenuBarLayerController _003C_003E4__this;

			private UserDataManager _003Cman_003E5__2;

			private GameObject _003Ceff_003E5__3;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003C_003CAwake_003Eb__50_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HomeMenuBarLayerController _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private Animator animator;

		[SerializeField]
		private GameObject masterMImage;

		[SerializeField]
		private GameObject masterFImage;

		[SerializeField]
		private TextMeshProUGUI masterNameText;

		[SerializeField]
		private TextMeshProUGUI dpText;

		[SerializeField]
		private GameObject achievement;

		[SerializeField]
		private Image achievementBar;

		[SerializeField]
		private TextMeshProUGUI achievementNumeratorText;

		[SerializeField]
		private TextMeshProUGUI achievementDenominatorText;

		[SerializeField]
		private Button cameraButton;

		[SerializeField]
		private Button informationButton;

		[SerializeField]
		private Button menuButton;

		[SerializeField]
		private MenuBarButton terminalButton;

		[SerializeField]
		private MenuBarButton danceButton;

		[SerializeField]
		private MenuBarButton exButton;

		[SerializeField]
		private MenuBarButton settingButton;

		[SerializeField]
		private Button masterProfileButton;

		[SerializeField]
		private GameObject exBadge;

		[SerializeField]
		private GameObject exButtonNewImage;

		[SerializeField]
		private GameObject settingButtonNewImage;

		[SerializeField]
		private GameObject exCompIcon;

		private bool opened;

		private ButtonMode buttomMode;

		private bool doCompIconEffect;

		private Sprite ex0;

		private Sprite ex1;

		public Button CameraButton
		{
			get
			{
				return null;
			}
		}

		public Button InformationButton
		{
			get
			{
				return null;
			}
		}

		public Button MenuButton
		{
			get
			{
				return null;
			}
		}

		public MenuBarButton TerminalButton
		{
			get
			{
				return null;
			}
		}

		public MenuBarButton DanceButton
		{
			get
			{
				return null;
			}
		}

		public MenuBarButton ExButton
		{
			get
			{
				return null;
			}
		}

		public MenuBarButton SettingButton
		{
			get
			{
				return null;
			}
		}

		public Button MasterProfileButton
		{
			get
			{
				return null;
			}
		}

		public override int Priority
		{
			get
			{
				return 0;
			}
		}

		public IObservable<Unit> informationButtonOnClickAsObservable()
		{
			return null;
		}

		public IObservable<Unit> TerminalButtonOnClickAsObservable()
		{
			return null;
		}

		public IObservable<Unit> DanceButtonOnClickAsObservable()
		{
			return null;
		}

		public IObservable<Unit> ExButtonOnClickAsObservable()
		{
			return null;
		}

		public IObservable<Unit> SettingButtonOnClickAsObservable()
		{
			return null;
		}

		public IObservable<Unit> MasterProfileButtonOnClickAsObservable()
		{
			return null;
		}

		protected override void Awake()
		{
		}

		public UniTask Initialize()
		{
			return default(UniTask);
		}

		public void SetButtonMode(ButtonMode mode)
		{
		}

		private void setMasterProfile()
		{
		}

		public void UpdateNewIcon()
		{
		}

		public void SetName(string name)
		{
		}

		public void SetGender(int gender)
		{
		}

		public void SetDP(int dp)
		{
		}

		public void SetExButtonEnable(bool v, bool first = false)
		{
		}

		public void SetExBadge(int num)
		{
		}

		public void SetAchivement(float now, int next)
		{
		}

		private void compIconEffect()
		{
		}

		public UniTask Open()
		{
			return default(UniTask);
		}

		public void Close()
		{
		}

		public void CloseImmediate()
		{
		}

		public void Hide()
		{
		}

		public void Show()
		{
		}
	}
}
