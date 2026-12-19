using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Coffee.UIExtensions;
using Dress.UI.Layer;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Tutorial
{
	public class TutorialScreenMaskController : UILayerController, IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<TutorialScreenMaskController> _003C_003Et__builder;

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
		private TextMeshProUGUI descriptionText;

		[SerializeField]
		private Unmask unmask;

		[SerializeField]
		private GameObject touchEffect;

		[SerializeField]
		private TutorialSetting setting;

		private CanvasGroup canvasGroup;

		protected override void Awake()
		{
		}

		public static UniTask<TutorialScreenMaskController> Create()
		{
			return default(UniTask<TutorialScreenMaskController>);
		}

		public void SetTarget(TutorialConstants step, RectTransform target = null)
		{
		}

		private void FitTarget()
		{
		}

		private void LateUpdate()
		{
		}

		public void Dispose()
		{
		}
	}
}
