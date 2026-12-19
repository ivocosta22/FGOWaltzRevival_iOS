using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Loading
{
	public class LoadingWithLyricsLayerController : LoadingLayerController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPreEnterCallback_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingWithLyricsLayerController _003C_003E4__this;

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
		private struct _003CClose_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingWithLyricsLayerController _003C_003E4__this;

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

		[SerializeField]
		private Transform pageIconLayout;

		[SerializeField]
		private GameObject pageIconOn;

		[SerializeField]
		private TextMeshProUGUI titleText;

		[SerializeField]
		private TextMeshProUGUI lyricText;

		[SerializeField]
		private Button bgClick;

		[SerializeField]
		private float textAreaMaxWidth;

		private string[] lyrics;

		private int page;

		private bool initFlag;

		private Func<UniTask> onPreEnterFunc;

		public override int Priority
		{
			get
			{
				return 0;
			}
		}

		protected override void Awake()
		{
		}

		public void Initialize(string text)
		{
		}

		private void setPage(int p)
		{
		}

		private void setText(string text)
		{
		}

		public UniTask PreEnterCallback()
		{
			return default(UniTask);
		}

		public override UniTask Close(Func<UniTask> OnPreEnter)
		{
			return default(UniTask);
		}
	}
}
