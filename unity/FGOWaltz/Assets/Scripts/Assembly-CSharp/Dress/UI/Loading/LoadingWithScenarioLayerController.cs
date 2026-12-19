using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Sound;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Loading
{
	public class LoadingWithScenarioLayerController : LoadingLayerController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CparseText_003Ed__44 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

			public LoadingWithScenarioLayerController _003C_003E4__this;

			private string _003Cstr_003E5__2;

			private string[] _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

			private string[] _003Ccmd_003E5__5;

			private UniTask<AnimatorOverrideController>.Awaiter _003C_003Eu__1;

			private UniTask<Sprite>.Awaiter _003C_003Eu__2;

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
		private struct _003CInitialize_003Ed__45 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingWithScenarioLayerController _003C_003E4__this;

			public bool newOne;

			public string text;

			private TextMeshProUGUI _003C_003E7__wrap1;

			private UniTask<string>.Awaiter _003C_003Eu__1;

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
		private struct _003CplayVoice_003Ed__47 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LoadingWithScenarioLayerController _003C_003E4__this;

			public VoiceConstants id;

			public float voiceTime;

			private UniTask<Func<bool>>.Awaiter _003C_003Eu__1;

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
		private struct _003CLoadVoice_003Ed__59 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public bool reload;

			public LoadingWithScenarioLayerController _003C_003E4__this;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COpen_003Ed__60 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingWithScenarioLayerController _003C_003E4__this;

			private UniTask _003Ctask_003E5__2;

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
		private struct _003CPreEnterCallback_003Ed__62 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingWithScenarioLayerController _003C_003E4__this;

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
		private struct _003CClose_003Ed__63 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingWithScenarioLayerController _003C_003E4__this;

			public Func<UniTask> OnPreEnter;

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
		private struct _003C_003CAwake_003Eb__43_1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LoadingWithScenarioLayerController _003C_003E4__this;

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
		private Image transitionBgImage;

		[SerializeField]
		private Image transitionScrImage;

		[SerializeField]
		private GameObject loading;

		[SerializeField]
		private Button nextButton;

		[SerializeField]
		private GameObject textArea;

		[SerializeField]
		private TextMeshProUGUI textGUI;

		[SerializeField]
		private GameObject marker;

		[SerializeField]
		private Image marker_end;

		[SerializeField]
		private Image marker_continue;

		[SerializeField]
		private Button bgClick;

		[SerializeField]
		private float markerWaitTimeDefalut;

		private bool initFlag;

		private bool canSkip;

		private string scenarioText;

		private int textLength;

		private int textEndLine;

		private int textNow;

		private int textLineNow;

		private int tmpNow;

		private float feedAlphaTime;

		private float deltaTime;

		private float characterFeedTimeDefault;

		private float characterFeedTime;

		private float markerWaitTime;

		private bool processEnd;

		private bool feedSkiped;

		private bool feeding;

		private bool buttonDisable;

		private Action updateProc;

		private Dictionary<string, Sprite> spriteDic;

		private Color defaultBgColor;

		private Transition transitionBg;

		private Transition transitionScreen;

		private string transitionBgName;

		private bool crossfade;

		private VoiceConstants addVoice;

		private AnimatorOverrideController animatorOverrideController;

		private Func<UniTask> onPreEnterFunc;

		public override int Priority
		{
			get
			{
				return 0;
			}
		}

		public VoiceSettingInstance VoiceSettingInstance { get; private set; }

		protected override void Awake()
		{
		}

		private UniTask<string> parseText()
		{
			return default(UniTask<string>);
		}

		public UniTask Initialize(string text, bool newOne = false)
		{
			return default(UniTask);
		}

		public float CharacterFeed(string character)
		{
			return 0f;
		}

		private void playVoice(VoiceConstants id, float voiceTime = 0f)
		{
		}

		private void stopVoice()
		{
		}

		private void setMarker(bool active, bool end = true)
		{
		}

		private void setMarkerPosition()
		{
		}

		private void setCharacterAlpha(int idx, byte alpha, bool update = true)
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void updateTransition()
		{
		}

		private void characterFeedSender()
		{
		}

		private void skipFeed()
		{
		}

		private int getNextMarkerLength()
		{
			return 0;
		}

		private string getFeedCharacter()
		{
			return null;
		}

		public UniTask LoadVoice(bool reload = false)
		{
			return default(UniTask);
		}

		public override UniTask Open()
		{
			return default(UniTask);
		}

		public UniTask PreEnterCallback()
		{
			return default(UniTask);
		}

		public override UniTask Close(Func<UniTask> OnPreEnter)
		{
			return default(UniTask);
		}

		private void unloadSprites()
		{
		}
	}
}
