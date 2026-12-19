using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core;
using Dress.Core.Input;
using Dress.Core.SceneManagement;
using Dress.Map;
using Dress.Scenes.DebugMenu.Common;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.LoadTest
{
	public class DebugMenuLoadTestSceneController : SceneController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreateActor_003Ed__50 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuLoadTestSceneController _003C_003E4__this;

			public int no;

			public string actorId;

			public string mapId;

			private ActorController _003Cactor_003E5__2;

			private UniTask<ActorController>.Awaiter _003C_003Eu__1;

			private UniTask<AnimatorOverrideController>.Awaiter _003C_003Eu__2;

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
		private struct _003CCreateMap_003Ed__53 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuLoadTestSceneController _003C_003E4__this;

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
		private struct _003CReleaseMap_003Ed__54 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DebugMenuLoadTestSceneController _003C_003E4__this;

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
		private struct _003C_003CAwake_003Eb__47_2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuLoadTestSceneController _003C_003E4__this;

			private string _003CactorId_003E5__2;

			private string _003CmapId_003E5__3;

			private int _003Ci_003E5__4;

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
		private GameObject particle1;

		[SerializeField]
		private GameObject particle2;

		[SerializeField]
		private GameObject particle3;

		[SerializeField]
		private GameObject particle4;

		[SerializeField]
		private GameObject particle5;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Button settingButton;

		[SerializeField]
		private GameObject bgPanelGameObject;

		[SerializeField]
		private Dropdown characterSelectDropdown;

		[SerializeField]
		private Dropdown numSelectDropdown;

		[SerializeField]
		private Dropdown mapSelectDropdown;

		[SerializeField]
		private Toggle particle1Toggle;

		[SerializeField]
		private Toggle particle2Toggle;

		[SerializeField]
		private Toggle particle3Toggle;

		[SerializeField]
		private Toggle particle4Toggle;

		[SerializeField]
		private Toggle particle5Toggle;

		[SerializeField]
		private Button submitButton;

		private ActorController[] actors;

		private MapScene map;

		private Vector3 cameraTargetPosition;

		private Vector3 cameraTargetRotation;

		private float cameraDistance;

		private static int actorSelect;

		private static int numSelect;

		private static int mapSelect;

		private static bool particle1Enable;

		private static bool particle2Enable;

		private static bool particle3Enable;

		private static bool particle4Enable;

		private static bool particle5Enable;

		private readonly Vector3[] charaOfs;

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

		internal override UniTask OnDestroyScene()
		{
			return default(UniTask);
		}

		private UniTask CreateActor(int no, string actorId, string mapId)
		{
			return default(UniTask);
		}

		private void ReleaseActor(int no)
		{
		}

		private void ReleaseActors()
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
