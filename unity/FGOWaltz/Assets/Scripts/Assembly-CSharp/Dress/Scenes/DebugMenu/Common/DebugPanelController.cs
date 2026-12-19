using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.Common
{
	public class DebugPanelController : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSwitchUIPanel_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public bool enable;

			public DebugPanelController _003C_003E4__this;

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
		private Toggle cwAutoUpdateToggle;

		[SerializeField]
		private Toggle ppMainBloomToggle;

		[SerializeField]
		private Toggle ppMainDofToggle;

		[SerializeField]
		private Toggle ppMapBloomToggle;

		[SerializeField]
		private Toggle ppMapDofToggle;

		[SerializeField]
		private CameraWorker cameraWorker;

		[SerializeField]
		private LayoutGroup constantItemList;

		[SerializeField]
		private LayoutGroup additionalItemList;

		[SerializeField]
		private DebugItemController itemController;

		private Func<UniTask> enableUIAction;

		private Func<UniTask> disableUIAction;

		private Action reloadScoreAction;

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private UniTask SwitchUIPanel(bool enable)
		{
			return default(UniTask);
		}

		public void SetSwitchUIPanel(Func<UniTask> enableAction, Func<UniTask> disableAction)
		{
		}

		public void SetReloadScore(Action action)
		{
		}
	}
}
