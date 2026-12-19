using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Dress.Character;
using Dress.Core.SceneManagement;
using Dress.Map;
using Dress.Scenes.Dance.Phase;
using Dress.Scenes.Dance.UI;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;

namespace Dress.Scenes.Dance
{
	public class DanceSequence : MonoBehaviour, IDisposable
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass23_0
		{
			public DanceSceneParameter parameter;

			internal void _003CInitialize_003Eb__0(Unit _)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceSceneParameter parameter;

			public DanceSequence _003C_003E4__this;

			private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<DanceSetting>.Awaiter _003C_003Eu__2;

			private UniTask<DanceAnimSetting>.Awaiter _003C_003Eu__3;

			private UniTask<MapSetting>.Awaiter _003C_003Eu__4;

			private DancePhaseBase[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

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
		private struct _003CInitializeMap_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceSceneParameter parameter;

			public DanceSequence _003C_003E4__this;

			private UniTask<MapScene>.Awaiter _003C_003Eu__1;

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
		private struct _003CInitializeActors_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceSceneParameter parameter;

			public DanceSequence _003C_003E4__this;

			private int _003CslotIndex_003E5__2;

			private string[] _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

			private string _003CactorId_003E5__5;

			private UniTask<ActorController>.Awaiter _003C_003Eu__1;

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
		private struct _003CInitializeQuestInfoWindow_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceSequence _003C_003E4__this;

			public DanceSceneParameter parameter;

			public int[] tensionUpSkillIDs;

			public string[] tensionUpActorIDs;

			public int[] danceTrickSkillIDs;

			public string[] danceTrickActorIDs;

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
		private struct _003COnPreEnterScene_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceSequence _003C_003E4__this;

			private UniTask<int>.Awaiter _003C_003Eu__1;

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
		private struct _003CPlay_003Ed__34 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceSequence _003C_003E4__this;

			private UniTask<int>.Awaiter _003C_003Eu__1;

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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass44_0
		{
			public VuforiaUnity.InitError error;

			public CancellationTokenSource cancellationTokenSource;

			internal void _003CVuforiaInit_003Eb__0(VuforiaUnity.InitError InitError)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CVuforiaInit_003Ed__44 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<VuforiaUnity.InitError> _003C_003Et__builder;

			public GameObject camera;

			private _003C_003Ec__DisplayClass44_0 _003C_003E8__1;

			private Action<VuforiaUnity.InitError> _003CerrorCall_003E5__2;

			private VuforiaBehaviour _003CvuforiaBehaviour_003E5__3;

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
		private SceneHandle fowardSceneHandle;

		[SerializeField]
		private GameObject cameraRig;

		[SerializeField]
		private GameObject shadowReceiver;

		[SerializeField]
		private DancePhaseBase[] dancePhases;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private InfoPanelComponent infoPanel;

		private CancellationToken cancellationToken;

		private int phaseCount;

		private bool enterScene;

		private int questId;

		private int clearScenarioId;

		private DanceSetting setting;

		private DanceAnimSetting animSetting;

		private MapScene mapScene;

		private MapSetting unloadMapSetting;

		private List<ActorController> actors;

		private ReactiveProperty<ActorController> currentActor;

		private DanceDressCharaChanger dressChanger;

		private PasvSkillManager pasvSkillManager;

		[SerializeField]
		private Transform summonTemp;

		private bool isARMode;

		[SerializeField]
		private GameObject startEffectPrefab;

		[SerializeField]
		private GameObject endEffectPrefab;

		private Vector3 tmpPosition;

		private Quaternion tmpRotation;

		private Vector3 tmpScale;

		private Vector3 prevPosition;

		private Quaternion prevRotation;

		private Vector3 prevScale;

		public UniTask Initialize(DanceSceneParameter parameter)
		{
			return default(UniTask);
		}

		private int[] GetTensionSkillIds(ActorController actor)
		{
			return null;
		}

		private string[] GetTensionSkillActorIDs(ActorController actor)
		{
			return null;
		}

		private int[] GetTrickSkillIds(List<ActorController> actors)
		{
			return null;
		}

		private string[] GetTrickSkillActorIDs(List<ActorController> actors)
		{
			return null;
		}

		private UniTask InitializeMap(DanceSceneParameter parameter)
		{
			return default(UniTask);
		}

		private UniTask InitializeActors(DanceSceneParameter parameter)
		{
			return default(UniTask);
		}

		public DancePhasePlay GetDancePhasePlay()
		{
			return null;
		}

		private UniTask InitializeQuestInfoWindow(DanceSceneParameter parameter, int[] tensionUpSkillIDs, string[] tensionUpActorIDs, int[] danceTrickSkillIDs, string[] danceTrickActorIDs)
		{
			return default(UniTask);
		}

		public void Dispose()
		{
		}

		public UniTask OnPreEnterScene()
		{
			return default(UniTask);
		}

		public UniTask Play()
		{
			return default(UniTask);
		}

		private void LateUpdate()
		{
		}

		public static bool IsSemiAR()
		{
			return false;
		}

		public static SceneHandle GetDanceScene(DanceSceneParameter dsp)
		{
			return SceneHandle.DebugMenuTop;
		}

		public static UniTask<VuforiaUnity.InitError> VuforiaInit(GameObject camera)
		{
			return default(UniTask<VuforiaUnity.InitError>);
		}
	}
}
