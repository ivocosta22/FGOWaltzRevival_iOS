using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TMPro;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class QuestBanner : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDisplayDontPlayDialog_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public QuestBanner _003C_003E4__this;

			public int questId;

			private UniTask<Dress.UI.Modal.ModalLayerController<int>>.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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
		private Image costumeImage;

		[SerializeField]
		private TextMeshProUGUI songTitle;

		[SerializeField]
		private TextMeshProUGUI[] statusText;

		[SerializeField]
		private Image assessmentImage;

		[SerializeField]
		private Button infoButton;

		[SerializeField]
		private Image lockBadge;

		[SerializeField]
		private TextMeshProUGUI lockNumber;

		[SerializeField]
		private Image allUnlockIcon;

		[SerializeField]
		private Material grayScaleMaterial;

		[SerializeField]
		private DanceProgramSetting setting;

		[SerializeField]
		private DressSetting dressSetting;

		private ObservableRectTransformTrigger trigger;

		private static bool isOpenQuestSetting;

		public void Initialize(int questId, Func<int, UniTask> onClick, bool setBadge = false)
		{
		}

		private void UpdateBadge(int questId)
		{
		}

		private void SetCostumeImage(string actorId)
		{
		}

		private void SetBadge(int questId)
		{
		}

		private UniTask<int> DisplayDontPlayDialog(int questId)
		{
			return default(UniTask<int>);
		}
	}
}
