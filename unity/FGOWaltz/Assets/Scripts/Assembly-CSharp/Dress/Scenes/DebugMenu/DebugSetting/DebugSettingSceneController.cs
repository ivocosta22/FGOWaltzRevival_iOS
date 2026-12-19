using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.SceneManagement;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.DebugSetting
{
	public class DebugSettingSceneController : SceneController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CAwake_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugSettingSceneController _003C_003E4__this;

			private UniTask<System.DateTime>.Awaiter _003C_003Eu__1;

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
		private Button returnButton;

		[SerializeField]
		private Button submitButton;

		[SerializeField]
		private Toggle serverTimestampToggle;

		[SerializeField]
		private Dropdown serverTimestampYearDropdown;

		[SerializeField]
		private Dropdown serverTimestampMonthDropdown;

		[SerializeField]
		private Dropdown serverTimestampDayDropdown;

		[SerializeField]
		private Dropdown serverTimestampHourDropdown;

		[SerializeField]
		private Dropdown serverTimestampMinuteDropdown;

		[SerializeField]
		private Dropdown forcedClearRankDropdown;

		[SerializeField]
		private Toggle pauseClothToggle;

		[SerializeField]
		private Toggle arSameModeToggle;

		[SerializeField]
		private Toggle arLimitDebugToggle;

		[SerializeField]
		private Toggle arVuforiaTypeShowToggle;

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

		private void UpdateServerTimestampDropdownInteractable()
		{
		}

		private void SetNumberRangeDropdown(Dropdown dropdown, int start, int end, int now)
		{
		}
	}
}
