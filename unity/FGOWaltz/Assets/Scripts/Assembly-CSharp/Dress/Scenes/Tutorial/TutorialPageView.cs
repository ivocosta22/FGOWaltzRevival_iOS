using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.UI.Modal;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dress.Scenes.Tutorial
{
	public class TutorialPageView : ModalLayerController<int>, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		public class PageSetting
		{
			public TutorialSetting.Content content;

			public Sprite image;

			public bool read;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ModalLayerController<int>> _003C_003Et__builder;

			public TutorialConstants startStep;

			public TutorialConstants nextStep;

			public bool isCloseFirst;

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
		private struct _003CDisplay_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public TutorialConstants startStep;

			public TutorialConstants nextStep;

			public bool isCloseFirst;

			private UniTask<int>.Awaiter _003C_003Eu__1;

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
		private struct _003CClose_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TutorialPageView _003C_003E4__this;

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
		private struct _003COpen_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TutorialPageView _003C_003E4__this;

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
		private Button backButton;

		[SerializeField]
		private Button arrowL;

		[SerializeField]
		private Button arrowR;

		[SerializeField]
		private TextMeshProUGUI pageText;

		[SerializeField]
		private Image mainImage;

		[SerializeField]
		private TextMeshProUGUI description;

		[SerializeField]
		private Animator animator;

		[SerializeField]
		private TutorialSetting setting;

		[SerializeField]
		private float swipeThreshold;

		private const string tutorialPageViewPath = "Scenes/Tutorial/TutorialPageView";

		private const string imagePath = "Scenes/Tutorial/Texture/";

		private TutorialConstants startStep;

		private int pageNum;

		private PageSetting[] pages;

		private int current;

		private float deltaX;

		private bool loaded;

		private bool isReadAll;

		private int Page
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected override void Awake()
		{
		}

		private static UniTask<ModalLayerController<int>> Create(TutorialConstants startStep, TutorialConstants nextStep, bool isCloseFirst = false)
		{
			return default(UniTask<ModalLayerController<int>>);
		}

		public static UniTask<int> Display(TutorialConstants startStep, TutorialConstants nextStep, bool isCloseFirst = false)
		{
			return default(UniTask<int>);
		}

		private void Initialize(TutorialConstants startStep, TutorialConstants nextStep)
		{
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		internal override UniTask Close()
		{
			return default(UniTask);
		}

		internal override UniTask Open()
		{
			return default(UniTask);
		}

		public override void Dispose()
		{
		}
	}
}
