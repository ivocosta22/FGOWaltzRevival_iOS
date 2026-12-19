using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Dress.Character;
using Dress.Core.Data;
using Dress.Core.Graphics.ScreenEffect;
using Dress.Core.Input;
using Dress.Core.SceneManagement;
using Dress.Map;
using Dress.UI.Common;
using Dress.UI.HomeMenuBar;
using Dress.UI.Modal;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Home
{
	public class HomeSceneController : SceneController<HomeSceneParameter>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnCreateScene_003Ed__61 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			private string _003CmapId_003E5__2;

			private string _003CmapHandleId_003E5__3;

			private UniTask<WindowConfirmLayerController>.Awaiter _003C_003Eu__1;

			private UniTask<DateTime>.Awaiter _003C_003Eu__2;

			private UniTask<ActorController>.Awaiter _003C_003Eu__3;

			private UniTask<MeetConditionSetting>.Awaiter _003C_003Eu__4;

			private UniTask<MeetSetting>.Awaiter _003C_003Eu__5;

			private UniTask<MapScene>.Awaiter _003C_003Eu__6;

			private UniTask<GameObject>.Awaiter _003C_003Eu__7;

			private UniTask.Awaiter _003C_003Eu__8;

			private UniTask<HomeModalLayerController<int>>.Awaiter _003C_003Eu__9;

			private UniTask<int>.Awaiter _003C_003Eu__10;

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
		private struct _003COnEnterScene_003Ed__62 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			private UserDataManager _003Cman_003E5__2;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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
		private struct _003CDisplayTopLayer_003Ed__65 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			public ButtonMode buttonMode;

			public UniTask<HomeModalLayerController<int>> createModalTask;

			public ModalBackdropKind backdropKind;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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
		private struct _003CDisplayTopLayer_003Ed__66 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			public ButtonMode buttonMode;

			public HomeModalLayerController<int> modalController;

			public ModalBackdropKind backdropKind;

			public bool isArBack;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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
		private sealed class _003C_003Ec__DisplayClass67_0
		{
			public HomeModalLayerController<int> modalController;

			public HomeSceneController _003C_003E4__this;

			public ModalBackdropController backdrop;

			internal void _003CDisplayChildLayer_003Eb__0()
			{
			}

			internal void _003CDisplayChildLayer_003Eb__1(Unit _)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass67_1
		{
			public bool isCloseBeforeOpened;

			internal void _003CDisplayChildLayer_003Eb__2(int _)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDisplayChildLayer_003Ed__67 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			public ModalBackdropKind backdropKind;

			public UniTask<HomeModalLayerController<int>> createModalTask;

			private _003C_003Ec__DisplayClass67_0 _003C_003E8__1;

			private _003C_003Ec__DisplayClass67_1 _003C_003E8__2;

			private UniTask<ValueTuple<ModalBackdropController, HomeModalLayerController<int>>>.Awaiter _003C_003Eu__1;

			private HomeModalLayerController<int> _003C_003E7__wrap1;

			private IDisposable _003C_003E7__wrap2;

			private CancellationTokenSource _003C_003E7__wrap3;

			private UniTask.Awaiter _003C_003Eu__2;

			private int _003Cresult_003E5__5;

			private UniTask<int>.Awaiter _003C_003Eu__3;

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
		private sealed class _003C_003Ec__DisplayClass68_0
		{
			public HomeModalLayerController<int> modalController;

			public HomeSceneController _003C_003E4__this;

			public ModalBackdropController backdrop;

			internal void _003CDisplayChildLayer_003Eb__0()
			{
			}

			internal void _003CDisplayChildLayer_003Eb__1(Unit _)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass68_1
		{
			public bool isCloseBeforeOpened;

			internal void _003CDisplayChildLayer_003Eb__2(int _)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDisplayChildLayer_003Ed__68 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public HomeModalLayerController<int> modalController;

			public HomeSceneController _003C_003E4__this;

			public ModalBackdropKind backdropKind;

			private _003C_003Ec__DisplayClass68_0 _003C_003E8__1;

			private _003C_003Ec__DisplayClass68_1 _003C_003E8__2;

			public bool isArBack;

			private UniTask<ModalBackdropController>.Awaiter _003C_003Eu__1;

			private HomeModalLayerController<int> _003C_003E7__wrap1;

			private IDisposable _003C_003E7__wrap2;

			private CancellationTokenSource _003C_003E7__wrap3;

			private UniTask.Awaiter _003C_003Eu__2;

			private int _003Cresult_003E5__5;

			private UniTask<int>.Awaiter _003C_003Eu__3;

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
		private struct _003CcloseAllModals_003Ed__69 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			private HomeModalLayerController<int>[] _003Clist_003E5__2;

			private int _003Ci_003E5__3;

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
		private struct _003CrequestCloseAll_003Ed__72 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			public int result;

			private HomeModalLayerController<int>[] _003Clist_003E5__2;

			private int _003Ci_003E5__3;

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
		private struct _003CshowAttention_003Ed__73 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			public string text;

			private bool _003Cp_003E5__2;

			private UniTask<Unit>.Awaiter _003C_003Eu__1;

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
		private struct _003CprepareMeet_003Ed__78 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			public bool sitting;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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
		private struct _003CstartMeetPlayVoice_003Ed__80 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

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
		private struct _003CpauseWorld_003Ed__86 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HomeSceneController _003C_003E4__this;

			public bool v;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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

		public static string[] AttentionStrings;

		public static int DanceProgramAllClearReward;

		[SerializeField]
		private Transform cameraRig;

		[SerializeField]
		private Camera mainCamera;

		[SerializeField]
		private AnimationCameraController animationCameraController;

		[SerializeField]
		private TouchInput touchInput;

		[SerializeField]
		private Transform safearia;

		private int notification;

		[SerializeField]
		private ScreenEffectBlur screenEffectBlur;

		[SerializeField]
		private int screenEffectBlurFrame;

		[SerializeField]
		protected GameObject shadowReceiver;

		private string[] mapIds;

		private string[] mapHandleIds;

		[SerializeField]
		private string touchColliderTag;

		[SerializeField]
		protected HomeCameraSetting cameraSetting;

		[SerializeField]
		private float loadingWait;

		private HomeCharPosition[][] charPosTable;

		[SerializeField]
		private GameObject particlesObject;

		private WindowConfirmLayerController dialog;

		protected AroundCameraController cameraController;

		protected CancellationToken cancellationToken;

		protected MapScene map;

		protected GameObject mapHandle;

		protected ActorController actor;

		protected bool pause;

		protected bool pauseDoing;

		protected bool pauseContinue;

		private Action updateProc;

		private Action lateUpdateProc;

		private List<HomeModalLayerController<int>> modalLayers;

		private MeetSetting meetSetting;

		private bool meetFlag;

		private bool meetAnimEnd;

		private bool meetCameraEnd;

		private DateTime datetime;

		private HomeModalLayerController<int> danceProgramController;

		private HomeModalLayerController<int> exhibitionController;

		private bool reactionFlag;

		private bool buttonDoing;

		private float meetPlayTotalTime;

		private MeetCondition meetCondition;

		private bool isGaussianStart;

		private string dress;

		private GameObject meetPartsObject;

		private HomeCharPosition charPos;

		private Vector3 cameraOffset;

		private bool backButtonPause;

		public static HomeSceneController Instance { get; protected set; }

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

		public override IBgmOperator BgmOperator
		{
			get
			{
				return null;
			}
		}

		internal override UniTask OnCreateScene()
		{
			return default(UniTask);
		}

		internal override void OnEnterScene()
		{
		}

		private bool canMeet()
		{
			return false;
		}

		private void InitializeMenuBar()
		{
		}

		public UniTask<int> DisplayTopLayer(UniTask<HomeModalLayerController<int>> createModalTask, ButtonMode buttonMode = ButtonMode.Other, ModalBackdropKind backdropKind = ModalBackdropKind.Clear)
		{
			return default(UniTask<int>);
		}

		public UniTask<int> DisplayTopLayer(HomeModalLayerController<int> modalController, ButtonMode buttonMode = ButtonMode.Other, ModalBackdropKind backdropKind = ModalBackdropKind.Clear, bool isArBack = false)
		{
			return default(UniTask<int>);
		}

		public UniTask<int> DisplayChildLayer(UniTask<HomeModalLayerController<int>> createModalTask, ModalBackdropKind backdropKind = ModalBackdropKind.Clear)
		{
			return default(UniTask<int>);
		}

		public UniTask<int> DisplayChildLayer(HomeModalLayerController<int> modalController, ModalBackdropKind backdropKind = ModalBackdropKind.Clear, bool isArBack = false)
		{
			return default(UniTask<int>);
		}

		private UniTask closeAllModals()
		{
			return default(UniTask);
		}

		private void cancelAllModals()
		{
		}

		public void RequestCloseTop(int result)
		{
		}

		private UniTask<bool> requestCloseAll(int result)
		{
			return default(UniTask<bool>);
		}

		private UniTask showAttention(string text)
		{
			return default(UniTask);
		}

		internal override UniTask OnDestroyScene()
		{
			return default(UniTask);
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void correctCamera(int frame)
		{
		}

		private void prepareMeet(bool sitting = false)
		{
		}

		private void startMeet()
		{
		}

		private UniTask startMeetPlayVoice()
		{
			return default(UniTask);
		}

		protected void startReaction()
		{
		}

		private void update()
		{
		}

		private void lateUpdate()
		{
		}

		private int timezone1(DateTime datetime)
		{
			return 0;
		}

		private int timezone2(DateTime datetime)
		{
			return 0;
		}

		protected void pauseWorld(bool v)
		{
		}

		private void addCollider(ActorController actor)
		{
		}

		private void actorTouchReaction()
		{
		}

		private MeetCondition getSetting(MeetConditionSetting conditionSetting, DateTime datetime, bool canSit, bool canChair)
		{
			return null;
		}
	}
}
