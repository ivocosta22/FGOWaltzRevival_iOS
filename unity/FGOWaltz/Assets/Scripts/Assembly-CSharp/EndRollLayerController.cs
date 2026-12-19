using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Sound;
using Dress.UI.Layer;
using TMPro;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class EndRollLayerController : UILayerController
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCreate_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EndRollLayerController> _003C_003Et__builder;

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
	private struct _003C_003CAwake_003Eb__19_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<UniTask> _003C_003Et__builder;

		public EndRollLayerController _003C_003E4__this;

		private SongType _003CsongType_003E5__2;

		private float _003Csp_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private SongConstants songId;

	[SerializeField]
	private float cutTime;

	[SerializeField]
	private float bgmStartWait;

	[SerializeField]
	private float scrollStartWait;

	[SerializeField]
	private float scrollEndWait;

	[SerializeField]
	private Button bgButton;

	[SerializeField]
	private TextMeshProUGUI text;

	private Subject<Unit> onFinishedSubject;

	private float scroll;

	private float scrollLength;

	private SongPlayer songPlayer;

	private bool open;

	private float songLength;

	private float startPos;

	private UniTask bgmLoadTask;

	private UniTask<TextAsset> textLoadTask;

	private string rollText;

	public IObservable<Unit> OnFinishedObserval
	{
		get
		{
			return null;
		}
	}

	protected override void Awake()
	{
	}

	private string parseText(string text)
	{
		return null;
	}

	private void Update()
	{
	}

	public static UniTask<EndRollLayerController> Create()
	{
		return default(UniTask<EndRollLayerController>);
	}

	public void Open()
	{
	}

	public void Close()
	{
	}
}
