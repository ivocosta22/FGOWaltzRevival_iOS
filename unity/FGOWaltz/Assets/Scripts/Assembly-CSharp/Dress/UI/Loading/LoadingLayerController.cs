using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.UI.Layer;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Loading
{
	public class LoadingLayerController : UILayerController
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COpen_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingLayerController _003C_003E4__this;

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
		private struct _003CClose_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public Func<UniTask> OnPreEnter;

			public LoadingLayerController _003C_003E4__this;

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
		private Animator animator;

		[SerializeField]
		protected Image background;

		[SerializeField]
		protected TextMeshProUGUI status;

		[SerializeField]
		private RectTransform blackBand;

		[SerializeField]
		private RectTransform bandRect;

		private RuntimeAnimatorController org;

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

		public void SetBackgroundActive(bool v)
		{
		}

		public void SetStatus(string s)
		{
		}

		public void AnimatorOverride(AnimatorOverrideController animatorOverride)
		{
		}

		public void ResetAnimator()
		{
		}

		public virtual UniTask Open()
		{
			return default(UniTask);
		}

		public virtual UniTask Close(Func<UniTask> OnPreEnter)
		{
			return default(UniTask);
		}

		private void OnEnable()
		{
		}

		private void SetBandRect()
		{
		}
	}
}
