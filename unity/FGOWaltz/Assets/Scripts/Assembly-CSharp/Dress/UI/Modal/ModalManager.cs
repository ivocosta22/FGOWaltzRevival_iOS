using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Dress.Core.Sound;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.UI.Modal
{
	public class ModalManager
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDisplayModal_003Ed__4<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

			public UniTask<ModalLayerController<T>> createModalTask;

			public ModalManager _003C_003E4__this;

			public ModalBackdropKind backdropKind;

			public SeConstants se;

			public bool isBackButtonEnable;

			private UniTask<ModalLayerController<T>>.Awaiter _003C_003Eu__1;

			private UniTask<T>.Awaiter _003C_003Eu__2;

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
		private sealed class _003C_003Ec__DisplayClass5_0<T>
		{
			public ModalManager _003C_003E4__this;

			public ModalLayerController<T> modalController;

			internal void _003CDisplayModal_003Eb__1(Unit _)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass5_1<T>
		{
			public ModalBackdropController backdrop;

			public _003C_003Ec__DisplayClass5_0<T> CS_0024_003C_003E8__locals1;

			internal void _003CDisplayModal_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass5_2<T>
		{
			public bool isCloseBeforeOpened;

			internal void _003CDisplayModal_003Eb__2(T _)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDisplayModal_003Ed__5<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

			public ModalManager _003C_003E4__this;

			public ModalLayerController<T> modalController;

			public ModalBackdropKind backdropKind;

			private _003C_003Ec__DisplayClass5_1<T> _003C_003E8__1;

			public SeConstants se;

			public bool isBackButtonEnable;

			private _003C_003Ec__DisplayClass5_2<T> _003C_003E8__2;

			private IDisposable _003C_003E7__wrap1;

			private UniTask<ModalBackdropController>.Awaiter _003C_003Eu__1;

			private ModalLayerController<T> _003C_003E7__wrap2;

			private IDisposable _003C_003E7__wrap3;

			private IDisposable _003C_003E7__wrap4;

			private IDisposable _003C_003E7__wrap5;

			private CancellationTokenSource _003C_003E7__wrap6;

			private UniTask.Awaiter _003C_003Eu__2;

			private T _003Cresult_003E5__8;

			private UniTask<T>.Awaiter _003C_003Eu__3;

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
		private sealed class _003C_003Ec__DisplayClass8_0
		{
			public Texture2D capturedTexture;

			public Action<Texture2D> _003C_003E9__1;

			internal IEnumerator _003CCreateBackdrop_003Eb__0()
			{
				return null;
			}

			internal void _003CCreateBackdrop_003Eb__1(Texture2D t)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreateBackdrop_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ModalBackdropController> _003C_003Et__builder;

			public ModalBackdropKind backdropKind;

			public ModalManager _003C_003E4__this;

			private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

			private UniTask<Unit>.Awaiter _003C_003Eu__1;

			private UniTask<GameObject>.Awaiter _003C_003Eu__2;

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

		private ModalBackdropController inputBlocker;

		private ModalBackdropController backdropClear;

		private ModalBackdropController backdropDark;

		private static ModalManager instance;

		public static ModalManager Instance
		{
			get
			{
				return null;
			}
		}

		public void Initialize(GameObject inputBlockerPrefab, GameObject clearBlockerPrefab, GameObject darkBlockerPrefab)
		{
		}

		public UniTask<T> DisplayModal<T>(UniTask<ModalLayerController<T>> createModalTask, ModalBackdropKind backdropKind = ModalBackdropKind.Clear, SeConstants se = SeConstants.SYSTEM_CANCEL, bool isBackButtonEnable = true)
		{
			return default(UniTask<T>);
		}

		public UniTask<T> DisplayModal<T>(ModalLayerController<T> modalController, ModalBackdropKind backdropKind = ModalBackdropKind.Clear, SeConstants se = SeConstants.SYSTEM_CANCEL, bool isBackButtonEnable = true)
		{
			return default(UniTask<T>);
		}

		public bool IsActive()
		{
			return false;
		}

		private IDisposable EnableInputBlocker()
		{
			return null;
		}

		public UniTask<ModalBackdropController> CreateBackdrop(ModalBackdropKind backdropKind)
		{
			return default(UniTask<ModalBackdropController>);
		}

		public void DestroyBackdrop(ModalBackdropController backdrop)
		{
		}
	}
}
