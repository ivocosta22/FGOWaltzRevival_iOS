using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Data;
using Dress.Core.Sound;
using Dress.UI.Modal;
using TMPro;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.GameOption
{
	public class GameOptionLayerController : HomeModalLayerController<int>
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass14_0
		{
			[StructLayout((LayoutKind)3)]
			private struct _003C_003CAwake_003Eb__4_003Ed : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncVoidMethodBuilder _003C_003Et__builder;

				public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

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

			public GameOptionLayerController _003C_003E4__this;

			public UserSettingData userSetting;

			internal void _003CAwake_003Eb__0(float volume)
			{
			}

			internal void _003CAwake_003Eb__1(float volume)
			{
			}

			internal void _003CAwake_003Eb__2(float volume)
			{
			}

			internal void _003CAwake_003Eb__3(Unit _)
			{
			}

			internal void _003CAwake_003Eb__4(Unit _)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CAwake_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GameOptionLayerController _003C_003E4__this;

			private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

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
		private struct _003CCreate_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<HomeModalLayerController<int>> _003C_003Et__builder;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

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
		private struct _003CRequestClose_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public GameOptionLayerController _003C_003E4__this;

			public int result;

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

		[CompilerGenerated]
		private readonly bool EnabledCloseOnBackdropTapped__BackingField;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Slider bgmSlider;

		[SerializeField]
		private TextMeshProUGUI bgmValueText;

		[SerializeField]
		private Slider seSlider;

		[SerializeField]
		private TextMeshProUGUI seValueText;

		[SerializeField]
		private Slider voiceSlider;

		[SerializeField]
		private TextMeshProUGUI voiceValueText;

		[SerializeField]
		private Button volumeInitButton;

		private VoiceSettingInstance voiceSetting;

		private bool initFlag;

		private int maxVolume;

		internal override bool EnabledCloseOnBackdropTapped
		{
			[CompilerGenerated]
			get
			{
				return EnabledCloseOnBackdropTapped__BackingField;
			}
		}

		protected override void Awake()
		{
		}

		public static UniTask<HomeModalLayerController<int>> Create()
		{
			return default(UniTask<HomeModalLayerController<int>>);
		}

		internal override UniTask Open()
		{
			return default(UniTask);
		}

		internal override UniTask RequestClose(int result)
		{
			return default(UniTask);
		}

		private void OnApplicationPause(bool pause)
		{
		}

		public override void Dispose()
		{
		}
	}
}
