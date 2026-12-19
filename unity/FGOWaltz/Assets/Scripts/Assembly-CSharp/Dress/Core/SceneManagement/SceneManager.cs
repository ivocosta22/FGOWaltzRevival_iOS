using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Sound;
using Dress.Drama;
using Dress.Scenes.DanceProgram;
using Dress.UI.HomeMenuBar;
using Dress.UI.Loading;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Core.SceneManagement
{
	public class SceneManager
	{
		private class NoParameter : ISceneParameter
		{
			public bool KeepLoadingLayer
			{
				get
				{
					return false;
				}
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COpenLoadingLayerIfNeeded_003Ed__27 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SceneManager _003C_003E4__this;

			public LoadingTransition transition;

			public string loadingText;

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
		private struct _003CCloseLoadingLayerIfNeeded_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SceneManager _003C_003E4__this;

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
		private struct _003CSetupInitialScene_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SceneManager _003C_003E4__this;

			public SceneController sceneController;

			private SceneLoader _003CsceneLoader_003E5__2;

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
		private struct _003CChangeSceneInternal_003Ed__31<T> : IAsyncStateMachine where T : ISceneParameter
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SceneManager _003C_003E4__this;

			public LoadingTransition transition;

			public string loadingText;

			public Func<UniTask> intervalTask;

			public SceneLoader newSceneLoader;

			public T sceneParameter;

			public bool historyToHome;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private List<SubSceneController>.Enumerator _003C_003E7__wrap1;

			private UniTask<SceneController>.Awaiter _003C_003Eu__3;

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
		private struct _003CBackScene_003Ed__35 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SceneManager _003C_003E4__this;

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
		private struct _003CChangeSceneWithLyricsAndForget_003Ed__38<T> : IAsyncStateMachine where T : ISceneParameter
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public int songId;

			public SceneManager _003C_003E4__this;

			public SceneHandle sceneHandle;

			public T sceneParameter;

			private string _003Cpath_003E5__2;

			private UniTask<TextAsset>.Awaiter _003C_003Eu__1;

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
		private struct _003CChangeSceneWithScenarioAndForget_003Ed__41<T> : IAsyncStateMachine where T : ISceneParameter
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SceneManager _003C_003E4__this;

			public bool newOne;

			public int scenarioId;

			public SceneHandle sceneHandle;

			public T sceneParameter;

			private string _003Cpath_003E5__2;

			private string _003CscenarioText_003E5__3;

			private UniTask<TextAsset>.Awaiter _003C_003Eu__1;

			private UniTask<GameObject>.Awaiter _003C_003Eu__2;

			private ChapterLayerController _003Cchapter_003E5__4;

			private UniTask.Awaiter _003C_003Eu__3;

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
		private struct _003CLoadVoiceByLoadingWithScenario_003Ed__44 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SceneManager _003C_003E4__this;

			public bool reload;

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

		private readonly Stack<Func<UniTask>> historyStack;

		public SceneHandle InitialSceneHandle;

		public SceneHandle PrevSceneHandle;

		private LoadingLayerController loadingBlack;

		private LoadingLayerController loadingWhite;

		private LoadingWithLyricsLayerController loadingWithLyrics;

		private LoadingWithScenarioLayerController loadingWithScenario;

		private SceneLoader currentSceneLoader;

		private SceneController currentSceneController;

		private LoadingLayerController currentLoadingLayer;

		private readonly ReactiveProperty<bool> isProcessing;

		public List<SubSceneController> subScenes;

		private bool questNewOne;

		private static SceneManager instance;

		public HomeMenuBarLayerController HomeMenuBar { get; private set; }

		public BGMChanger BgmChanger { get; set; }

		public SceneHandle CurrentSceneHandle
		{
			get
			{
				return SceneHandle.DebugMenuTop;
			}
		}

		public IReadOnlyReactiveProperty<bool> IsLoading
		{
			get
			{
				return null;
			}
		}

		public static SceneManager Instance
		{
			get
			{
				return null;
			}
		}

		public void Initialize(GameObject loadingBlackPrefab, GameObject loadingWhitePrefab, GameObject loadingWithLyricsPrefab, GameObject loadingWithScenarioPrefab, GameObject homeMenuBarPrefab)
		{
		}

		private SceneManager()
		{
		}

		public UniTask OpenLoadingLayerIfNeeded(LoadingTransition transition, string loadingText)
		{
			return default(UniTask);
		}

		public void OnEndLoading()
		{
		}

		public UniTask CloseLoadingLayerIfNeeded()
		{
			return default(UniTask);
		}

		internal UniTask SetupInitialScene(SceneController sceneController)
		{
			return default(UniTask);
		}

		private UniTask ChangeSceneInternal<T>(SceneLoader newSceneLoader, T sceneParameter, LoadingTransition transition, string loadingText, bool historyToHome, Func<UniTask> intervalTask) where T : ISceneParameter
		{
			return default(UniTask);
		}

		private void RegisterHistory<T>(bool isHistoryTerminator, bool historyToHome, SceneLoader newSceneLoader, T sceneParameter) where T : ISceneParameter
		{
		}

		public UniTask ChangeScene(SceneHandle sceneHandle, LoadingTransition transition = LoadingTransition.Default, string loadingText = "", bool historyToHome = false, Func<UniTask> intervalTask = null)
		{
			return default(UniTask);
		}

		public UniTask ChangeScene<T>(SceneHandle sceneHandle, T sceneParameter, LoadingTransition transition = LoadingTransition.Default, string loadingText = "", bool historyToHome = false, Func<UniTask> intervalTask = null) where T : ISceneParameter
		{
			return default(UniTask);
		}

		public UniTask BackScene()
		{
			return default(UniTask);
		}

		public void ChangeSceneAndForget(SceneHandle sceneHandle, LoadingTransition transition = LoadingTransition.Default, string loadingText = "", bool historyToHome = false, Func<UniTask> intervalTask = null)
		{
		}

		public void ChangeSceneAndForget<T>(SceneHandle sceneHandle, T sceneParameter, LoadingTransition transition = LoadingTransition.Default, string loadingText = "", bool historyToHome = false, Func<UniTask> intervalTask = null) where T : ISceneParameter
		{
		}

		public UniTask ChangeSceneWithLyricsAndForget<T>(SceneHandle sceneHandle, T sceneParameter, int songId) where T : ISceneParameter
		{
			return default(UniTask);
		}

		public UniTask ChangeSceneWithLyricsAndForget(SceneHandle sceneHandle, int songId)
		{
			return default(UniTask);
		}

		public UniTask ChangeSceneWithScenarioAndForget<T>(SceneHandle sceneHandle, T sceneParameter, int scenarioId, bool newOne = false) where T : ISceneParameter
		{
			return default(UniTask);
		}

		public UniTask ChangeSceneWithScenarioAndForget(SceneHandle sceneHandle, int scenarioId, bool newOne = false)
		{
			return default(UniTask);
		}

		public void BackSceneAndForget()
		{
		}

		public UniTask LoadVoiceByLoadingWithScenario(bool reload = false)
		{
			return default(UniTask);
		}

		public VoiceSettingInstance GetVoiceSettingByLoadingWithScenario()
		{
			return null;
		}

		public void AddSubScenes(SubSceneController subScene)
		{
		}
	}
}
