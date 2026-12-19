using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.SceneManagement;
using Dress.UI.Layer;
using TMPro;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.StaticUI
{
	public class MainHeaderController : UILayerController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CUpdateState_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HeaderKind kind;

			public MainHeaderController _003C_003E4__this;

			public int screenNameId;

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
		private struct _003CUpdateScreenNameAsync_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public int screenNameId;

			public MainHeaderController _003C_003E4__this;

			private UniTask<Sprite>.Awaiter _003C_003Eu__1;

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
		private struct _003CCreateInstance_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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

		[SerializeField]
		private Image screenNameImage;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private TextMeshProUGUI backButtonText;

		[SerializeField]
		private Transform effectPos;

		[SerializeField]
		private GameObject alwaysViewEffectObject;

		[SerializeField]
		private ParticleSystemRenderer alwaysViewEffect;

		private readonly Subject<Unit> onOpenedSubWindowSubject;

		private readonly Subject<Unit> onClosedSubWindowSubject;

		private readonly Queue<string> backButtonTextQueue;

		public static MainHeaderController Instance { get; private set; }

		public override int Priority
		{
			get
			{
				return 0;
			}
		}

		public IObservable<Unit> OnOpenedSubWindowObservable
		{
			get
			{
				return null;
			}
		}

		public IObservable<Unit> OnClosedSubWindowObservable
		{
			get
			{
				return null;
			}
		}

		protected override void Awake()
		{
		}

		public IDisposable ReplaceBackButton(string text, Action<Unit> observer)
		{
			return null;
		}

		public void ReplaceBackButtonDispose(IDisposable disposable)
		{
		}

		public UniTask UpdateState(HeaderKind kind, int screenNameId)
		{
			return default(UniTask);
		}

		public UniTask UpdateScreenNameAsync(int screenNameId)
		{
			return default(UniTask);
		}

		public static UniTask CreateInstance()
		{
			return default(UniTask);
		}
	}
}
