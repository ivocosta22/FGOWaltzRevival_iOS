using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core;
using Dress.Core.Input;
using Dress.Core.SceneManagement;
using Dress.Map;
using Dress.Scenes.DebugMenu.Common;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.ModelViewer
{
	public class DebugMenuModelViewerSceneController : SceneController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CAwake_003Ed__50 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuModelViewerSceneController _003C_003E4__this;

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
		private struct _003CCreateActor_003Ed__56 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuModelViewerSceneController _003C_003E4__this;

			public string actorId;

			public string mapId;

			private UniTask<ActorController>.Awaiter _003C_003Eu__1;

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
		private struct _003CCreateMap_003Ed__58 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuModelViewerSceneController _003C_003E4__this;

			public string mapId;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<MapScene>.Awaiter _003C_003Eu__2;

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
		private struct _003CReleaseMap_003Ed__59 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuModelViewerSceneController _003C_003E4__this;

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
		private struct _003C_003CAwake_003Eb__50_2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuModelViewerSceneController _003C_003E4__this;

			private string _003CmapId_003E5__2;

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
		private DebugAssetList debugAssetList;

		[SerializeField]
		private GameObject cameraObject;

		[SerializeField]
		private CameraWorker cameraWorker;

		[SerializeField]
		private Transform cameraTarget;

		[SerializeField]
		private Transform dofTarget;

		[SerializeField]
		private GameObject shadowReceiver;

		[SerializeField]
		private GameObject dummyMap;

		[SerializeField]
		private TouchInput touchInput;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Button settingButton;

		[SerializeField]
		private GameObject bgPanelGameObject;

		[SerializeField]
		private Dropdown characterSelectDropdown;

		[SerializeField]
		private Dropdown mapSelectDropdown;

		[SerializeField]
		private Dropdown rotateSelectDropdown;

		[SerializeField]
		private Dropdown qualitySelectDropdown;

		[SerializeField]
		private Button submitButton;

		[SerializeField]
		private Toggle pauseToggle;

		[SerializeField]
		private Button uiHideButton;

		[SerializeField]
		private Button uiShowButton;

		[SerializeField]
		private GameObject uiRootObject;

		[SerializeField]
		private GameObject cameraPanelGameObject;

		[SerializeField]
		private Button[] cameraMoveButtons;

		[SerializeField]
		private TextMeshProUGUI cameraInfoText;

		[SerializeField]
		private GameObject actorCtrlPanelGameObject;

		[SerializeField]
		private GameObject actorAnimationSelectObject;

		[SerializeField]
		private GameObject actorFacialSelectObject;

		[SerializeField]
		private GameObject actorVoiceSelectObject;

		[SerializeField]
		private Button actorVoicePlayButton;

		[SerializeField]
		private Button actorVoicePauseButton;

		private ActorController actor;

		private MapScene map;

		private bool[] cameraMoveButtonPresses;

		private const float CAMERA_MOVE_RATIO = 0.01f;

		private Vector3[] cameraMoveVectors;

		private Vector3 cameraTargetPosition;

		private Vector3 cameraTargetRotation;

		private float cameraDistance;

		private float rotateAngle;

		private static int actorSelect;

		private static int mapSelect;

		private static int rotateSelect;

		private static int qualitySelect;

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

		private string GetDropdownSelectId(Dropdown dropdown)
		{
			return null;
		}

		private void SetCameraMoveButtonEventTrigger(int idx)
		{
		}

		private void SetActorSelect<T>(GameObject parent, Action<T> changeAction, Action stopAction)
		{
		}

		private void ResetActorSelect(GameObject parent)
		{
		}

		internal override UniTask OnDestroyScene()
		{
			return default(UniTask);
		}

		private UniTask CreateActor(string actorId, string mapId)
		{
			return default(UniTask);
		}

		private void RelaseActor()
		{
		}

		private UniTask CreateMap(string mapId)
		{
			return default(UniTask);
		}

		private UniTask ReleaseMap()
		{
			return default(UniTask);
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void CameraZoom(float zoom)
		{
		}
	}
}
