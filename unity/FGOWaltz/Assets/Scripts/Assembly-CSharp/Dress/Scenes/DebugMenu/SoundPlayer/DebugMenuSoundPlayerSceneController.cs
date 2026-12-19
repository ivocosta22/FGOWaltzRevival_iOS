using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core.SceneManagement;
using Dress.Core.Sound;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.SoundPlayer
{
	public class DebugMenuSoundPlayerSceneController : SceneController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CAwake_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuSoundPlayerSceneController _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<VoiceSettingInstance>.Awaiter _003C_003Eu__2;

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
		private struct _003CStart_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003C_003CAwake_003Eb__28_8_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuSoundPlayerSceneController _003C_003E4__this;

			public SongConstants songId;

			private SongType _003CsongType_003E5__2;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<bool>.Awaiter _003C_003Eu__2;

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
		private struct _003C_003CAwake_003Eb__28_11_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuSoundPlayerSceneController _003C_003E4__this;

			public int _;

			private UniTask<VoiceSettingInstance>.Awaiter _003C_003Eu__1;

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
		private Button backButton;

		[SerializeField]
		private GameObject bgmGameObject;

		[SerializeField]
		private GameObject seGameObject;

		[SerializeField]
		private GameObject voiceGameObject;

		[SerializeField]
		private Dropdown voiceCharacterDropdown;

		[SerializeField]
		private GameObject songGameObject;

		[SerializeField]
		private Dropdown songModeDropdown;

		[SerializeField]
		private BlendShapeFace blendShapeFaceVoiceFacial;

		[SerializeField]
		private BlendShapeFace blendShapeFaceVoiceLip;

		private VoiceSettingInstance voiceSetting;

		private static int bgmSelect;

		private static int seSelect;

		private static int voiceSelect;

		private static int voiceCharaSelect;

		private static int songSelect;

		private static int songModeSelect;

		private bool bgmPause;

		private bool voicePause;

		private bool songPause;

		private SongPlayer songPlayer;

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

		private void SetupPlayerObject<T>(GameObject parent, Action<T> playAction, Action stopAction, Func<bool> pauseAction)
		{
		}

		private void PlayImpl<T>(Dropdown dropdown, Button play, Button stop, Button pause, Action<T> playAction, Action stopAction, Func<bool> pauseAction)
		{
		}

		private void StopImpl(Button play, Button stop, Button pause, Action stopAction, Func<bool> pauseAction)
		{
		}
	}
}
