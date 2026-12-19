using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Dress.UI.Layer;
using UniRx;
using UniRx.Async;

namespace Dress.UI.Modal
{
	public abstract class ModalLayerController<T> : UILayerController, IDisposable
	{
		[CompilerGenerated]
		private readonly bool EnabledCloseOnBackdropTapped__BackingField;

		public bool CanDestory;

		private Subject<Unit> onOpenSubject;

		private Subject<T> onCloseSubject;

		public CancellationTokenSource modalCancellation;

		internal virtual bool EnabledCloseOnBackdropTapped
		{
			[CompilerGenerated]
			get
			{
				return EnabledCloseOnBackdropTapped__BackingField;
			}
		}

		public IObservable<Unit> OnOpenAsObservable()
		{
			return null;
		}

		internal virtual IObservable<T> OnCloseAsObservable()
		{
			return null;
		}

		internal virtual void RequestOpen()
		{
		}

		internal virtual void RequestClose(T result)
		{
		}

		internal virtual UniTask Open()
		{
			return default(UniTask);
		}

		internal virtual UniTask Close()
		{
			return default(UniTask);
		}

		public virtual void Dispose()
		{
		}
	}
}
